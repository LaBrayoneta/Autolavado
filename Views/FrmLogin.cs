using Autolavado.Controllers;
using Autolavado.Models;
using Autolavado.Utils;

namespace Autolavado.Views
{
    // Ventana de inicio de sesión. Si todavía no hay usuarios (primer uso),
    // en lugar de pedir el ingreso permite crear el usuario administrador.
    // Está armada por código (sin archivo Designer).
    public class FrmLogin : Form
    {
        private const int MaxIntentos = 5;

        private readonly UsuarioController controller = new();
        private readonly bool primerUso;
        private int intentos = 0;

        private readonly TextBox txtUsuario = new();
        private readonly TextBox txtClave = new();
        private readonly TextBox txtConfirmar = new();
        private readonly CheckBox chkMostrar = new();
        private readonly Button btnAceptar = new();
        private readonly Button btnCancelar = new();

        public FrmLogin(bool primerUso)
        {
            this.primerUso = primerUso;
            ArmarFormulario();
        }

        private void ArmarFormulario()
        {
            Text = primerUso ? "Autolavado - Crear administrador" : "Autolavado - Iniciar sesión";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            Font = new Font("Segoe UI", 9F);

            int y = 15;
            Controls.Add(new Label
            {
                Text = primerUso ? "Primer uso" : "Autolavado",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, y)
            });
            y += 40;

            if (primerUso)
            {
                Controls.Add(new Label
                {
                    Text = "Todavía no hay usuarios. Creá el primero para empezar a usar el sistema.",
                    AutoSize = false,
                    Size = new Size(320, 36),
                    Location = new Point(20, y)
                });
                y += 46;
            }

            AgregarCampo("Usuario", txtUsuario, ref y);
            txtUsuario.MaxLength = 30;
            AgregarCampo("Contraseña", txtClave, ref y);
            txtClave.UseSystemPasswordChar = true;
            txtClave.MaxLength = 72;

            if (primerUso)
            {
                AgregarCampo("Repetir contraseña", txtConfirmar, ref y);
                txtConfirmar.UseSystemPasswordChar = true;
                txtConfirmar.MaxLength = 72;
            }

            chkMostrar.Text = "Mostrar contraseña";
            chkMostrar.AutoSize = true;
            chkMostrar.Location = new Point(20, y);
            chkMostrar.CheckedChanged += (s, e) =>
            {
                txtClave.UseSystemPasswordChar = !chkMostrar.Checked;
                txtConfirmar.UseSystemPasswordChar = !chkMostrar.Checked;
            };
            Controls.Add(chkMostrar);
            y += 35;

            btnAceptar.Text = primerUso ? "Crear y entrar" : "Ingresar";
            btnAceptar.Size = new Size(150, 32);
            btnAceptar.Location = new Point(20, y);
            btnAceptar.Click += (s, e) => Aceptar();
            Controls.Add(btnAceptar);

            btnCancelar.Text = "Salir";
            btnCancelar.Size = new Size(150, 32);
            btnCancelar.Location = new Point(190, y);
            btnCancelar.DialogResult = DialogResult.Cancel;
            Controls.Add(btnCancelar);

            AcceptButton = btnAceptar;
            CancelButton = btnCancelar;
            ClientSize = new Size(360, y + 50);
        }

        private void AgregarCampo(string etiqueta, TextBox caja, ref int y)
        {
            Controls.Add(new Label { Text = etiqueta, AutoSize = true, Location = new Point(20, y) });
            y += 22;
            caja.Location = new Point(20, y);
            caja.Size = new Size(320, 27);
            Controls.Add(caja);
            y += 38;
        }

        private void Aceptar()
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;
            try
            {
                if (primerUso) CrearAdministrador(usuario, clave);
                else Ingresar(usuario, clave);
            }
            catch (Exception ex)
            {
                Mensajes.Error(Validador.MensajeBD(ex, "el usuario"));
            }
        }

        private void Ingresar(string usuario, string clave)
        {
            if (usuario.Length == 0 || clave.Length == 0)
            {
                Mensajes.Aviso("Ingresá tu usuario y tu contraseña.");
                return;
            }

            Usuario? u;
            Cursor = Cursors.WaitCursor;
            try
            {
                u = controller.Autenticar(usuario, clave);
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            if (u == null)
            {
                intentos++;
                if (intentos >= MaxIntentos)
                {
                    Mensajes.Error("Demasiados intentos fallidos. El programa se cerrará.");
                    DialogResult = DialogResult.Cancel;
                    return;
                }
                Mensajes.Error($"Usuario o contraseña incorrectos. Intentos restantes: {MaxIntentos - intentos}.");
                txtClave.Clear();
                txtClave.Focus();
                return;
            }

            Sesion.Iniciar(u);
            DialogResult = DialogResult.OK;
        }

        private void CrearAdministrador(string usuario, string clave)
        {
            if (!Validador.UsuarioValido(usuario))
            {
                Mensajes.Aviso("El usuario debe tener de 3 a 30 caracteres: letras, números, punto o guion bajo.");
                txtUsuario.Focus();
                return;
            }

            string? problema = Validador.ProblemaClave(clave, usuario);
            if (problema != null)
            {
                Mensajes.Aviso(problema);
                txtClave.Focus();
                return;
            }

            if (clave != txtConfirmar.Text)
            {
                Mensajes.Aviso("Las contraseñas no coinciden.");
                txtConfirmar.Focus();
                return;
            }

            Cursor = Cursors.WaitCursor;
            Usuario creado;
            try
            {
                creado = controller.Crear(usuario, clave);
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            Sesion.Iniciar(creado);
            DialogResult = DialogResult.OK;
        }
    }
}
