using System.IO;
using System.Data.SQLite;

namespace Datos
{
    public static class ConexionSQLite
    {
        // El archivo se guardará en la misma carpeta donde se ejecuta el programa (.exe)
        private static string nombreBaseDatos = "MiCatalogoCineV2.db";

        // Y dentro del queryTabla agregás:
        // Formato TEXT NOT NULL,
        private static string cadenaConexion = $"Data Source={nombreBaseDatos};Version=3;";

        // Método para obtener la conexión abierta listo para usar
        public static SQLiteConnection ObtenerConexion()
        {
            SQLiteConnection conexion = new SQLiteConnection(cadenaConexion);
            conexion.Open();
            return conexion;
        }

        // Este método lo llamaremos una sola vez al iniciar la app para preparar todo
        public static void InicializarBaseDatos()
        {
            // Si el archivo .db no existe, SQLite lo crea automáticamente al abrir la conexión
            if (!File.Exists(nombreBaseDatos))
            {
                using (var conexion = ObtenerConexion())
                {
                    // Creamos la tabla con los campos exactos que definimos (ahora con URLs)
                    string queryTabla = @"
                        CREATE TABLE IF NOT EXISTS Catatogo (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Tipo TEXT NOT NULL,
                            Titulo TEXT NOT NULL,
                            Anio INTEGER,
                            Genero,
                            Categoria TEXT NOT NULL,
                            Sinopsis TEXT,
                            Puntaje REAL,
                            Estado TEXT,
                            EsFavorito INTEGER DEFAULT 0,
                            UrlPortada TEXT,
                            UrlFondo TEXT,
                            UrlTrailer TEXT
                        );";

                    using (SQLiteCommand comando = new SQLiteCommand(queryTabla, conexion))
                    {
                        comando.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}