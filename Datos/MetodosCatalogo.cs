using System;
using System.Collections.Generic;
using System.Data.SQLite;
using Entidades;

namespace Datos
{
    public static class MetodosCatalogo
    {
        // Método que recibe el objeto Contenido cargado y lo inserta en SQLite
        public static bool Insertar(Contenido nuevoContenido)
        {
            bool exito = false;

            using (SQLiteConnection conexion = ConexionSQLite.ObtenerConexion())
            {
                string query = @"
                    INSERT INTO Catatogo 
                    (Tipo, Titulo, Anio, Genero, Categoria, Sinopsis, Puntaje, Estado, EsFavorito, UrlPortada, UrlFondo, UrlTrailer) 
                    VALUES 
                    (@Tipo, @Titulo, @Anio, @Genero, @Categoria, @Sinopsis, @Puntaje, @Estado, @EsFavorito, @UrlPortada, @UrlFondo, @UrlTrailer);";

                using (SQLiteCommand comando = new SQLiteCommand(query, conexion))
                {
                    // Pasamos los parámetros de forma segura para evitar errores de sintaxis
                    comando.Parameters.AddWithValue("@Tipo", nuevoContenido.Tipo);
                    comando.Parameters.AddWithValue("@Titulo", nuevoContenido.Titulo);
                    comando.Parameters.AddWithValue("@Anio", nuevoContenido.Anio);
                    comando.Parameters.AddWithValue("@Genero", nuevoContenido.Genero);
                    comando.Parameters.AddWithValue("@Categoria", nuevoContenido.Categoria);
                    comando.Parameters.AddWithValue("@Sinopsis", nuevoContenido.Sinopsis);
                    comando.Parameters.AddWithValue("@Puntaje", nuevoContenido.Puntaje);
                    comando.Parameters.AddWithValue("@Estado", nuevoContenido.Estado);

                    // En SQLite, guardamos booleanos como 1 (true) o 0 (false)
                    comando.Parameters.AddWithValue("@EsFavorito", nuevoContenido.EsFavorito ? 1 : 0);

                    comando.Parameters.AddWithValue("@UrlPortada", nuevoContenido.UrlPortada);
                    comando.Parameters.AddWithValue("@UrlFondo", nuevoContenido.UrlFondo);
                    comando.Parameters.AddWithValue("@UrlTrailer", nuevoContenido.UrlTrailer);

                    // Ejecutamos la consulta. Si afecta a más de 0 filas, fue un éxito
                    int filasAfectadas = comando.ExecuteNonQuery();
                    if (filasAfectadas > 0)
                    {
                        exito = true;
                    }
                }
            }
            return exito;
        }

