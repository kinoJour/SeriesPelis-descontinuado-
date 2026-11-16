using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entidades;

namespace Diseño
{
    public partial class FormDetalle : Form
    {
        // Variable interna para recordar qué contenido estamos mostrando
        private readonly Contenido contenidoActual;

        private static readonly HttpClient _http = new HttpClient();

        // Modificamos el constructor para exigir el objeto Contenido
        public FormDetalle(Contenido contenido)
        {
            InitializeComponent();
            contenidoActual = contenido;

            
            picPortada.BringToFront();
        }

        private async void CargarDatosEnPantalla()
        {
            // Cambia el título de la barra superior de la ventana flotante
            Text = $"{contenidoActual.Titulo} ({contenidoActual.Anio})";
            // 1. Carga los textos
            lblTitulo.BackColor = Color.FromArgb(150, 25, 15, 45);
            lblTitulo.Text = contenidoActual.Titulo;

            lblTipo.BackColor = Color.FromArgb(150, 25, 15, 45);
            lblTipo.Text = $"{contenidoActual.Tipo}";

            lblAnio.BackColor = Color.FromArgb(150, 25, 15, 45);
            lblAnio.Text = $"{contenidoActual.Anio}";

            string primerGenero = contenidoActual.Genero.Split(',')[0].Trim();
            lblGenero.BackColor = Color.FromArgb(150, 25, 15, 45);
            lblGenero.Text = primerGenero;
            lblTodosGeneros.Text = contenidoActual.Genero;

            lblCategoria.BackColor = Color.FromArgb(150, 25, 15, 45);
            lblCategoria.Text = $"{contenidoActual.Categoria}";

            lblPuntaje.BackColor = Color.FromArgb(150, 25, 15, 45);
            lblPuntaje.Text = $"{contenidoActual.Puntaje} / 10";

            lblEstado.BackColor = Color.FromArgb(150, 25, 15, 45);
            lblEstado.Text = $"{contenidoActual.Estado}";

            txtSinopsis.Text = contenidoActual.Sinopsis;

            {
                await CargarImagenesAsync(
                    contenidoActual.UrlPortada,
                    contenidoActual.UrlFondo
                );
            }

            btnFavorito.Image = contenidoActual.EsFavorito
                ? Properties.Resources.corazon_verdadero
                : Properties.Resources.corazon_falso;
        }

        private static readonly string CarpetaCache = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "SeriesPelis",
            "CacheImagenes"
        );

        // Genera un nombre único y seguro a partir de la URL.
        private string ObtenerRutaCache(string url)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(url);
                byte[] hash = sha.ComputeHash(bytes);

                string nombre = BitConverter
                    .ToString(hash)
                    .Replace("-", "");

