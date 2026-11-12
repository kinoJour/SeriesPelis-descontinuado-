using System;
using System.Drawing;
using System.Windows.Forms;
using Entidades;

namespace Diseño
{
    public partial class UC_CardContenido : UserControl
    {
        private Contenido contenidoAsociado;

        public UC_CardContenido()
        {
            InitializeComponent();
            
        }
        private int versionCargaPortada = 0;
        public void CargarContenido(Contenido contenido)
        {
            contenidoAsociado = contenido;
            lblTitulo.Text = contenido.Titulo;

            // Evitamos que una carga anterior reemplace
            // la portada del contenido actual.
            int version = ++versionCargaPortada;

            Image anterior = picPortada.Image;
            picPortada.Image = null;
            anterior?.Dispose();

            if (!string.IsNullOrWhiteSpace(contenido.UrlPortada))
            {
                CargarPortadaAsync(contenido.UrlPortada, version);
            }
        }

        private async void CargarPortadaAsync(string url, int version)
        {
            Image imagen = null;

            try
            {
                imagen = await ServicioImagenes.CargarImagenAsync(url);

                // La tarjeta pudo haber cambiado o haberse cerrado
                // mientras se descargaba la imagen.
                if (IsDisposed || Disposing ||
                    version != versionCargaPortada)
                {
                    return;
                }

                Image anterior = picPortada.Image;
                picPortada.Image = imagen;
                imagen = null; // La tarjeta pasa a ser dueña de la imagen.

                anterior?.Dispose();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Error al cargar la portada: " + ex.Message);
            }
            finally
            {
                imagen?.Dispose();
            }
        }


        // Cuando el mouse entra a la tarjeta
        private void Tarjeta_MouseEnter(object sender, EventArgs e)
        {
            bool oscuro = Properties.Settings.Default.ModoOscuro;

            // Si está en modo oscuro usa tu gris; si está en modo claro usa un gris claro suave
            this.BackColor = oscuro ? Color.FromArgb(45, 45, 48) : Color.FromArgb(210, 215, 223);

            // IMPORTANTE: Si tu PictureBox tapa el fondo, pintalo también
            picPortada.BackColor = this.BackColor;

            picPortada.Height = 218;
            lblTitulo.Visible = true;
        }

        // Cuando el mouse sale de la tarjeta
        private void Tarjeta_MouseLeave(object sender, EventArgs e)
        {
            // Al salir vuelve a ser transparente
            this.BackColor = Color.Transparent;
            picPortada.BackColor = Color.Transparent;

            picPortada.Height = 240;
            lblTitulo.Visible = false;
        }

        private void Tarjeta_Click(object sender, EventArgs e)
        {
            if (contenidoAsociado != null)
            {
                // Creamos la instancia de tu Form pasándole el contenido asociado
                FormDetalle ventanaDetalle = new FormDetalle(contenidoAsociado);
                // Te sugiero usar ShowDialog() para que la ventana se abra de forma modal 
                // (el usuario tiene que cerrarla antes de volver a interactuar con el inicio)
                ventanaDetalle.ShowDialog();
                
            }
        }

        private void UC_CardContenido_Load(object sender, EventArgs e)
        {
            AjustarTemaTarjeta();
        }

        // Método interno para que la tarjeta sepa cómo vestirse al aparecer
        public void AjustarTemaTarjeta()
        {
            bool oscuro = Properties.Settings.Default.ModoOscuro;

            // El texto del título debe ser blanco en modo oscuro y negro/gris oscuro en modo claro
            lblTitulo.ForeColor = oscuro ? Color.White : Color.FromArgb(30, 30, 30);

            // Nos aseguramos de que empiece en reposo (transparente)
            this.BackColor = Color.Transparent;
            picPortada.BackColor = Color.Transparent;
        }
    }
}