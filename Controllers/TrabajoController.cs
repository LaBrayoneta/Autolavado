using Autolavado.Data;
using Autolavado.Models;
using MySqlConnector;

namespace Autolavado.Controllers
{
    public class TrabajoController
    {
        public List<Trabajo> Listar()
        {
            var lista = new List<Trabajo>();
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand(
                @"SELECT t.id, t.fecha, t.id_vehiculo, t.id_servicio, t.id_empleado,
                         v.patente, s.nombre AS servicio, e.nombre AS empleado,
                         t.precio, t.estado
                  FROM trabajo t
                  JOIN vehiculo v ON v.id = t.id_vehiculo
                  JOIN servicio s ON s.id = t.id_servicio
                  JOIN empleado e ON e.id = t.id_empleado
                  ORDER BY t.fecha DESC", con);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Trabajo
                {
                    Id = dr.GetInt32("id"),
                    Fecha = dr.GetDateTime("fecha"),
                    IdVehiculo = dr.GetInt32("id_vehiculo"),
                    IdServicio = dr.GetInt32("id_servicio"),
                    IdEmpleado = dr.GetInt32("id_empleado"),
                    Patente = dr.GetString("patente"),
                    ServicioNombre = dr.GetString("servicio"),
                    EmpleadoNombre = dr.GetString("empleado"),
                    Precio = dr.GetDecimal("precio"),
                    Estado = dr.IsDBNull(dr.GetOrdinal("estado")) ? "" : dr.GetString("estado")
                });
            }
            return lista;
        }

        public void Agregar(Trabajo t)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand(
                @"INSERT INTO trabajo (fecha, id_vehiculo, id_servicio, id_empleado, precio, estado)
                  VALUES (@fecha, @vehiculo, @servicio, @empleado, @precio, @estado)", con);
            cmd.Parameters.AddWithValue("@fecha", DateTime.Now);
            cmd.Parameters.AddWithValue("@vehiculo", t.IdVehiculo);
            cmd.Parameters.AddWithValue("@servicio", t.IdServicio);
            cmd.Parameters.AddWithValue("@empleado", t.IdEmpleado);
            cmd.Parameters.AddWithValue("@precio", t.Precio);
            cmd.Parameters.AddWithValue("@estado", t.Estado);
            cmd.ExecuteNonQuery();
        }

        public void Modificar(Trabajo t)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand(
                @"UPDATE trabajo SET id_vehiculo=@vehiculo, id_servicio=@servicio,
                         id_empleado=@empleado, precio=@precio, estado=@estado
                  WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@vehiculo", t.IdVehiculo);
            cmd.Parameters.AddWithValue("@servicio", t.IdServicio);
            cmd.Parameters.AddWithValue("@empleado", t.IdEmpleado);
            cmd.Parameters.AddWithValue("@precio", t.Precio);
            cmd.Parameters.AddWithValue("@estado", t.Estado);
            cmd.Parameters.AddWithValue("@id", t.Id);
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand("DELETE FROM trabajo WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public decimal TotalDelDia()
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand(
                @"SELECT COALESCE(SUM(precio), 0) FROM trabajo
                  WHERE DATE(fecha) = CURDATE() AND estado = 'Terminado'", con);
            return Convert.ToDecimal(cmd.ExecuteScalar());
        }
    }
}