using System;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Diseño
{
    public static class ServicioImagenes
    {
        private static readonly HttpClient http = new HttpClient();

        private static readonly string carpetaCache = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "SeriesPelis",
            "CacheImagenes"
        );

        // Como máximo, cuatro descargas simultáneas.
        private static readonly SemaphoreSlim limiteDescargas =
            new SemaphoreSlim(4);

        private static string ObtenerRutaCache(string url)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(url);
                byte[] hash = sha.ComputeHash(bytes);

                string nombre = BitConverter.ToString(hash)
                    .Replace("-", "");

                return Path.Combine(carpetaCache, nombre + ".img");
            }
        }

        public static async Task<Image> CargarImagenAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return null;

            string ruta = ObtenerRutaCache(url);
            byte[] datos = null;

            // Intentamos leer la caché primero.
            try
            {
                if (File.Exists(ruta))
                    datos = File.ReadAllBytes(ruta);
            }
            catch (IOException)
            {
                datos = null;
            }
            catch (UnauthorizedAccessException)
            {
                datos = null;
            }

            if (datos == null)
            {
                await limiteDescargas.WaitAsync();

                try
                {
                    // Otro control pudo haber descargado la misma URL.
                    try
                    {
                        if (File.Exists(ruta))
                            datos = File.ReadAllBytes(ruta);
                    }
                    catch (IOException)
                    {
                        datos = null;
                    }
                    catch (UnauthorizedAccessException)
                    {
                        datos = null;
                    }

                    if (datos == null)
                    {
                        datos = await http.GetByteArrayAsync(url);

                        try
                        {
                            Directory.CreateDirectory(carpetaCache);

                            string temporal = ruta + "." +
                                Guid.NewGuid().ToString("N") + ".tmp";

                            try
                            {
                                File.WriteAllBytes(temporal, datos);

                                try
                                {
                                    File.Move(temporal, ruta);
                                }
                                catch (IOException)
                                {
                                    // Otro control pudo guardar la misma URL.
                                }
                            }
                            finally
                            {
                                if (File.Exists(temporal))
                                    File.Delete(temporal);
                            }
                        }
                        catch (IOException)
                        {
                            // Podemos mostrar la imagen aunque no se guarde.
                        }
                        catch (UnauthorizedAccessException)
                        {
                            // Sin permisos de escritura, se muestra igualmente.
                        }
                    }
                }
                finally
                {
                    limiteDescargas.Release();
                }
            }

            if (datos == null || datos.Length == 0)
                return null;

            using (MemoryStream ms = new MemoryStream(datos))
            using (Image temporal = Image.FromStream(ms))
            {
                return new Bitmap(temporal);
            }
        }

        public static long ObtenerTamanoCache()
        {
            if (!Directory.Exists(carpetaCache))
                return 0;

            long total = 0;

            foreach (string archivo in Directory.GetFiles(
                carpetaCache, "*", SearchOption.TopDirectoryOnly))
            {
                try
                {
                    total += new FileInfo(archivo).Length;
                }
                catch (IOException)
                {
                    // Ignoramos archivos que no se puedan consultar.
                }
                catch (UnauthorizedAccessException)
                {
                    // Ignoramos archivos sin permisos de lectura.
                }
            }

            return total;
        }
        public static async Task<long> LimpiarCacheAsync()
        {
            // Esperamos a que terminen las descargas activas.
            await limiteDescargas.WaitAsync();

            long espacioLiberado = 0;

            try
            {
                if (!Directory.Exists(carpetaCache))
                    return 0;

                foreach (string archivo in Directory.GetFiles(
                    carpetaCache, "*", SearchOption.TopDirectoryOnly))
                {
                    try
                    {
                        long tamano = new FileInfo(archivo).Length;

                        File.Delete(archivo);

                        // Solo contamos archivos eliminados correctamente.
                        espacioLiberado += tamano;
                    }
                    catch (IOException ex)
                    {
                        System.Diagnostics.Debug.WriteLine(
                            "No se pudo eliminar " + archivo + ": " +
                            ex.Message);
                    }
                    catch (UnauthorizedAccessException ex)
                    {
                        System.Diagnostics.Debug.WriteLine(
                            "Sin permisos para eliminar " + archivo + ": " +
                            ex.Message);
                    }
                }
            }
            finally
            {
                limiteDescargas.Release();
            }

            return espacioLiberado;
        }

    }
}