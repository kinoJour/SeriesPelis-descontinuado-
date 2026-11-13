using System;
using System.Windows.Forms;
using Entidades;
using Datos;
using System.Diagnostics;
using API;
using System.Collections.Generic;
using System.Linq;

namespace Diseño
{
    public partial class UC_AgregarContenido : UserControl
    {
        // Variable global interna para saber si estamos editando
        private Contenido contenidoAEditar = null;

        public UC_AgregarContenido()
        {
            InitializeComponent();
        }
        // Constructor 2: El NUEVO constructor para cuando queremos EDITAR
        public UC_AgregarContenido(Contenido contenido)
        {
            InitializeComponent();
            contenidoAEditar = contenido; // Guardamos el elemento que viene del detalle
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            string url = txtPortada.Text.Trim();

            // Verificamos de forma simple si parece un link válido para no romper la app
            if (!string.IsNullOrEmpty(url) && (url.StartsWith("http://") || url.StartsWith("https://")))
            {
                try
                {
                    // WinForms descarga y dibuja la imagen de internet automáticamente
                    picVistaPrevia.ImageLocation = url;
                }
                catch (Exception)
                {
                    // Si el link está roto o no es una imagen válida, podemos limpiar el PictureBox
                    picVistaPrevia.Image = null;
                }
            }
            else
            {
                picVistaPrevia.Image = null; // Si borran el texto, se limpia la vista previa
            }
        }
        public void ActualizarIconosConfiguracion()
        {
            // Buscamos el formulario principal y le pedimos que le ponga los íconos a nuestros botones locales
            if (this.ParentForm is FormInicio formPrincipal)
            {
                // Al estar ACÁ ADENTRO, btnLimpiarCache es perfectamente accesible
                formPrincipal.AsignarIconoDinamico(btnAutoCompletar, "ico_buscar");
                formPrincipal.AsignarIconoDinamico(btnGuardar, "ico_guardar");
                formPrincipal.AsignarIconoDinamico(btnCancelar, "ico_cancelar");
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (contenidoAEditar != null)
            {
                
                FormDetalle ventanaDetalle = new FormDetalle(contenidoAEditar);
                // Te sugiero usar ShowDialog() para que la ventana se abra de forma modal 
                // (el usuario tiene que cerrarla antes de volver a interactuar con el inicio)
                ventanaDetalle.ShowDialog();

                if (this.ParentForm is FormInicio formPrincipal)
                {
                    formPrincipal.CambiarPantalla(new UC_Inicio());
                }
            }
            else
            {
                if (this.ParentForm is FormInicio formPrincipal)
                {
                    formPrincipal.CambiarPantalla(new UC_Inicio());
                }
            }
            
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // 1. Validaciones básicas antes de tocar la base de datos
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show("Por favor, ingresá un título.", "Campo obligatorio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (boxTipo.SelectedIndex == -1 || checkedListBoxGeneros.CheckedItems.Count == 0 || boxEstado.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, seleccioná el Tipo, al menos un Género y el Estado.", "Campos obligatorios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
               
                // 2. Mapeamos los datos de los controles a nuestra Entidad
                Contenido nuevo = new Contenido();
                nuevo.Titulo = txtTitulo.Text.Trim();
                nuevo.Tipo = boxTipo.SelectedItem.ToString();

                // Juntamos todos los géneros seleccionados separados por coma
                List<string> generosSeleccionados = new List<string>();
                foreach (var item in checkedListBoxGeneros.CheckedItems)
                {
                    generosSeleccionados.Add(item.ToString());
                }
                // Si no seleccionó ninguno, le ponemos "General" o avisamos al usuario
                if (generosSeleccionados.Count == 0)
                {
                    MessageBox.Show("Por favor, selecciona al menos un género.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // Quedará guardado en tu objeto como: "Drama, Animación"
                nuevo.Genero = string.Join(", ", generosSeleccionados);

                nuevo.Categoria = boxCategoria.SelectedItem.ToString();
                nuevo.Estado = boxEstado.SelectedItem.ToString();
                nuevo.Sinopsis = txtSinopsis.Text.Trim();

                // Convertimos los valores numéricos
                nuevo.Anio = Convert.ToInt32(numAnio.Value); // O txtAnio.Text si usaste TextBox
                nuevo.Puntaje = Convert.ToDouble(numPuntaje.Value);

                // Guardamos las URLs de imágenes y trailer
                nuevo.UrlPortada = txtPortada.Text.Trim();
                nuevo.UrlFondo = txtFondo.Text.Trim();
                nuevo.UrlTrailer = txtTrailer.Text.Trim();

                // Al crearse, por defecto no es favorito (luego se puede marcar con el corazoncito)
                nuevo.EsFavorito = false;

                // 3. Enviamos a la capa de Datos
                bool resultado;

                if (contenidoAEditar != null)
                {
                    // Si estamos editando, le volvemos a pasar el Id original para que no lo pierda
                    nuevo.Id = contenidoAEditar.Id;
                    nuevo.EsFavorito = contenidoAEditar.EsFavorito; // Mantenemos si era favorito o no

                    resultado = MetodosCatalogo.Modificar(nuevo); // Llamamos al UPDATE

                    MessageBox.Show("¡Cambios guardados con éxito!", "Excelente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Volvemos al inicio...
                    if (ParentForm is FormInicio formPrincipal)
                    {
                        formPrincipal.CambiarPantalla(new UC_Inicio());
                    }
                }
                else
                {
                    nuevo.EsFavorito = false;
                    resultado = MetodosCatalogo.Insertar(nuevo); // Llamamos al INSERT clásico

                    MessageBox.Show("¡Contenido guardado con éxito!", "Excelente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // 4. Volvemos automáticamente a la pantalla de Inicio
                    if (ParentForm is FormInicio formPrincipal)
                    {
                        formPrincipal.CambiarPantalla(new UC_Inicio());
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error inesperado: {ex.Message}", "Error Fatal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UC_AgregarContenido_Load(object sender, EventArgs e)
        {
            if (contenidoAEditar != null)
            {
                // Cambiamos los textos para que el usuario sepa que está editando
                // Supongamos que tenías un Label de título principal arriba
                lblTituloPantalla.Text = "EDITAR CONTENIDO";

                // Rellenamos todos tus TextBox y ComboBox con los datos actuales
                txtTitulo.Text = contenidoAEditar.Titulo;
                boxTipo.SelectedItem = contenidoAEditar.Tipo;
                boxCategoria.SelectedItem = contenidoAEditar.Categoria;

                if (!string.IsNullOrEmpty(contenidoAEditar.Genero))
                {
                    // Desarmamos el string separado por comas en una lista limpia
                    string[] generosGuardados = contenidoAEditar.Genero.Split(new string[] { ", " }, StringSplitOptions.None);

                    // Recorremos todos los items del CheckedListBox
                    for (int i = 0; i < checkedListBoxGeneros.Items.Count; i++)
                    {
                        string generoItem = checkedListBoxGeneros.Items[i].ToString();

                        // Si el género de la lista coincide con alguno de los guardados, lo tildamos
                        if (generosGuardados.Contains(generoItem))
                        {
                            checkedListBoxGeneros.SetItemChecked(i, true);
                        }
                    }
                }


                boxEstado.SelectedItem = contenidoAEditar.Estado;
                numAnio.Value = contenidoAEditar.Anio;
                numPuntaje.Value = (decimal)contenidoAEditar.Puntaje;
                txtPortada.Text = contenidoAEditar.UrlPortada;
                txtFondo.Text = contenidoAEditar.UrlFondo;
                txtTrailer.Text = contenidoAEditar.UrlTrailer;
                txtSinopsis.Text = contenidoAEditar.Sinopsis;
            }
            else
            {
                lblTituloPantalla.Text = "AGREGAR CONTENIDO";
            }

            // Cada vez que la pantalla se dibuje, le pide al formulario principal que la pinte 
            // según el tema guardado por el usuario
            if (this.ParentForm is FormInicio formPrincipal)
            {
                formPrincipal.ActualizarTemaVisualGlobal();
            }
            // Forzamos la carga de íconos locales al abrir
            ActualizarIconosConfiguracion();
        }
        private void lblLinkIMDB_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://www.themoviedb.org/") { UseShellExecute = true });
        }
        
        private async void btnAutoCompletar_Click(object sender, EventArgs e)
        {
            string url = txtUrl.Text.Trim();

            if (string.IsNullOrWhiteSpace(url))
            {
                MessageBox.Show("Pegue una URL de TMDB primero.","Aviso",
                    MessageBoxButtons.OK,MessageBoxIcon.Information);
                return;
            }
            try
            {
                //Deshabilitamos el boton para evitar clics multiples
                btnAutoCompletar.Enabled = false;
                Cursor = Cursors.WaitCursor;

                //Llamamos al metodo que está en el proyecto API

                Objetos.TmdbResultado resultado = await Metodos.ObtenerDesdeUrlAsync(url);

                if (resultado == null)
                {
                    MessageBox.Show("No se pudo obtener información.\nVerifique que la URL sea de TMDB (Pelicula o serie).",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Rellenamos los campos del formulario 
                boxTipo.Text = resultado.Tipo;
                txtTitulo.Text = resultado.Titulo;
                numAnio.Text = resultado.Año?.ToString() ?? "";

                // 1. Primero desmarcamos todos los que estén tildados por si acaso el usuario buscó otra peli antes
                for (int i = 0; i < checkedListBoxGeneros.Items.Count; i++)
                {
                    checkedListBoxGeneros.SetItemChecked(i, false);
                }

                // 2. Supongamos que tu código de la API te devuelve una lista de strings con los géneros:
                string generosDesdeApi = resultado.Genero; // Ej: ["Drama", "Animación"]

                // 3. Los buscamos y tildamos automáticamente en la interfaz
                for (int i = 0; i < checkedListBoxGeneros.Items.Count; i++)
                {
                    string generoItem = checkedListBoxGeneros.Items[i].ToString();

                    if (generosDesdeApi.Contains(generoItem))
                    {
                        checkedListBoxGeneros.SetItemChecked(i, true);
                    }
                }

                boxCategoria.Text = resultado.Categoria;
                txtSinopsis.Text = resultado.Sinopsis;

                txtPortada.Text = resultado.UrlPortada;
                txtFondo.Text = resultado.UrlFondo;
                txtTrailer.Text = resultado.UrlTrailer;

                // Limpiamos las selecciones anteriores
                for (int i = 0; i < checkedListBoxGeneros.Items.Count; i++)
                {
                    checkedListBoxGeneros.SetItemChecked(i, false);
                }

                if (!string.IsNullOrEmpty(resultado.Genero))
                {
                    string[] generos = resultado.Genero.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (string genero in generos)
                    {
                        string g = genero.Trim();
                        int index = checkedListBoxGeneros.Items.IndexOf(g);
                        if (index >= 0)
                        {
                            checkedListBoxGeneros.SetItemChecked(index, true);
                        }
                    }
                }

                if (!string.IsNullOrEmpty(resultado.UrlPortada))
                {
                    picVistaPrevia.Load(resultado.UrlPortada);
                }
                MessageBox.Show("Datos cargados correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al consultar la API:\n" + ex.Message,
                    "Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                btnAutoCompletar.Enabled = true;
                Cursor = Cursors.Default;
            }
        }
    }
}