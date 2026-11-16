namespace Diseño.Servicios
{
    public enum PerfilPantalla
    {
        Automatico,
        Compacto,
        Estandar,
        Completo
    }

    public class ConfiguracionPantalla
    {
        public PerfilPantalla Perfil { get; set; }

        // Escala adicional de la interfaz.
        public float EscalaPersonalizada { get; set; }

        public bool AdaptacionAutomatica { get; set; }

        public ConfiguracionPantalla()
        {
            Perfil = PerfilPantalla.Automatico;
            EscalaPersonalizada = 1.0f;
            AdaptacionAutomatica = true;
        }
    }
}