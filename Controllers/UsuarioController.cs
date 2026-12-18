using System.Security.Cryptography;
using Autolavado.Data;
using Autolavado.Models;
using MySqlConnector;

namespace Autolavado.Controllers
{
    // Login: las contraseñas NUNCA se guardan en texto plano.
    // Se guarda "iteraciones.sal.hash" (PBKDF2 con SHA-256 y una sal aleatoria por usuario).
    public class UsuarioController
    {
        private const int Iteraciones = 600_000;
        private const int TamanioSal = 16;
        private const int TamanioHash = 32;

        // Se usa para que tardar lo mismo cuando el usuario no existe
        private static readonly Lazy<string> HashFalso = new(() => GenerarHash("contraseña-falsa"));

        public bool HayUsuarios()
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand("SELECT COUNT(*) FROM usuario", con);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public Usuario Crear(string nombreUsuario, string clave)
        {
            string hash = GenerarHash(clave);
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO usuario (nombre_usuario, clave_hash) VALUES (@usuario, @hash)", con);
            cmd.Parameters.AddWithValue("@usuario", nombreUsuario);
            cmd.Parameters.AddWithValue("@hash", hash);
            cmd.ExecuteNonQuery();
            return new Usuario { Id = (int)cmd.LastInsertedId, NombreUsuario = nombreUsuario };
        }

        // Devuelve el usuario si los datos son correctos, o null si no lo son
        public Usuario? Autenticar(string nombreUsuario, string clave)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand(
                "SELECT id, nombre_usuario, clave_hash FROM usuario WHERE nombre_usuario=@usuario", con);
            cmd.Parameters.AddWithValue("@usuario", nombreUsuario);
            using var dr = cmd.ExecuteReader();
            if (!dr.Read())
            {
                VerificarHash(clave, HashFalso.Value);
                return null;
            }

            if (!VerificarHash(clave, dr.GetString("clave_hash"))) return null;

            return new Usuario
            {
                Id = dr.GetInt32("id"),
                NombreUsuario = dr.GetString("nombre_usuario")
            };
        }

        private static string GenerarHash(string clave)
        {
            byte[] sal = RandomNumberGenerator.GetBytes(TamanioSal);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(clave, sal, Iteraciones, HashAlgorithmName.SHA256, TamanioHash);
            return $"{Iteraciones}.{Convert.ToBase64String(sal)}.{Convert.ToBase64String(hash)}";
        }

        private static bool VerificarHash(string clave, string guardado)
        {
            string[] partes = guardado.Split('.');
            if (partes.Length != 3 || !int.TryParse(partes[0], out int iteraciones)) return false;
            try
            {
                byte[] sal = Convert.FromBase64String(partes[1]);
                byte[] esperado = Convert.FromBase64String(partes[2]);
                byte[] calculado = Rfc2898DeriveBytes.Pbkdf2(
                    clave, sal, iteraciones, HashAlgorithmName.SHA256, esperado.Length);
                return CryptographicOperations.FixedTimeEquals(calculado, esperado);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
