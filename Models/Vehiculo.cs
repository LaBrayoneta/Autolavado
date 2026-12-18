namespace Autolavado.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }
        public string Patente { get; set; } = "";
        public string? MarcaModelo { get; set; }
        public int IdCliente { get; set; }
        public string ClienteNombre { get; set; } = "";
    }
}