        // Nuevo método para obtener contenidos filtrados
        public static List<Contenido> ObtenerLista(string categoriaFiltro = null, bool soloFavoritos = false, string tipoFiltro = null, string textoBusqueda =null, string generoFiltro = null)
        {
            List<Contenido> lista = new List<Contenido>();

            using (SQLiteConnection conexion = ConexionSQLite.ObtenerConexion())
            {
                // Consulta base
                string query = "SELECT * FROM Catatogo WHERE 1=1";

                // Filtros combinados (se añaden solo si se necesitan)
                if (!string.IsNullOrEmpty(categoriaFiltro))
                {
                    query += " AND Categoria = @Categoria";
                }
                if (soloFavoritos)
                {
                    query += " AND EsFavorito = 1";
                }
                if (!string.IsNullOrEmpty(tipoFiltro)) query += " AND Tipo = @Tipo";

                // El buscador usa LIKE para coincidencias parciales (ej: "your" encuentra "Your Name")
                if (!string.IsNullOrEmpty(textoBusqueda)) query += " AND Titulo LIKE @Busqueda";

                if (!string.IsNullOrEmpty(generoFiltro))
                {
                    // Separamos el string que viene con comas en un arreglo limpio de géneros
                    string[] generosAFiltrar = generoFiltro.Split(new string[] { ", " }, StringSplitOptions.None);

                    // Armamos sub-consultas dinámicas por cada género marcado usando OR o AND según prefieras
                    // (Usa 'AND' si querés que la película cumpla con TODOS los géneros marcados a la vez)
                    for (int i = 0; i < generosAFiltrar.Length; i++)
                    {
                        query += $" AND Genero LIKE @Genero{i}";
                    }
                }

                using (SQLiteCommand comando = new SQLiteCommand(query, conexion))
                {
                    if (!string.IsNullOrEmpty(categoriaFiltro)) comando.Parameters.AddWithValue("@Categoria", categoriaFiltro);
                    if (!string.IsNullOrEmpty(tipoFiltro)) comando.Parameters.AddWithValue("@Tipo", tipoFiltro);
                    if (!string.IsNullOrEmpty(textoBusqueda)) comando.Parameters.AddWithValue("@Busqueda", "%" + textoBusqueda + "%");
                    // Al momento de pasar los parámetros:
                    if (!string.IsNullOrEmpty(generoFiltro))
                    {
                        string[] generosAFiltrar = generoFiltro.Split(new string[] { ", " }, StringSplitOptions.None);
                        for (int i = 0; i < generosAFiltrar.Length; i++)
                        {
                            comando.Parameters.AddWithValue($"@Genero{i}", "%" + generosAFiltrar[i] + "%");
                        }
                    }

                    // Al momento de pasar los parámetros:
                    if (!string.IsNullOrEmpty(generoFiltro))
                    {
                        string[] generosAFiltrar = generoFiltro.Split(new string[] { ", " }, StringSplitOptions.None);
                        for (int i = 0; i < generosAFiltrar.Length; i++)
                        {
                            comando.Parameters.AddWithValue($"@Genero{i}", "%" + generosAFiltrar[i] + "%");
                        }
                    }

                    using (SQLiteDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            Contenido item = new Contenido
                            {
                                Id = Convert.ToInt32(lector["Id"]),
                                Tipo = lector["Tipo"].ToString(),
                                Titulo = lector["Titulo"].ToString(),
                                Anio = Convert.ToInt32(lector["Anio"]),
                                Genero = lector["Genero"].ToString(),
                                Categoria = lector["Categoria"].ToString(),
                                Sinopsis = lector["Sinopsis"].ToString(),
                                Puntaje = Convert.ToDouble(lector["Puntaje"]),
                                Estado = lector["Estado"].ToString(),
                                // Convertimos el 1 de SQLite a true, o 0 a false
                                EsFavorito = Convert.ToInt32(lector["EsFavorito"]) == 1,
                                UrlPortada = lector["UrlPortada"].ToString(),
                                UrlFondo = lector["UrlFondo"].ToString(),
                                UrlTrailer = lector["UrlTrailer"].ToString()
                            };
                            lista.Add(item);
                        }
                    }
                }
            }
            return lista;
        }
        public static bool ActualizarFavorito(int id, bool esFavorito)
        {
            bool exito = false;
            using (SQLiteConnection conexion = ConexionSQLite.ObtenerConexion())
            {
                // En SQLite el booleano se guarda como 1 (true) o 0 (false)
                string query = "UPDATE Catatogo SET EsFavorito = @EsFavorito WHERE Id = @Id;";

                using (SQLiteCommand comando = new SQLiteCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@EsFavorito", esFavorito ? 1 : 0);
                    comando.Parameters.AddWithValue("@Id", id);

                    int filasAfectadas = comando.ExecuteNonQuery();
                    if (filasAfectadas > 0) exito = true;
                }
            }
            return exito;
        }
        public static bool Eliminar(int id)
        {
            bool exito = false;
            using (SQLiteConnection conexion = ConexionSQLite.ObtenerConexion())
            {
                string query = "DELETE FROM Catatogo WHERE Id = @Id;";

                using (SQLiteCommand comando = new SQLiteCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", id);

                    int filasAfectadas = comando.ExecuteNonQuery();
                    if (filasAfectadas > 0)
                    {
                        exito = true;
                    }
                }
            }
            return exito;
        }
        public static bool Modificar(Contenido contenidoEditado)
        {
            bool exito = false;
            using (SQLiteConnection conexion = ConexionSQLite.ObtenerConexion())
            {
                // Usamos UPDATE y filtramos por el Id único para no pisar otros registros
                string query = @"
            UPDATE Catatogo 
            SET Tipo = @Tipo, Categoria = @Categoria, Titulo = @Titulo, Anio = @Anio, 
                Genero = @Genero, Sinopsis = @Sinopsis, Puntaje = @Puntaje, Estado = @Estado, 
                UrlPortada = @UrlPortada, UrlFondo = @UrlFondo, UrlTrailer = @UrlTrailer
            WHERE Id = @Id;";

                using (SQLiteCommand comando = new SQLiteCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@Tipo", contenidoEditado.Tipo);
                    comando.Parameters.AddWithValue("@Categoria", contenidoEditado.Categoria);
                    comando.Parameters.AddWithValue("@Titulo", contenidoEditado.Titulo);
                    comando.Parameters.AddWithValue("@Anio", contenidoEditado.Anio);
                    comando.Parameters.AddWithValue("@Genero", contenidoEditado.Genero);
                    comando.Parameters.AddWithValue("@Sinopsis", contenidoEditado.Sinopsis);
                    comando.Parameters.AddWithValue("@Puntaje", contenidoEditado.Puntaje);
                    comando.Parameters.AddWithValue("@Estado", contenidoEditado.Estado);
                    comando.Parameters.AddWithValue("@UrlPortada", contenidoEditado.UrlPortada);
                    comando.Parameters.AddWithValue("@UrlFondo", contenidoEditado.UrlFondo);
                    comando.Parameters.AddWithValue("@UrlTrailer", contenidoEditado.UrlTrailer);
                    comando.Parameters.AddWithValue("@Id", contenidoEditado.Id); // <-- El ID le dice a cuál modificar

                    int filasAfectadas = comando.ExecuteNonQuery();
                    if (filasAfectadas > 0) exito = true;
                }
            }
            return exito;
        }

    }
}