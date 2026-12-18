using Autolavado.Controllers;
using Autolavado.Utils;
using Autolavado.Views;

namespace Autolavado
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Si no hay ningún usuario todavía, el login permite crear el administrador
            bool primerUso;
            try
            {
                primerUso = !new UsuarioController().HayUsuarios();
            }
            catch (Exception ex)
            {
                Mensajes.Error(Validador.MensajeBD(ex, "el usuario"));
                return;
            }

            using (var login = new FrmLogin(primerUso))
            {
                if (login.ShowDialog() != DialogResult.OK) return;
            }

            Application.Run(new Form1());
        }
    }
}
