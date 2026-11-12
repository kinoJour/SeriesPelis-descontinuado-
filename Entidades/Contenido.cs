namespace Entidades
{
    public class Contenido
    {
        // El ID será la clave primaria autoincremental en SQLite
        public int Id { get; set; }
        // "Pelicula" o "Serie"
        public string Tipo { get; set; }
        public string Titulo { get; set; }
        public int Anio { get; set; }
        public string Genero { get; set; }
        public string Categoria { get; set; } // Guardará "Anime" o "Live Action"

        public string Sinopsis { get; set; }
        // Calificación (pueden ser estrellas o puntaje del 1 al 10)
        public double Puntaje { get; set; }
        // "Pendiente", "Viendo", "Terminada"
        public string Estado { get; set; }
        // El corazoncito (true = favorito, false = común)
        public bool EsFavorito { get; set; }
        // Rutas locales a los archivos de imagen (.jpg o .png)
        public string UrlPortada { get; set; }
        public string UrlFondo { get; set; }
        // Link de YouTube para el tráiler
        public string UrlTrailer { get; set; }
    }
}