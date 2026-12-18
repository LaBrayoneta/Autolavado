using Autolavado.Controllers;
using Autolavado.Models;
using Autolavado.Utils;

namespace Autolavado.Views
{
    public partial class FrmClientes : Form
    {
        private readonly ClienteController controller = new();
        private int idSeleccionado = 0;

        public FrmClientes()
        {
            InitializeComponent();
            txtNombre.MaxLength = 60;
            txtNombre.KeyPress += Validador.SoloLetras;
            txtTelefono.MaxLength = 10;
            txtTelefono.KeyPress += Validador.SoloNumeros;
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            CargarGrilla();
            ActualizarBotones();
        }

        private void CargarGrilla()
        {
            try
            {
                dgvClientes.DataSource = controller.Listar();
                if (dgvClientes.Columns["Nombre"] != null)
                    dgvClientes.Columns["Nombre"].HeaderText = "Nombre y apellido";
                if (dgvClientes.Columns["Telefono"] != null)
                    dgvClientes.Columns["Telefono"].HeaderText = "Teléfono";
                dgvClientes.CurrentCell = null;
                dgvClientes.ClearSelection();
            }
            catch (Exception ex)
            {
                Error(Validador.MensajeBD(ex, "el cliente"));
            }
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            idSeleccionado = 0;
            ActualizarBotones();
            txtNombre.Focus();
        }

        private void ActualizarBotones()
        {
            btnModificar.Enabled = idSeleccionado != 0;
            btnEliminar.Enabled = idSeleccionado != 0;
        }

        private static void Aviso(string mensaje)
        {
            MessageBox.Show(mensaje, "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void Error(string mensaje)
        {
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static void Info(string mensaje)
        {
            MessageBox.Show(mensaje, "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool Validar()
        {
            txtNombre.Text = Validador.LimpiarEspacios(txtNombre.Text);
            if (!Validador.NombreApellidoValido(txtNombre.Text))
            {
                Aviso("Ingresá nombre y apellido (solo letras, mínimo dos palabras).");
                txtNombre.Focus();
                return false;
            }
            if (!Validador.TelefonoValido(txtTelefono.Text))
            {
                Aviso("El teléfono debe tener exactamente 10 dígitos, sin 0 ni 15 (ej: 2915551234).");
                txtTelefono.Focus();
                return false;
            }
            try
            {
                if (controller.ExisteTelefono(txtTelefono.Text, idSeleccionado))
                {
                    Aviso("Ya existe un cliente con ese teléfono.");
                    txtTelefono.Focus();
                    return false;
                }
            }
            catch (Exception ex)
            {
                Error(Validador.MensajeBD(ex, "el cliente"));
                return false;
            }
            return true;
        }

        private Cliente ArmarCliente()
        {
            return new Cliente
            {
                Id = idSeleccionado,
                Nombre = txtNombre.Text.Trim(),
                Telefono = txtTelefono.Text.Trim()
            };
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;
            try
            {
                controller.Agregar(ArmarCliente());
                Limpiar();
                CargarGrilla();
                Info("Cliente agregado correctamente.");
            }
            catch (Exception ex)
            {
                Error(Validador.MensajeBD(ex, "el cliente"));
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0) return;
            if (!Validar()) return;
            try
            {
                controller.Modificar(ArmarCliente());
                Limpiar();
                CargarGrilla();
                Info("Cliente modificado correctamente.");
            }
            catch (Exception ex)
            {
                Error(Validador.MensajeBD(ex, "el cliente"));
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0) return;
            if (MessageBox.Show("¿Eliminar este cliente?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                controller.Eliminar(idSeleccionado);
                Limpiar();
                CargarGrilla();
                Info("Cliente eliminado correctamente.");
            }
            catch (Exception ex)
            {
                Error(Validador.MensajeBD(ex, "el cliente"));
            }
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvClientes.Rows[e.RowIndex].DataBoundItem is not Cliente c) return;
            idSeleccionado = c.Id;
            txtNombre.Text = c.Nombre;
            txtTelefono.Text = c.Telefono ?? "";
            ActualizarBotones();
        }
    }
}