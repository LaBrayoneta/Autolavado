using Autolavado.Controllers;
using Autolavado.Models;

namespace Autolavado.Views
{
    public partial class FrmServicios : Form
    {
        private readonly ServicioController controller = new();
        private int idSeleccionado = 0;

        public FrmServicios()
        {
            InitializeComponent();
        }

        private void FrmServicios_Load(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            try
            {
                dgvServicios.DataSource = controller.Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            idSeleccionado = 0;
        }

        private bool Validar(out decimal precio)
        {
            precio = 0;
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio");
                return false;
            }
            if (!decimal.TryParse(txtPrecio.Text, out precio) || precio <= 0)
            {
                MessageBox.Show("Ingresá un precio válido (mayor a 0)");
                return false;
            }
            return true;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!Validar(out decimal precio)) return;
            try
            {
                controller.Agregar(new Servicio
                {
                    Nombre = txtNombre.Text.Trim(),
                    Precio = precio
                });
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
                MessageBox.Show("Seleccioná un servicio de la lista");
                return;
            }
            if (!Validar(out decimal precio)) return;
            try
            {
                controller.Modificar(new Servicio
                {
                    Id = idSeleccionado,
                    Nombre = txtNombre.Text.Trim(),
                    Precio = precio
                });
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
                MessageBox.Show("Seleccioná un servicio de la lista");
                return;
            }
            if (MessageBox.Show("¿Eliminar este servicio?", "Confirmar",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                controller.Eliminar(idSeleccionado);
                Limpiar();
                CargarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar (puede estar usado en un trabajo): " + ex.Message);
            }
        }

        private void dgvServicios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var s = (Servicio)dgvServicios.Rows[e.RowIndex].DataBoundItem;
            idSeleccionado = s.Id;
            txtNombre.Text = s.Nombre;
            txtPrecio.Text = s.Precio.ToString();
        }
    }
}