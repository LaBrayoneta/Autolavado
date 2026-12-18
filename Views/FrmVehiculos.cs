using Autolavado.Controllers;
using Autolavado.Models;
using Autolavado.Utils;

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
            txtPatente.MaxLength = 9;
            txtPatente.CharacterCasing = CharacterCasing.Upper;
            txtMarca.MaxLength = 60;
        }

        private void FrmVehiculos_Load(object sender, EventArgs e)
        {
            CargarClientes();
            CargarGrilla();
            ActualizarBotones();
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
                Mensajes.Error(Validador.MensajeBD(ex, "el cliente"));
            }
        }

        private void CargarGrilla()
        {
            try
            {
                dgvVehiculos.DataSource = controller.Listar();
                if (dgvVehiculos.Columns["IdCliente"] != null)
                    dgvVehiculos.Columns["IdCliente"].Visible = false;
                if (dgvVehiculos.Columns["MarcaModelo"] != null)
                    dgvVehiculos.Columns["MarcaModelo"].HeaderText = "Marca y modelo";
                if (dgvVehiculos.Columns["ClienteNombre"] != null)
                    dgvVehiculos.Columns["ClienteNombre"].HeaderText = "Cliente";
                dgvVehiculos.CurrentCell = null;
                dgvVehiculos.ClearSelection();
            }
            catch (Exception ex)
            {
                Mensajes.Error(Validador.MensajeBD(ex, "el vehículo"));
            }
        }

        private void Limpiar()
        {
            txtPatente.Clear();
            txtMarca.Clear();
            idSeleccionado = 0;
            ActualizarBotones();
            txtPatente.Focus();
        }

        private void ActualizarBotones()
        {
            btnModificar.Enabled = idSeleccionado != 0;
            btnEliminar.Enabled = idSeleccionado != 0;
        }

        private bool Validar()
        {
            if (cmbCliente.SelectedValue == null)
            {
                Mensajes.Aviso("Primero cargá un cliente para asignarle el vehículo.");
                return false;
            }

            txtPatente.Text = Validador.NormalizarPatente(txtPatente.Text);
            if (!Validador.PatenteValida(txtPatente.Text))
            {
                Mensajes.Aviso("La patente no es válida. Formatos: AB123CD (nueva) o ABC123 (anterior).");
                txtPatente.Focus();
                return false;
            }

            txtMarca.Text = Validador.LimpiarEspacios(txtMarca.Text);
            if (txtMarca.Text.Length > 0 && !Validador.TextoValido(txtMarca.Text))
            {
                Mensajes.Aviso("La marca y modelo solo pueden tener letras, números y signos comunes (. , - ' & + ( ) /).");
                txtMarca.Focus();
                return false;
            }

            try
            {
                if (controller.ExistePatente(txtPatente.Text, idSeleccionado))
                {
                    Mensajes.Aviso("Ya existe un vehículo con esa patente.");
                    txtPatente.Focus();
                    return false;
                }
            }
            catch (Exception ex)
            {
                Mensajes.Error(Validador.MensajeBD(ex, "el vehículo"));
                return false;
            }
            return true;
        }

        private Vehiculo ArmarVehiculo()
        {
            return new Vehiculo
            {
                Id = idSeleccionado,
                Patente = txtPatente.Text,
                MarcaModelo = string.IsNullOrWhiteSpace(txtMarca.Text) ? null : txtMarca.Text,
                IdCliente = (int)cmbCliente.SelectedValue!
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
                Mensajes.Info("Vehículo agregado correctamente.");
            }
            catch (Exception ex)
            {
                Mensajes.Error(Validador.MensajeBD(ex, "el vehículo"));
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0) return;
            if (!Validar()) return;
            try
            {
                controller.Modificar(ArmarVehiculo());
                Limpiar();
                CargarGrilla();
                Mensajes.Info("Vehículo modificado correctamente.");
            }
            catch (Exception ex)
            {
                Mensajes.Error(Validador.MensajeBD(ex, "el vehículo"));
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0) return;
            if (!Mensajes.Confirmar("¿Eliminar este vehículo?")) return;
            try
            {
                controller.Eliminar(idSeleccionado);
                Limpiar();
                CargarGrilla();
                Mensajes.Info("Vehículo eliminado correctamente.");
            }
            catch (Exception ex)
            {
                Mensajes.Error(Validador.MensajeBD(ex, "el vehículo"));
            }
        }

        private void dgvVehiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvVehiculos.Rows[e.RowIndex].DataBoundItem is not Vehiculo v) return;
            idSeleccionado = v.Id;
            txtPatente.Text = v.Patente;
            txtMarca.Text = v.MarcaModelo ?? "";
            cmbCliente.SelectedValue = v.IdCliente;
            ActualizarBotones();
        }
    }
}
