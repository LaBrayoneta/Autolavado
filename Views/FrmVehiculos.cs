using Autolavado.Controllers;
using Autolavado.Models;

namespace Autolavado.Views
{
    public partial class FrmVehiculos : Form
    {
        private readonly VehiculoController controller = new();
        private readonly ClienteController clienteController = new();
        private int idSeleccionado = 0;

        public FrmVehiculos()
        {
            InitializeComponent();
        }

        private void FrmVehiculos_Load(object sender, EventArgs e)
        {
            CargarClientes();
            CargarGrilla();
        }

        private void CargarClientes()
        {
            try
            {
                cmbCliente.DataSource = clienteController.Listar();
                cmbCliente.DisplayMember = "Nombre";
                cmbCliente.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void CargarGrilla()
        {
            try
            {
                dgvVehiculos.DataSource = controller.Listar();
                if (dgvVehiculos.Columns["IdCliente"] != null)
                    dgvVehiculos.Columns["IdCliente"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Limpiar()
        {
            txtPatente.Clear();
            txtMarca.Clear();
            idSeleccionado = 0;
        }

        private bool Validar()
        {
            if (string.IsNullOrWhiteSpace(txtPatente.Text))
            {
                MessageBox.Show("La patente es obligatoria");
                return false;
            }
            if (cmbCliente.SelectedValue == null)
            {
                MessageBox.Show("Primero cargá un cliente para asignarle el vehículo");
                return false;
            }
            return true;
        }

        private Vehiculo ArmarVehiculo()
        {
            return new Vehiculo
            {
                Id = idSeleccionado,
                Patente = txtPatente.Text.Trim().ToUpper(),
                MarcaModelo = txtMarca.Text.Trim(),
                IdCliente = (int)cmbCliente.SelectedValue
            };
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;
            try
            {
                controller.Agregar(ArmarVehiculo());
                Limpiar();
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo agregar (¿patente repetida?): " + ex.Message);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccioná un vehículo de la lista");
                return;
            }
            if (!Validar()) return;
            try
            {
                controller.Modificar(ArmarVehiculo());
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
                MessageBox.Show("Seleccioná un vehículo de la lista");
                return;
            }
            if (MessageBox.Show("¿Eliminar este vehículo?", "Confirmar",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                controller.Eliminar(idSeleccionado);
                Limpiar();
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar (puede tener trabajos): " + ex.Message);
            }
        }

        private void dgvVehiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var v = (Vehiculo)dgvVehiculos.Rows[e.RowIndex].DataBoundItem;
            idSeleccionado = v.Id;
            txtPatente.Text = v.Patente;
            txtMarca.Text = v.MarcaModelo;
            cmbCliente.SelectedValue = v.IdCliente;
        }
    }
}