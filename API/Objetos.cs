namespace API
{
    public class Objetos
    {
        public class TmdbResultado
        {
            public string Tipo { get; set; }           // "Pelicula" o "Serie"
            public string Titulo { get; set; }
            public int? Año { get; set; }
            public string Genero { get; set; }         // Ej: "Acción, Ciencia ficción"
            public string Categoria { get; set; }
            public string UrlPortada { get; set; }
            public string UrlFondo { get; set; }
            public string Sinopsis { get; set; }
            public string UrlTrailer { get; set; }
        }
    }
}
