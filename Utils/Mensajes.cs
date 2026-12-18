namespace Autolavado.Utils
{
    // Cuadros de diálogo unificados para todos los formularios
    public static class Mensajes
    {
        public static void Aviso(string mensaje)
        {
            MessageBox.Show(mensaje, "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Error(string mensaje)
        {
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void Info(string mensaje)
        {
            MessageBox.Show(mensaje, "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Confirmar(string pregunta)
        {
            return MessageBox.Show(pregunta, "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
