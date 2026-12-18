using Autolavado.Controllers;
using Autolavado.Models;
using Autolavado.Utils;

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
            txtPrecio.MaxLength = 12;
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.Items.Clear();
            cmbEstado.Items.AddRange(EstadoTrabajo.Todos);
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
                ActualizarBotones();
            }
            catch (Exception ex)
            {
                Mensajes.Error(Validador.MensajeBD(ex, "el trabajo"));
            }
        }

        private void cmbServicio_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CompletarPrecio();
        }

        private void CompletarPrecio()
        {
            if (cmbServicio.SelectedItem is Servicio s)
                txtPrecio.Text = s.Precio.ToString("0.00");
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
                if (dgvTrabajos.Columns["FechaFin"] != null)
                    dgvTrabajos.Columns["FechaFin"].HeaderText = "Finalizado";
                if (dgvTrabajos.Columns["Precio"] != null)
                    dgvTrabajos.Columns["Precio"].DefaultCellStyle.Format = "N2";
                dgvTrabajos.CurrentCell = null;
                dgvTrabajos.ClearSelection();
                lblTotal.Text = "Recaudado hoy: $" + controller.TotalDelDia().ToString("N2");
            }
            catch (Exception ex)
            {
                Mensajes.Error(Validador.MensajeBD(ex, "el trabajo"));
            }
        }

        private void Limpiar()
        {
            cmbEstado.SelectedIndex = 0;
            CompletarPrecio();
            idSeleccionado = 0;
            ActualizarBotones();
        }

        private void ActualizarBotones()
        {
            btnModificar.Enabled = idSeleccionado != 0;
            btnEliminar.Enabled = idSeleccionado != 0;
        }

        private bool Validar(out decimal precio)
        {
            precio = 0;
            if (cmbVehiculo.SelectedValue == null || cmbServicio.SelectedValue == null
                || cmbEmpleado.SelectedValue == null)
            {
                Mensajes.Aviso("Cargá antes al menos un vehículo, un servicio y un empleado.");
                return false;
            }
            if (!EstadoTrabajo.EsValido(cmbEstado.Text))
            {
                Mensajes.Aviso("Elegí un estado de la lista.");
                cmbEstado.Focus();
                return false;
            }
            if (!Validador.TryParsePrecio(txtPrecio.Text, out precio))
            {
                Mensajes.Aviso("Ingresá un precio válido: mayor a 0, con hasta 2 decimales (ej: 15000 o 15000,50).");
                txtPrecio.Focus();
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
                Mensajes.Info("Trabajo registrado correctamente.");
            }
            catch (Exception ex)
            {
                Mensajes.Error(Validador.MensajeBD(ex, "el trabajo"));
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0) return;
            if (!Validar(out decimal precio)) return;
            try
            {
                controller.Modificar(ArmarTrabajo(precio));
                Limpiar();
                CargarGrilla();
                Mensajes.Info("Trabajo modificado correctamente.");
            }
            catch (Exception ex)
            {
                Mensajes.Error(Validador.MensajeBD(ex, "el trabajo"));
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0) return;
            if (!Mensajes.Confirmar("¿Eliminar este trabajo?")) return;
            try
            {
                controller.Eliminar(idSeleccionado);
                Limpiar();
                CargarGrilla();
                Mensajes.Info("Trabajo eliminado correctamente.");
            }
            catch (Exception ex)
            {
                Mensajes.Error(Validador.MensajeBD(ex, "el trabajo"));
            }
        }

        private void dgvTrabajos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvTrabajos.Rows[e.RowIndex].DataBoundItem is not Trabajo t) return;
            idSeleccionado = t.Id;
            cmbVehiculo.SelectedValue = t.IdVehiculo;
            cmbServicio.SelectedValue = t.IdServicio;
            cmbEmpleado.SelectedValue = t.IdEmpleado;
            cmbEstado.Text = t.Estado;
            txtPrecio.Text = t.Precio.ToString("0.00");
            ActualizarBotones();
        }
    }
}