                return Path.Combine(CarpetaCache, nombre + ".img");
            }
        }

        // Obtiene los bytes desde la caché o los descarga.
        private async Task<byte[]> ObtenerBytesImagenAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return null;

            string ruta = ObtenerRutaCache(url);

            try
            {
                // Si ya existe en caché, no hace falta usar Internet.
                if (File.Exists(ruta))
                    return File.ReadAllBytes(ruta);
            }
            catch (IOException)
            {
                // Si no podemos leerla, intentamos descargarla de nuevo.
            }
            catch (UnauthorizedAccessException)
            {
                // Si no hay permisos, intentamos obtenerla desde la URL.
            }

            byte[] datos = await _http.GetByteArrayAsync(url);

            try
            {
                Directory.CreateDirectory(CarpetaCache);

                // Escribimos primero un archivo temporal.
                string temporal = ruta + "." +
                    Guid.NewGuid().ToString("N") + ".tmp";

                try
                {
                    File.WriteAllBytes(temporal, datos);

                    // El archivo final aparece cuando la escritura terminó.
                    File.Move(temporal, ruta);
                }
                finally
                {
                    if (File.Exists(temporal))
                        File.Delete(temporal);
                }
            }
            catch (IOException)
            {
                // La imagen se puede mostrar aunque no se pueda guardar.
            }
            catch (UnauthorizedAccessException)
            {
                // También funciona sin permisos para escribir en la caché.
            }

            return datos;
        }

        // Reemplaza el método anterior.
        private async Task<Image> DescargarImagenAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return null;

            try
            {
                byte[] datos = await ObtenerBytesImagenAsync(url);

                if (datos == null || datos.Length == 0)
                    return null;

                using (var ms = new MemoryStream(datos))
                using (var temporal = Image.FromStream(ms))
                {
                    // La imagen resultante no depende del stream.
                    return new Bitmap(temporal);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Error al cargar imagen: " + ex.Message);

                return null;
            }
        }


        private async Task CargarImagenesAsync(
            string urlPortada,
            string urlFondo)
        {
            var tareaPortada = DescargarImagenAsync(urlPortada);
            var tareaFondo = DescargarImagenAsync(urlFondo);

            Image portada = null;
            Image fondo = null;

            try
            {
                portada = await tareaPortada;
                fondo = await tareaFondo;

                if (IsDisposed || Disposing)
                    return;

                picPortada.Image = portada;
                portada = null; // picPortada queda a cargo de esta imagen

                P_Portada.Fondo = fondo;
                fondo = null; // P_Portada queda a cargo de esta imagen
            }
            finally
            {
                portada?.Dispose();
                fondo?.Dispose();
            }
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (contenidoActual == null) return;

            // 1. Preguntamos al usuario para confirmar la acción
            DialogResult respuesta = MessageBox.Show(
                $"¿Estás seguro de que querés eliminar \"{contenidoActual.Titulo}\" de tu catálogo?\nEsta acción no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            // 2. Si el usuario presiona "SÍ"
            if (respuesta == DialogResult.Yes)
            {
                // Llamamos a la capa de datos pasando el ID
                bool eliminado = Datos.MetodosCatalogo.Eliminar(contenidoActual.Id);

                if (eliminado)
                {
                    MessageBox.Show("El contenido ha sido eliminado con éxito.", "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 3. Cerramos la ventana de detalle automáticamente ya que el elemento ya no existe
                    Close();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar el contenido de la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnVerTrailer_Click_1(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(contenidoActual.UrlTrailer) &&
                (contenidoActual.UrlTrailer.StartsWith("http://") || contenidoActual.UrlTrailer.StartsWith("https://")))
            {
                Process.Start(new ProcessStartInfo(contenidoActual.UrlTrailer) { UseShellExecute = true });
            }
            else
            {
                MessageBox.Show("Este contenido no tiene un tráiler disponible.", "Sin Tráiler", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void FormDetalle_Load_1(object sender, EventArgs e)
        {

            if (contenidoActual != null)
            {
                CargarDatosEnPantalla();
            }
            // 1. Le quitamos el foco a los botones de abajo enfocando el panel superior
            P_Portada.Focus();

            // 2. Forzamos al scroll a subir (usando la ruta completa de System.Drawing)
            P_Scroll.AutoScrollPosition = new Point(0, 0);
        }

        private void BtnFavorito_Click(object sender, EventArgs e)
        {
            if (contenidoActual != null)
            {
                // 1. Invertimos el estado en memoria (si era true pasa a false, y viceversa)
                contenidoActual.EsFavorito = !contenidoActual.EsFavorito;

                btnFavorito.Image = contenidoActual.EsFavorito
                ? Properties.Resources.corazon_verdadero
                : Properties.Resources.corazon_falso;
                // 2. Cambiamos el texto o ícono visual
                //btnFavorito.Text = contenidoActual.EsFavorito ? "❤️" : "🤍";

                // 3. Ejecutamos un método rápido en la base de datos para guardar el cambio
                // (Ahorita lo creamos si querés, es un UPDATE súper simple en SQLite)
                Datos.MetodosCatalogo.ActualizarFavorito(contenidoActual.Id, contenidoActual.EsFavorito);
            }
        }
        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (contenidoActual == null) return;

            // 1. Preguntamos al usuario para confirmar la acción
            DialogResult respuesta = MessageBox.Show(
                $"¿Estás seguro de que querés editar \"{contenidoActual.Titulo}\" de tu catálogo?\nEsta acción te llevará al inicio.",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information
            );
            if (respuesta == DialogResult.Yes)
            {
                // Buscamos el formulario principal abierto en la app (FormInicio o Form1)
                FormInicio formPrincipal = (FormInicio)Application.OpenForms["FormInicio"];

                if (formPrincipal != null)
                {
                    // 1. Cerramos la ventana flotante de detalle
                    Close();

                    // 2. Le ordenamos al formulario principal que cargue la pantalla de agregar, 
                    // pero usando el Constructor de Edición que acabamos de crear arriba.
                    formPrincipal.CambiarPantalla(new UC_AgregarContenido(contenidoActual));
                }
            }
        }
    }
}