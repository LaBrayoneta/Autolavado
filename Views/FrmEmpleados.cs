using Autolavado.Controllers;
using Autolavado.Models;
using Autolavado.Utils;

namespace Autolavado.Views
{
    public partial class FrmEmpleados : Form
    {
        private readonly EmpleadoController controller = new();
        private int idSeleccionado = 0;

        public FrmEmpleados()
        {
            InitializeComponent();
            txtNombre.MaxLength = 60;
            txtNombre.KeyPress += Validador.SoloLetras;
            txtTelefono.MaxLength = 10;
            txtTelefono.KeyPress += Validador.SoloNumeros;
        }

        private void FrmEmpleados_Load(object sender, EventArgs e)
        {
            CargarGrilla();
            ActualizarBotones();
        }

        private void CargarGrilla()
        {
            try
            {
                dgvEmpleados.DataSource = controller.Listar();
                if (dgvEmpleados.Columns["Nombre"] != null)
                    dgvEmpleados.Columns["Nombre"].HeaderText = "Nombre y apellido";
                if (dgvEmpleados.Columns["Telefono"] != null)
                    dgvEmpleados.Columns["Telefono"].HeaderText = "Teléfono";
                dgvEmpleados.CurrentCell = null;
                dgvEmpleados.ClearSelection();
            }
            catch (Exception ex)
            {
                Error(Validador.MensajeBD(ex, "el empleado"));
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
                    Aviso("Ya existe un empleado con ese teléfono.");
                    txtTelefono.Focus();
                    return false;
                }
            }
            catch (Exception ex)
            {
                Error(Validador.MensajeBD(ex, "el empleado"));
                return false;
            }
            return true;
        }

        private Empleado ArmarEmpleado()
        {
            return new Empleado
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
                controller.Agregar(ArmarEmpleado());
                Limpiar();
                CargarGrilla();
                Info("Empleado agregado correctamente.");
            }
            catch (Exception ex)
            {
                Error(Validador.MensajeBD(ex, "el empleado"));
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0) return;
            if (!Validar()) return;
            try
            {
                controller.Modificar(ArmarEmpleado());
                Limpiar();
                CargarGrilla();
                Info("Empleado modificado correctamente.");
            }
            catch (Exception ex)
            {
                Error(Validador.MensajeBD(ex, "el empleado"));
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0) return;
            if (MessageBox.Show("¿Eliminar este empleado?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                controller.Eliminar(idSeleccionado);
                Limpiar();
                CargarGrilla();
                Info("Empleado eliminado correctamente.");
            }
            catch (Exception ex)
            {
                Error(Validador.MensajeBD(ex, "el empleado"));
            }
        }

        private void dgvEmpleados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvEmpleados.Rows[e.RowIndex].DataBoundItem is not Empleado emp) return;
            idSeleccionado = emp.Id;
            txtNombre.Text = emp.Nombre;
            txtTelefono.Text = emp.Telefono ?? "";
            ActualizarBotones();
        }
    }
}