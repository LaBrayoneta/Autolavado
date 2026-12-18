using Autolavado.Data;
using Autolavado.Models;
using MySqlConnector;

namespace Autolavado.Controllers
{
    public class VehiculoController
    {
        public List<Vehiculo> Listar()
        {
            var lista = new List<Vehiculo>();
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand(
                @"SELECT v.id, v.patente, v.marca_modelo, v.id_cliente, c.nombre
                  FROM vehiculo v
                  JOIN cliente c ON c.id = v.id_cliente", con);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Vehiculo
                {
                    Id = dr.GetInt32("id"),
                    Patente = dr.GetString("patente"),
                    MarcaModelo = dr.IsDBNull(dr.GetOrdinal("marca_modelo")) ? null : dr.GetString("marca_modelo"),
                    IdCliente = dr.GetInt32("id_cliente"),
                    ClienteNombre = dr.GetString("nombre")
                });
            }
            return lista;
        }

        public bool ExistePatente(string patente, int idExcluir)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM vehiculo WHERE patente=@patente AND id<>@id", con);
            cmd.Parameters.AddWithValue("@patente", patente);
            cmd.Parameters.AddWithValue("@id", idExcluir);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public void Agregar(Vehiculo v)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO vehiculo (patente, marca_modelo, id_cliente) VALUES (@patente, @marca, @cliente)", con);
            cmd.Parameters.AddWithValue("@patente", v.Patente);
            cmd.Parameters.AddWithValue("@marca", (object?)v.MarcaModelo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@cliente", v.IdCliente);
            cmd.ExecuteNonQuery();
        }

        public void Modificar(Vehiculo v)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand(
                "UPDATE vehiculo SET patente=@patente, marca_modelo=@marca, id_cliente=@cliente WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@patente", v.Patente);
            cmd.Parameters.AddWithValue("@marca", (object?)v.MarcaModelo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@cliente", v.IdCliente);
            cmd.Parameters.AddWithValue("@id", v.Id);
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var con = Conexion.ObtenerConexion();
            con.Open();
            using var cmd = new MySqlCommand("DELETE FROM vehiculo WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}