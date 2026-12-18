using Autolavado.Controllers;
using Autolavado.Models;
using Autolavado.Utils;

namespace Autolavado.Views
{
    public partial class FrmServicios : Form
    {
        private readonly ServicioController controller = new();
        private int idSeleccionado = 0;

        public FrmServicios()
        {
            InitializeComponent();
            txtNombre.MaxLength = 60;
            txtPrecio.MaxLength = 12;
        }

        private void FrmServicios_Load(object sender, EventArgs e)
        {
            CargarGrilla();
            ActualizarBotones();
        }

        private void CargarGrilla()
        {
            try
            {
                dgvServicios.DataSource = controller.Listar();
                if (dgvServicios.Columns["Precio"] != null)
                    dgvServicios.Columns["Precio"].DefaultCellStyle.Format = "N2";
                dgvServicios.CurrentCell = null;
                dgvServicios.ClearSelection();
            }
            catch (Exception ex)
            {
                Mensajes.Error(Validador.MensajeBD(ex, "el servicio"));
            }
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            idSeleccionado = 0;
            ActualizarBotones();
            txtNombre.Focus();
        }

        private void ActualizarBotones()
        {
            btnModificar.Enabled = idSeleccionado != 0;
            btnEliminar.Enabled = idSeleccionado != 0;
        }

        private bool Validar(out decimal precio)
        {
            precio = 0;
            txtNombre.Text = Validador.LimpiarEspacios(txtNombre.Text);
            if (!Validador.TextoValido(txtNombre.Text))
            {
                Mensajes.Aviso("Ingresá el nombre del servicio (2 a 60 caracteres: letras, números y signos comunes).");
                txtNombre.Focus();
                return false;
            }
            if (!Validador.TryParsePrecio(txtPrecio.Text, out precio))
            {
                Mensajes.Aviso("Ingresá un precio válido: mayor a 0, con hasta 2 decimales (ej: 15000 o 15000,50).");
                txtPrecio.Focus();
                return false;
            }
            try
            {
                if (controller.ExisteNombre(txtNombre.Text, idSeleccionado))
                {
                    Mensajes.Aviso("Ya existe un servicio con ese nombre.");
                    txtNombre.Focus();
                    return false;
                }
            }
            catch (Exception ex)
            {
                Mensajes.Error(Validador.MensajeBD(ex, "el servicio"));
                return false;
            }
            return true;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!Validar(out decimal precio)) return;
            try
            {
                controller.Agregar(new Servicio { Nombre = txtNombre.Text, Precio = precio });
                Limpiar();
                CargarGrilla();
                Mensajes.Info("Servicio agregado correctamente.");
            }
            catch (Exception ex)
            {
                Mensajes.Error(Validador.MensajeBD(ex, "el servicio"));
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0) return;
            if (!Validar(out decimal precio)) return;
            try
            {
                controller.Modificar(new Servicio { Id = idSeleccionado, Nombre = txtNombre.Text, Precio = precio });
                Limpiar();
                CargarGrilla();
                Mensajes.Info("Servicio modificado correctamente.");
            }
            catch (Exception ex)
            {
                Mensajes.Error(Validador.MensajeBD(ex, "el servicio"));
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0) return;
            if (!Mensajes.Confirmar("¿Eliminar este servicio?")) return;
            try
            {
                controller.Eliminar(idSeleccionado);
                Limpiar();
                CargarGrilla();
                Mensajes.Info("Servicio eliminado correctamente.");
            }
            catch (Exception ex)
            {
                Mensajes.Error(Validador.MensajeBD(ex, "el servicio"));
            }
        }

        private void dgvServicios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvServicios.Rows[e.RowIndex].DataBoundItem is not Servicio s) return;
            idSeleccionado = s.Id;
            txtNombre.Text = s.Nombre;
            txtPrecio.Text = s.Precio.ToString("0.00");
            ActualizarBotones();
        }
    }
}
