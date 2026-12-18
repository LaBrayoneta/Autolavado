using System.Globalization;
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
                   Regex.IsMatch(t, @"^\p{L}[\p{L}'\-]*( \p{L}[\p{L}'\-]*)+$");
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

        // Para nombres de servicios o marca/modelo: letras, números y signos comunes
        public static bool TextoValido(string texto)
        {
            return Regex.IsMatch(LimpiarEspacios(texto), @"^[\p{L}\d][\p{L}\d .,'\-&+()/]{1,59}$");
        }

        // "ab 123-cd" -> "AB123CD"
        public static string NormalizarPatente(string texto)
        {
            return texto.Trim().ToUpperInvariant().Replace(" ", "").Replace("-", "");
        }

        // Acepta "1500", "1500,50", "1500.50", "1.500,50" y "1,500.50".
        // Máximo 2 decimales, mayor a 0 y que entre en DECIMAL(10,2).
        public static bool TryParsePrecio(string? texto, out decimal precio)
        {
            precio = 0;
            if (string.IsNullOrWhiteSpace(texto)) return false;

            string t = texto.Trim().Replace(" ", "").Replace("$", "");
            int ultimaComa = t.LastIndexOf(',');
            int ultimoPunto = t.LastIndexOf('.');
            int sep = Math.Max(ultimaComa, ultimoPunto);

            string entera = t;
            string decimales = "";
            if (sep >= 0)
            {
                bool sepEsDecimal;
                if (ultimaComa >= 0 && ultimoPunto >= 0)
                {
                    sepEsDecimal = true; // si hay de los dos, el último es el decimal
                }
                else
                {
                    char c = t[sep];
                    int veces = t.Count(x => x == c);
                    // "1.500" o "1.500.000" son miles; "15,5" o "15.50" son decimales
                    sepEsDecimal = veces == 1 && (t.Length - sep - 1) != 3;
                }

                if (sepEsDecimal)
                {
                    entera = t[..sep].Replace(".", "").Replace(",", "");
                    decimales = t[(sep + 1)..];
                }
                else
                {
                    entera = t.Replace(".", "").Replace(",", "");
                }
            }

            if (entera.Length == 0) entera = "0";
            if (!entera.All(char.IsAsciiDigit) || !decimales.All(char.IsAsciiDigit)) return false;
            if (decimales.Length > 2) return false;

            string normalizado = decimales.Length > 0 ? entera + "." + decimales : entera;
            if (!decimal.TryParse(normalizado, NumberStyles.Number, CultureInfo.InvariantCulture, out precio))
                return false;

            return precio > 0 && precio < 100000000m;
        }

        // Usuario del login: 3 a 30 caracteres entre letras sin tilde, números, punto y guion bajo
        public static bool UsuarioValido(string texto)
        {
            return Regex.IsMatch(texto, @"^[A-Za-z0-9_.]{3,30}$");
        }

        // Devuelve el motivo si la contraseña no sirve, o null si está bien
        public static string? ProblemaClave(string clave, string usuario)
        {
            if (clave.Length < 8)
                return "La contraseña debe tener al menos 8 caracteres.";
            if (!clave.Any(char.IsLetter) || !clave.Any(char.IsDigit))
                return "La contraseña debe tener al menos una letra y un número.";
            if (string.Equals(clave, usuario, StringComparison.OrdinalIgnoreCase))
                return "La contraseña no puede ser igual al usuario.";
            return null;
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
                    case 1452:
                        return "El dato relacionado (cliente, vehículo, servicio o empleado) ya no existe.";
                    case 1042:
                        return "No se pudo conectar con la base de datos. Verificá que MySQL/MariaDB esté iniciado.";
                    case 1045:
                        return "Usuario o contraseña de la base de datos incorrectos. Revisá appsettings.json.";
                    case 1146:
                        return "Falta una tabla en la base de datos. Ejecutá Database/autolavado.sql para crear la base desde cero.";
                    case 1049:
                        return "No existe la base de datos 'autolavado'. Ejecutá Database/autolavado.sql.";
                }
            }
            return "Ocurrió un error: " + ex.Message;
        }
    }
}