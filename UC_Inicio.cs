using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Entidades;

namespace Diseño
{
    public partial class UC_Inicio : UserControl
    {
        
        // Variables globales dentro de UC_Inicio para recordar los filtros activos
        private string filtroTipoActual = null;       // Puede ser null (Todo), "Película" o "Serie"
        private string textoBusquedaActual = null;    // El texto que escribe el usuario
        private string filtroGeneroActual = null;     // Generos

        public UC_Inicio()
        {
            InitializeComponent();
        }
        
        public void UC_Inicio_Load(object sender, EventArgs e)
        {
            CargarCarruseles();

            // Cada vez que la pantalla se dibuje, le pide al formulario principal que la pinte 
            // según el tema guardado por el usuario
            if (this.ParentForm is FormInicio formPrincipal)
            {
                formPrincipal.ActualizarTemaVisualGlobal();
            }
        }

        // Método público para que el Form1 le mande el género seleccionado
        public void AplicarFiltroGenero(string genero)
        {
            // Si el usuario elige "Todos los géneros", dejamos el filtro en null para la base de datos
            if (genero == "Todos los géneros")
            {
                filtroGeneroActual = null;
            }
            else
            {
                filtroGeneroActual = genero;
            }

            CargarCarruseles(); // Volvemos a renderizar las tarjetas con el nuevo filtro incluido
        }

        public void CargarCarruseles()
        {
            // 1. Limpiamos los paneles por si acaso se recarga la pantalla
            flpAnime.Controls.Clear();
            flpLiveAction.Controls.Clear();
            flpFavoritos.Controls.Clear();

            // Pasamos TODAS las variables al método de datos. 
            // SQLite se encarga de combinarlas sin que nosotros nos volvamos locos.
            List<Contenido> listaAnime = Datos.MetodosCatalogo.ObtenerLista(
                categoriaFiltro: "Anime",
                tipoFiltro: filtroTipoActual,
                textoBusqueda: textoBusquedaActual,
                generoFiltro: filtroGeneroActual
            );

            List<Contenido> listaLiveAction = Datos.MetodosCatalogo.ObtenerLista(
                categoriaFiltro: "Live Action",
                tipoFiltro: filtroTipoActual,
                textoBusqueda: textoBusquedaActual,
                generoFiltro: filtroGeneroActual
            );

            List<Contenido> listaFavoritos = Datos.MetodosCatalogo.ObtenerLista(
                soloFavoritos: true,
                tipoFiltro: filtroTipoActual,
                textoBusqueda: textoBusquedaActual,
                generoFiltro: filtroGeneroActual
            );

            // 3. Dibujamos las tarjetas en sus respectivos paneles
            LlenarPanel(flpAnime, listaAnime);
            LlenarPanel(flpLiveAction, listaLiveAction);
            LlenarPanel(flpFavoritos, listaFavoritos);
        }

        // Método auxiliar para no repetir código al meter tarjetas
        private void LlenarPanel(FlowLayoutPanel panel, List<Contenido> lista)
        {
            foreach (Contenido item in lista)
            {
                // Creamos una nueva instancia de tu tarjeta
                UC_CardContenido tarjeta = new UC_CardContenido();

                // Le pasamos los datos del objeto (aquí se ejecuta tu picPortada.LoadAsync)
                tarjeta.CargarContenido(item);
                // FUERZA A LA TARJETA A ADAPTARSE AL TEMA ACTUAL ANTES DE MOSTRARSE
                tarjeta.AjustarTemaTarjeta();
                // La agregamos al FlowLayoutPanel
                panel.Controls.Add(tarjeta);
            }
        }

        // Método público que los botones del Formulario Principal van a llamar
        public void AplicarFiltroTipo(string tipo)
        {
            // Si pasan "Todo", lo dejamos en null para que no filtre por tipo
            filtroTipoActual = (tipo == "Todo") ? null : tipo;
            CargarCarruseles(); // Recargamos con el nuevo filtro
        }
        // Método público que la barra de búsqueda va a llamar
        public void AplicarBusqueda(string texto)
        {
            // Si el texto es el placeholder "Buscar...", lo ignoramos
            if (string.IsNullOrWhiteSpace(texto) || texto == "Buscar...")
            {
                textoBusquedaActual = null;
            }
            else
            {
                textoBusquedaActual = texto.Trim();
            }
            CargarCarruseles(); // Recargamos con la búsqueda
        }

        private void flpAnime_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}