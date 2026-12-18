namespace Autolavado.Models
{
    public class Trabajo
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime? FechaFin { get; set; }
        public int IdVehiculo { get; set; }
        public int IdServicio { get; set; }
        public int IdEmpleado { get; set; }
        public string Patente { get; set; } = "";
        public string ServicioNombre { get; set; } = "";
        public string EmpleadoNombre { get; set; } = "";
        public decimal Precio { get; set; }
        public string Estado { get; set; } = EstadoTrabajo.Pendiente;
    }
}
