using Autolavado.Utils;
using Autolavado.Views;

namespace Autolavado
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            AgregarBotonCerrarSesion();
            ActualizarTitulo();
        }

        private void AgregarBotonCerrarSesion()
        {
            var btnCerrarSesion = new Button
            {
                Name = "btnCerrarSesion",
                Text = "Cerrar sesión",
                Size = new Size(220, 40),
                Location = new Point(btnEmpleados.Left, btnEmpleados.Bottom + 25)
            };
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            Controls.Add(btnCerrarSesion);
            ClientSize = new Size(ClientSize.Width, btnCerrarSesion.Bottom + 25);
        }

        private void ActualizarTitulo()
        {
            Text = "Autolavado - Menú principal - Usuario: " + Sesion.Actual?.NombreUsuario;
        }

        private void btnCerrarSesion_Click(object? sender, EventArgs e)
        {
            Hide();
            Sesion.Cerrar();
            using var login = new FrmLogin(false);
            if (login.ShowDialog() == DialogResult.OK)
            {
                ActualizarTitulo();
                Show();
            }
            else
            {
                Close();
            }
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
