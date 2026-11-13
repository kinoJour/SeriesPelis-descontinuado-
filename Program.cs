using System;
using System.Windows.Forms;

namespace Diseño
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Cargamos el token desde config.json antes de abrir cualquier ventana
            API.AppConfig.Cargar();
            Application.Run(new FormInicio());

        }
    }
}