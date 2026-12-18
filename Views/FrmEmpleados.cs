using Autolavado.Controllers;
using Autolavado.Models;

namespace Autolavado.Views
{
    public partial class FrmEmpleados : Form
    {
        private readonly EmpleadoController controller = new();
        private int idSeleccionado = 0;

        public FrmEmpleados()
        {
            InitializeComponent();
        }

        private void FrmEmpleados_Load(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            try
            {
                dgvEmpleados.DataSource = controller.Listar();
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
                controller.Agregar(new Empleado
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
                MessageBox.Show("Seleccioná un empleado de la lista");
                return;
            }
            try
            {
                controller.Modificar(new Empleado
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
                MessageBox.Show("Seleccioná un empleado de la lista");
                return;
            }
            if (MessageBox.Show("¿Eliminar este empleado?", "Confirmar",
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

        private void dgvEmpleados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var emp = (Empleado)dgvEmpleados.Rows[e.RowIndex].DataBoundItem;
            idSeleccionado = emp.Id;
            txtNombre.Text = emp.Nombre;
            txtTelefono.Text = emp.Telefono;
        }
    }
}