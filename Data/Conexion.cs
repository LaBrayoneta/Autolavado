using MySqlConnector;

namespace Autolavado.Data
{
    public static class Conexion
    {
        private static readonly string cadena =
            "Server=localhost;Port=3306;Database=autolavado;Uid=root;Pwd=;";

        public static MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(cadena);
        }
    }
}