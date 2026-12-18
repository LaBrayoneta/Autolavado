using Autolavado.Controllers;
using Autolavado.Models;

namespace Autolavado.Views
{
    public partial class FrmClientes : Form
    {
        private readonly ClienteController controller = new();
        private int idSeleccionado = 0;

        public FrmClientes()
        {
            InitializeComponent();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            try
            {
                dgvClientes.DataSource = controller.Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            idSeleccionado = 0;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio");
                return;
            }
            try
            {
                controller.Agregar(new Cliente
                {
                    Nombre = txtNombre.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim()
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
                MessageBox.Show("Seleccioná un cliente de la lista");
                return;
            }
            try
            {
                controller.Modificar(new Cliente
                {
                    Id = idSeleccionado,
                    Nombre = txtNombre.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim()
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
                MessageBox.Show("Seleccioná un cliente de la lista");
                return;
            }
            if (MessageBox.Show("¿Eliminar este cliente?", "Confirmar",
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

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var c = (Cliente)dgvClientes.Rows[e.RowIndex].DataBoundItem;
            idSeleccionado = c.Id;
            txtNombre.Text = c.Nombre;
            txtTelefono.Text = c.Telefono;
        }
    }
}