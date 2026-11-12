using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace API
{
    public class Metodos
    {
        public static async Task<Objetos.TmdbResultado> ObtenerDesdeUrlAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return null;

            url = url.Trim();

            // Detectar si es película
            var matchMovie = Regex.Match(url, @"themoviedb\.org/movie/(\d+)", RegexOptions.IgnoreCase);
            if (matchMovie.Success)
            {
                string id = matchMovie.Groups[1].Value;
                return await ObtenerPeliculaAsync(id);
            }

            // Detectar si es serie
            var matchTv = Regex.Match(url, @"themoviedb\.org/tv/(\d+)", RegexOptions.IgnoreCase);
            if (matchTv.Success)
            {
                string id = matchTv.Groups[1].Value;
                return await ObtenerSerieAsync(id);
            }

            // Si no coincide con ninguna URL válida
            return null;
        }

        private static  async Task<Objetos.TmdbResultado> ObtenerPeliculaAsync(string id)
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = 

                new AuthenticationHeaderValue("Bearer", AppConfig.TmdbAccessToken);

            var response = await client.GetAsync($"https://api.themoviedb.org/3/movie/{id}?language=es-ES&append_to_response=videos");
            if (!response.IsSuccessStatusCode)
                return null;

            string json = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            return new Objetos.TmdbResultado
            {
                Tipo = "Pelicula",
                Titulo = root.GetProperty("title").GetString(),
                Año = ExtraerAño(root, "release_date"),
                Genero = ExtraerGeneros(root),
                Categoria = DeterminarCategoria(root),
                UrlPortada = ConstruirUrlImagen(root, "poster_path"),
                UrlFondo = ConstruirUrlImagen(root, "backdrop_path"),
                UrlTrailer = ExtraerTrailer(root),
                Sinopsis = root.TryGetProperty("overview", out var overview) ? overview.GetString() : null
            };
        }

        private static async Task<Objetos.TmdbResultado> ObtenerSerieAsync(string id)
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", AppConfig.TmdbAccessToken);

            var response = await client.GetAsync($"https://api.themoviedb.org/3/tv/{id}?language=es-ES&append_to_response=videos");
            if (!response.IsSuccessStatusCode)
                return null;

            string json = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            return new Objetos.TmdbResultado
            {
                Tipo = "Serie",
                Titulo = root.GetProperty("name").GetString(),
                Año = ExtraerAño(root, "first_air_date"),
                Genero = ExtraerGeneros(root),
                Categoria = DeterminarCategoria(root),
                UrlPortada = ConstruirUrlImagen(root, "poster_path"),
                UrlFondo = ConstruirUrlImagen(root, "backdrop_path"),
                UrlTrailer=ExtraerTrailer(root),
                Sinopsis = root.TryGetProperty("overview", out var overview) ? overview.GetString() : null
            };
        }

        private static readonly Dictionary<string, string> MapeoGeneros = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // Géneros combinados (los que te están fallando)
            { "Action & Adventure", "Acción" },
            { "Sci-Fi & Fantasy", "Ciencia ficción" },
            { "War & Politics", "Bélica" },
            // Versiones en español que a veces devuelve TMDB
            { "Acción y aventura", "Acción" },
            { "Ciencia ficción y fantasía", "Ciencia ficción" },
            { "Bélica y política", "Bélica" },
            { "Acción & Aventura", "Acción" },
            { "Sci-Fi & Fantasía", "Ciencia ficción" }
        };

        // --- Métodos auxiliares ---

        private static int? ExtraerAño(JsonElement root, string campoFecha)
        {
            if (root.TryGetProperty(campoFecha, out var fecha) && fecha.ValueKind == JsonValueKind.String)
            {
                string fechaStr = fecha.GetString();
                if (!string.IsNullOrEmpty(fechaStr) && fechaStr.Length >= 4)
                {
                    if (int.TryParse(fechaStr.Substring(0, 4), out int año))
                        return año;
                }
            }
            return null;
        }
        // Método auxiliar para no repetir código
        private static void AgregarSiNoExiste(List<string> lista, string genero)
        {
            if (!lista.Contains(genero))
                lista.Add(genero);
        }
        private static string ExtraerGeneros(JsonElement root)
        {
            if (!root.TryGetProperty("genres", out var genres) || genres.ValueKind != JsonValueKind.Array)
                return null;

            var generosFinales = new List<string>();

            foreach (var g in genres.EnumerateArray())
            {
                if (!g.TryGetProperty("name", out var nameProp))
                    continue;

                string nombreTmdb = nameProp.GetString()?.Trim();
                if (string.IsNullOrEmpty(nombreTmdb))
                    continue;

                // --- Casos especiales de géneros combinados ---
                if (nombreTmdb.Equals("Action & Adventure", StringComparison.OrdinalIgnoreCase) ||
                    nombreTmdb.Equals("Acción y aventura", StringComparison.OrdinalIgnoreCase))
                {
                    AgregarSiNoExiste(generosFinales, "Acción");
                    AgregarSiNoExiste(generosFinales, "Aventura");
                }
                else if (nombreTmdb.Equals("Sci-Fi & Fantasy", StringComparison.OrdinalIgnoreCase) ||
                         nombreTmdb.Equals("Ciencia ficción y fantasía", StringComparison.OrdinalIgnoreCase))
                {
                    AgregarSiNoExiste(generosFinales, "Ciencia ficción");
                    AgregarSiNoExiste(generosFinales, "Fantasía");
                }
                else if (nombreTmdb.Equals("War & Politics", StringComparison.OrdinalIgnoreCase) ||
                         nombreTmdb.Equals("Bélica y política", StringComparison.OrdinalIgnoreCase))
                {
                    AgregarSiNoExiste(generosFinales, "Bélica");
                }
                else
                {
                    // Género normal → usamos el diccionario
                    if (MapeoGeneros.TryGetValue(nombreTmdb, out string nombreMapeado))
                    {
                        AgregarSiNoExiste(generosFinales, nombreMapeado);
                    }
                    else
                    {
                        AgregarSiNoExiste(generosFinales, nombreTmdb);
                    }
                }
            }

            return generosFinales.Count > 0 ? string.Join(", ", generosFinales) : null;
        }

        private static string DeterminarCategoria(JsonElement root)
        {
            if (root.TryGetProperty("genres", out var genres) && genres.ValueKind == JsonValueKind.Array)
            {
                foreach (var genero in genres.EnumerateArray())
                {
                    if (genero.TryGetProperty("id", out var id) && id.GetInt32() == 16)
                    {
                        return "Anime";
                    }
                }
            }
            return "Live Action";
        }

        private static string ExtraerTrailer(JsonElement root)
        {
            if (!root.TryGetProperty("videos", out var videosObj))
                return null;

            if (!videosObj.TryGetProperty("results", out var results) || results.ValueKind != JsonValueKind.Array)
                return null;

            foreach (var video in results.EnumerateArray())
            {
                string tipo = video.TryGetProperty("type", out var t) ? t.GetString() : "";
                string sitio = video.TryGetProperty("site", out var s) ? s.GetString() : "";
                string key = video.TryGetProperty("key", out var k) ? k.GetString() : null;

                // Priorizamos Trailers oficiales de YouTube
                if (tipo == "Trailer" && sitio == "YouTube" && !string.IsNullOrEmpty(key))
                {
                    return $"https://www.youtube.com/watch?v={key}";
                }
            }

            // Si no encontró Trailer, buscamos cualquier video de YouTube
            foreach (var video in results.EnumerateArray())
            {
                string sitio = video.TryGetProperty("site", out var s) ? s.GetString() : "";
                string key = video.TryGetProperty("key", out var k) ? k.GetString() : null;

                if (sitio == "YouTube" && !string.IsNullOrEmpty(key))
                {
                    return $"https://www.youtube.com/watch?v={key}";
                }
            }

            return null;
        }

        private static string ConstruirUrlImagen(JsonElement root, string campo)
        {
            if (root.TryGetProperty(campo, out var path) && path.ValueKind == JsonValueKind.String)
            {
                string pathStr = path.GetString();
                if (!string.IsNullOrEmpty(pathStr))
                    return $"https://image.tmdb.org/t/p/w1280{pathStr}";  // w500 es un buen tamaño
            }
            return null;
        }
    }
}
