namespace Autolavado.Models
{
    // Estados posibles de un trabajo. Deben coincidir con el CHECK de la tabla trabajo.
    public static class EstadoTrabajo
    {
        public const string Pendiente = "Pendiente";
        public const string Terminado = "Terminado";

        public static readonly string[] Todos = { Pendiente, Terminado };

        public static bool EsValido(string? estado)
        {
            return estado != null && Array.IndexOf(Todos, estado) >= 0;
        }
    }
}
