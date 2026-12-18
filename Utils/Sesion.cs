using Autolavado.Models;

namespace Autolavado.Utils
{
    // Usuario que inició sesión en la aplicación
    public static class Sesion
    {
        public static Usuario? Actual { get; private set; }

        public static void Iniciar(Usuario usuario)
        {
            Actual = usuario;
        }

        public static void Cerrar()
        {
            Actual = null;
        }
    }
}
