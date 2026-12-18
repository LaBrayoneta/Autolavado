using Autolavado.Controllers;
using Autolavado.Models;

namespace Autolavado.Views
{
    public partial class FrmTrabajos : Form
    {
        private readonly TrabajoController controller = new();
        private readonly VehiculoController vehiculoController = new();
        private readonly ServicioController servicioController = new();
        private readonly EmpleadoController empleadoController = new();
        private int idSeleccionado = 0;

        public FrmTrabajos()
        {
            InitializeComponent();
        }

        private void FrmTrabajos_Load(object sender, EventArgs e)
        {
            try
            {
                cmbVehiculo.DataSource = vehiculoController.Listar();
                cmbVehiculo.DisplayMember = "Patente";
                cmbVehiculo.ValueMember = "Id";

                cmbServicio.DataSource = servicioController.Listar();
                cmbServicio.DisplayMember = "Nombre";
                cmbServicio.ValueMember = "Id";

                cmbEmpleado.DataSource = empleadoController.Listar();
                cmbEmpleado.DisplayMember = "Nombre";
                cmbEmpleado.ValueMember = "Id";

                cmbEstado.SelectedIndex = 0;
                cmbServicio.SelectedIndexChanged += cmbServicio_SelectedIndexChanged;
                CompletarPrecio();
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void cmbServicio_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CompletarPrecio();
        }

        private void CompletarPrecio()
        {
            if (cmbServicio.SelectedItem is Servicio s)
                txtPrecio.Text = s.Precio.ToString();
        }

        private void CargarGrilla()
        {
            try
            {
                dgvTrabajos.DataSource = controller.Listar();
                foreach (var col in new[] { "IdVehiculo", "IdServicio", "IdEmpleado" })
                    if (dgvTrabajos.Columns[col] != null)
                        dgvTrabajos.Columns[col].Visible = false;
                if (dgvTrabajos.Columns["ServicioNombre"] != null)
                    dgvTrabajos.Columns["ServicioNombre"].HeaderText = "Servicio";
                if (dgvTrabajos.Columns["EmpleadoNombre"] != null)
                    dgvTrabajos.Columns["EmpleadoNombre"].HeaderText = "Empleado";
                lblTotal.Text = "Recaudado hoy: $" + controller.TotalDelDia().ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Limpiar()
        {
            cmbEstado.SelectedIndex = 0;
            CompletarPrecio();
            idSeleccionado = 0;
        }

        private bool Validar(out decimal precio)
        {
            precio = 0;
            if (cmbVehiculo.SelectedValue == null || cmbServicio.SelectedValue == null
                || cmbEmpleado.SelectedValue == null)
            {
                MessageBox.Show("Cargá antes al menos un vehículo, un servicio y un empleado");
                return false;
            }
            if (!decimal.TryParse(txtPrecio.Text, out precio) || precio <= 0)
            {
                MessageBox.Show("Ingresá un precio válido (mayor a 0)");
                return false;
            }
            return true;
        }

        private Trabajo ArmarTrabajo(decimal precio)
        {
            return new Trabajo
            {
                Id = idSeleccionado,
                IdVehiculo = (int)cmbVehiculo.SelectedValue!,
                IdServicio = (int)cmbServicio.SelectedValue!,
                IdEmpleado = (int)cmbEmpleado.SelectedValue!,
                Precio = precio,
                Estado = cmbEstado.Text
            };
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!Validar(out decimal precio)) return;
            try
            {
                controller.Agregar(ArmarTrabajo(precio));
                Limpiar();
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccioná un trabajo de la lista");
                return;
            }
            if (!Validar(out decimal precio)) return;
            try
            {
                controller.Modificar(ArmarTrabajo(precio));
                Limpiar();
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccioná un trabajo de la lista");
                return;
            }
            if (MessageBox.Show("¿Eliminar este trabajo?", "Confirmar",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                controller.Eliminar(idSeleccionado);
                Limpiar();
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar: " + ex.Message);
            }
        }

        private void dgvTrabajos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var t = (Trabajo)dgvTrabajos.Rows[e.RowIndex].DataBoundItem;
            idSeleccionado = t.Id;
            cmbVehiculo.SelectedValue = t.IdVehiculo;
            cmbServicio.SelectedValue = t.IdServicio;
            cmbEmpleado.SelectedValue = t.IdEmpleado;
            cmbEstado.Text = t.Estado;
            txtPrecio.Text = t.Precio.ToString();
        }
    }
}