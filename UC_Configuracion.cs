using System;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace Diseño
{
    public partial class UC_Configuracion : UserControl
    {
        public UC_Configuracion()
        {
            InitializeComponent();
        }
        private string FormatearTamano(long bytes)
        {
            string[] unidades = { "B", "KB", "MB", "GB" };

            double tamano = bytes;
            int unidad = 0;

            while (tamano >= 1024 && unidad < unidades.Length - 1)
            {
                tamano /= 1024;
                unidad++;
            }

            return $"{tamano:0.##} {unidades[unidad]}";
        }

        private void ActualizarEstadoCache()
        {
            long bytes = ServicioImagenes.ObtenerTamanoCache();

            lblEstadoCache.Text =
                FormatearTamano(bytes);
        }

        private async void btnLimpiarCache_Click(object sender, System.EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Querés eliminar las imágenes guardadas en caché?\n\n" +"Los contenidos y la base de datos no se modificarán.","Limpiar caché de imágenes",MessageBoxButtons.YesNo,MessageBoxIcon.Question
                );
            if (respuesta != DialogResult.Yes)
                return;

            btnLimpiarCache.Enabled = false;

            try
            {
                long liberado =
                    await ServicioImagenes.LimpiarCacheAsync();

                ActualizarEstadoCache();

                MessageBox.Show(
                    "Espacio liberado: " + FormatearTamano(liberado),
                    "Caché de imágenes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            finally
            {
                btnLimpiarCache.Enabled = true;
            }
        }
        private void UC_Configuracion_Load(object sender, System.EventArgs e)
        {
            ActualizarEstadoCache();

            // Cada vez que la pantalla se dibuje, le pide al formulario principal que la pinte 
            // según el tema guardado por el usuario
            if (this.ParentForm is FormInicio formPrincipal)
            {
                formPrincipal.ActualizarTemaVisualGlobal();
            }
            // 1. Invertimos el booleano guardado directamente (si era true pasa a false y viceversa)
            bool nuevoEstadoOscuro = !Properties.Settings.Default.ModoOscuro;
            // 2. Cambiamos el texto del botón para que el usuario sepa qué pasará al tocarlo
            btnCambiarTema.Text = nuevoEstadoOscuro ? "PONER MODO CLARO" : "PONER MODO OSCURO";

            // Forzamos la carga de íconos locales al abrir
            ActualizarIconosConfiguracion();
        }
        public class GestorRespaldo
        {
            private static string rutaBaseDatos = "MiCatalogoCineV2.db";

            // Exportar: Copia la base actual a donde el usuario elija
            public static void ExportarBiblioteca()
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Respaldo de Catálogo (*.bak)|*.bak";
                    sfd.Title = "Guardar copia de seguridad del catálogo";
                    sfd.FileName = $"Respaldo_Catalogo_{DateTime.Now:yyyyMMdd}";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            // Copiamos el archivo de la base de datos a la ruta elegida
                            File.Copy(rutaBaseDatos, sfd.FileName, overwrite: true);
                            MessageBox.Show("¡Biblioteca exportada con éxito!", "Copia de Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error al exportar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }

            // Importar: Pisa la base actual con un archivo de respaldo anterior
            public static bool ImportarBiblioteca()
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Respaldo de Catálogo (*.bak)|*.bak";
                    ofd.Title = "Seleccionar archivo de copia de seguridad";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        var respuesta = MessageBox.Show(
                            "¡Atención! Al cargar esta biblioteca se reemplazarán de forma permanente todas las películas y series actuales.\n¿Deseas continuar?",
                            "Confirmar restauración",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning
                        );

                        if (respuesta == DialogResult.Yes)
                        {
                            try
                            {
                                // Para poder pisar el archivo sin errores, forzamos el cierre de conexiones activas
                                SQLiteConnection.ClearAllPools();

                                File.Copy(ofd.FileName, rutaBaseDatos, overwrite: true);
                                MessageBox.Show("¡Biblioteca restaurada con éxito! La aplicación se actualizará.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return true;
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Error al importar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                return false;
            }
        }

        public void ActualizarIconosConfiguracion()
        {
            // Buscamos el formulario principal y le pedimos que le ponga los íconos a nuestros botones locales
            if (this.ParentForm is FormInicio formPrincipal)
            {
                // Al estar ACÁ ADENTRO, btnLimpiarCache es perfectamente accesible
                formPrincipal.AsignarIconoDinamico(btnLimpiarCache, "ico_clean");
                formPrincipal.AsignarIconoDinamico(btnExportarBD, "ico_exportar");
                formPrincipal.AsignarIconoDinamico(btnImportarBD, "ico_importar");
                formPrincipal.AsignarIconoDinamico(btnCambiarTema, "ico_tema");
            }
        }

        private void btnExportarBD_Click(object sender, EventArgs e)
        {
            GestorRespaldo.ExportarBiblioteca();
        }

        private void btnImportarBD_Click(object sender, EventArgs e)
        {
            GestorRespaldo.ImportarBiblioteca();
        }

        private void btnAplicarTema_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnCambiarTema_Click(object sender, EventArgs e)
        {
            // 1. Invertimos el booleano guardado directamente (si era true pasa a false y viceversa)
            bool nuevoEstadoOscuro = !Properties.Settings.Default.ModoOscuro;

            Properties.Settings.Default.ModoOscuro = nuevoEstadoOscuro;
            Properties.Settings.Default.Save();

            // 2. Cambiamos el texto del botón para que el usuario sepa qué pasará al tocarlo
            btnCambiarTema.Text = nuevoEstadoOscuro ? "PONER MODO CLARO" : "PONER MODO OSCURO";

            // 3. Llamamos a la actualización global (que ahora SÍ le pondrá la imagen porque es un Button)
            if (this.ParentForm is FormInicio formPrincipal)
            {
                formPrincipal.ActualizarTemaVisualGlobal();
            }
        }
    }
}
