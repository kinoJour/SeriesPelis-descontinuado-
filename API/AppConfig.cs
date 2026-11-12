using System;
using System.IO;
using Newtonsoft.Json;

namespace API
{
    public static class AppConfig
    {
        public static string TmdbAccessToken { get; private set; }

        public static void Cargar()
        {
            // BaseDirectory funciona en cualquier tipo de proyecto sin depender de WinForms
            string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");

            if (!File.Exists(ruta))
            {
                throw new FileNotFoundException("No se encontró el archivo config.json en la carpeta de ejecución.");
            }

            string json = File.ReadAllText(ruta);
            var config = JsonConvert.DeserializeObject<ConfigModel>(json);

            if (config != null)
            {
                TmdbAccessToken = config.TmdbAccessToken;
            }
        }
    }

    public class ConfigModel
    {
        public string TmdbAccessToken { get; set; }
    }
}