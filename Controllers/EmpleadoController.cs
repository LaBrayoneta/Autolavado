using Autolavado.Data;
using Autolavado.Models;
using MySqlConnector;

namespace Autolavado.Controllers
{
    public class EmpleadoController
    {
        public List<Empleado> Listar()
        {
            var lista = new List<Empleado>();
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand("SELECT id, nombre, telefono FROM empleado", con);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Empleado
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
                "SELECT COUNT(*) FROM empleado WHERE telefono=@tel AND id<>@id", con);
            cmd.Parameters.AddWithValue("@tel", telefono);
            cmd.Parameters.AddWithValue("@id", idExcluir);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public void Agregar(Empleado emp)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO empleado (nombre, telefono) VALUES (@nombre, @telefono)", con);
            cmd.Parameters.AddWithValue("@nombre", emp.Nombre);
            cmd.Parameters.AddWithValue("@telefono", (object?)emp.Telefono ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public void Modificar(Empleado emp)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand(
                "UPDATE empleado SET nombre=@nombre, telefono=@telefono WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@nombre", emp.Nombre);
            cmd.Parameters.AddWithValue("@telefono", (object?)emp.Telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@id", emp.Id);
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand("DELETE FROM empleado WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}