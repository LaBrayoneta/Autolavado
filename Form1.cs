using Autolavado.Views;

namespace Autolavado
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnTrabajos_Click(object sender, EventArgs e)
        {
            new FrmTrabajos().ShowDialog();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            new FrmClientes().ShowDialog();
        }

        private void btnVehiculos_Click(object sender, EventArgs e)
        {
            new FrmVehiculos().ShowDialog();
        }

        private void btnServicios_Click(object sender, EventArgs e)
        {
            new FrmServicios().ShowDialog();
        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            new FrmEmpleados().ShowDialog();
        }
    }
}