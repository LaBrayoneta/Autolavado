using System.Text.RegularExpressions;
using MySqlConnector;

namespace Autolavado.Utils
{
    public static class Validador
    {
        // Bloquea teclas mientras se escribe
        public static void SoloLetras(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar)
                && e.KeyChar != ' ' && e.KeyChar != '\'' && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        public static void SoloNumeros(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Saca espacios de más: "  juan   perez " -> "juan perez"
        public static string LimpiarEspacios(string texto)
        {
            return Regex.Replace(texto.Trim(), @"\s+", " ");
        }

        // Nombre y apellido: mínimo 2 palabras, solo letras
        public static bool NombreApellidoValido(string texto)
        {
            string t = LimpiarEspacios(texto);
            return t.Length <= 60 &&
                   Regex.IsMatch(t, @"^\p{L}[\p{L}'\-]+( \p{L}[\p{L}'\-]+)+$");
        }

        // Para textos de una sola palabra o más (por ejemplo, nombre de un servicio)
        public static bool NombreValido(string texto)
        {
            return Regex.IsMatch(LimpiarEspacios(texto), @"^\p{L}[\p{L} '\-]{1,59}$");
        }

        public static bool TelefonoValido(string texto)
        {
            return Regex.IsMatch(texto, @"^\d{10}$");
        }

        public static bool PatenteValida(string texto)
        {
            return Regex.IsMatch(texto, @"^([A-Z]{2}\d{3}[A-Z]{2}|[A-Z]{3}\d{3})$");
        }

        // Mensajes claros para errores de la base de datos
        public static string MensajeBD(Exception ex, string entidad)
        {
            if (ex is MySqlException m)
            {
                switch (m.Number)
                {
                    case 1062:
                        return "Ya existe un registro con esos datos.";
                    case 1451:
                        return $"No se puede eliminar {entidad} porque está siendo usado en otros registros.";
                    case 1042:
                        return "No se pudo conectar con la base de datos. Verificá que Laragon esté iniciado.";
                }
            }
            return "Ocurrió un error: " + ex.Message;
        }
    }
}