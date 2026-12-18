using System.Text.Json;
using MySqlConnector;

namespace Autolavado.Data
{
    public static class Conexion
    {
        private const string CadenaPorDefecto =
            "Server=localhost;Port=3306;Database=autolavado;Uid=root;Pwd=;";

        private static readonly string cadena = LeerCadena();

        // Orden de prioridad:
        // 1) variable de entorno AUTOLAVADO_CONNECTION
        // 2) appsettings.json (ConnectionStrings:Autolavado), junto al .exe
        // 3) cadena por defecto (MySQL/MariaDB local, usuario root sin clave)
        private static string LeerCadena()
        {
            string? env = Environment.GetEnvironmentVariable("AUTOLAVADO_CONNECTION");
            if (!string.IsNullOrWhiteSpace(env)) return env;

            try
            {
                string ruta = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                if (File.Exists(ruta))
                {
                    using var doc = JsonDocument.Parse(File.ReadAllText(ruta));
                    if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs) &&
                        cs.TryGetProperty("Autolavado", out var valor))
                    {
                        string? texto = valor.GetString();
                        if (!string.IsNullOrWhiteSpace(texto)) return texto;
                    }
                }
            }
            catch (Exception)
            {
                // Si el archivo está mal escrito se usa la cadena por defecto.
            }
            return CadenaPorDefecto;
        }

        public static MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(cadena);
        }
    }
}
