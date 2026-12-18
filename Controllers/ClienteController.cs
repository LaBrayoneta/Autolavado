using Autolavado.Data;
using Autolavado.Models;
using MySqlConnector;

namespace Autolavado.Controllers
{
    public class ClienteController
    {
        public List<Cliente> Listar()
        {
            var lista = new List<Cliente>();
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand("SELECT id, nombre, telefono FROM cliente", con);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Cliente
                {
                    Id = dr.GetInt32("id"),
                    Nombre = dr.GetString("nombre"),
                    Telefono = dr.IsDBNull(dr.GetOrdinal("telefono")) ? null : dr.GetString("telefono")
                });
            }
            return lista;
        }

        public bool ExisteTelefono(string telefono, int idExcluir)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM cliente WHERE telefono=@tel AND id<>@id", con);
            cmd.Parameters.AddWithValue("@tel", telefono);
            cmd.Parameters.AddWithValue("@id", idExcluir);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public void Agregar(Cliente c)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO cliente (nombre, telefono) VALUES (@nombre, @telefono)", con);
            cmd.Parameters.AddWithValue("@nombre", c.Nombre);
            cmd.Parameters.AddWithValue("@telefono", (object?)c.Telefono ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public void Modificar(Cliente c)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand(
                "UPDATE cliente SET nombre=@nombre, telefono=@telefono WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@nombre", c.Nombre);
            cmd.Parameters.AddWithValue("@telefono", (object?)c.Telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@id", c.Id);
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand("DELETE FROM cliente WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}