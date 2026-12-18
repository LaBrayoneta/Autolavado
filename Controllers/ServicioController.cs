using Autolavado.Data;
using Autolavado.Models;
using MySqlConnector;

namespace Autolavado.Controllers
{
    public class ServicioController
    {
        public List<Servicio> Listar()
        {
            var lista = new List<Servicio>();
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand("SELECT id, nombre, precio FROM servicio", con);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Servicio
                {
                    Id = dr.GetInt32("id"),
                    Nombre = dr.GetString("nombre"),
                    Precio = dr.GetDecimal("precio")
                });
            }
            return lista;
        }

        public bool ExisteNombre(string nombre, int idExcluir)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM servicio WHERE nombre=@nombre AND id<>@id", con);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@id", idExcluir);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public void Agregar(Servicio s)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO servicio (nombre, precio) VALUES (@nombre, @precio)", con);
            cmd.Parameters.AddWithValue("@nombre", s.Nombre);
            cmd.Parameters.AddWithValue("@precio", s.Precio);
            cmd.ExecuteNonQuery();
        }

        public void Modificar(Servicio s)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand(
                "UPDATE servicio SET nombre=@nombre, precio=@precio WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@nombre", s.Nombre);
            cmd.Parameters.AddWithValue("@precio", s.Precio);
            cmd.Parameters.AddWithValue("@id", s.Id);
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand("DELETE FROM servicio WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}