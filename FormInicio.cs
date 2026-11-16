using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Resources;
using System.Windows.Forms;
using Diseño.Servicios;

namespace Diseño
{
    public partial class FormInicio : Form
    {
        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, [System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.LPWStr)] string lParam);
        // Variable de estado (puede ser string o enum)
        private string filtroActivo = "TODO";   // valores posibles: "PELICULAS", "SERIES", "TODO"

        // Método que actualiza la apariencia de los 3 botones
        private void ActualizarBotonesFiltro()
        {
            // Colores
            Color colorNormal = Color.FromArgb(30, 30, 30);      // fondo oscuro
            Color colorActivo = Color.FromArgb(255, 107, 0);     // naranja
            Color textoNormal = Color.White;
            Color textoActivo = Color.White;

            // Botón PELÍCULAS
            btnPeliculas.BackColor = (filtroActivo == "PELICULAS") ? colorActivo : colorNormal;
            btnPeliculas.ForeColor = textoNormal;

            // Botón SERIES
            btnSeries.BackColor = (filtroActivo == "SERIES") ? colorActivo : colorNormal;
            btnSeries.ForeColor = textoNormal;

            // Botón TODO
            btnTodo.BackColor = (filtroActivo == "TODO") ? colorActivo : colorNormal;
            btnTodo.ForeColor = textoNormal;
        }
        public FormInicio()
        {
            try
            {
                Properties.Settings.Default.Upgrade();
            }
            catch (Exception)
            {
                // Si falla por un cambio de ruta, resetea los valores de fábrica de forma segura
                Properties.Settings.Default.Reset();
            }

            InitializeComponent();

            ProbarDeteccionPantalla();
        }

        private void ProbarDeteccionPantalla()
        {
            GestorEscalado gestor = new GestorEscalado();

            Rectangle area = gestor.ObtenerAreaDisponible(this);

            float dpi = gestor.ObtenerDpi(this);

            float escala = gestor.CalcularEscala(
                this,
                new Size(1924, 1001)
            );

            MessageBox.Show(
                "Área disponible: " + area.Width + " x " + area.Height +
                "\nDPI: " + dpi +
                "\nEscala calculada: " + (escala * 100).ToString("0") + "%",
                "Diagnóstico de pantalla"
            );
        }

        // Método genérico para cambiar el contenido del panel principal
        public void CambiarPantalla(UserControl pantallaNueva)
        {
            // Opcional: Validar si la pantalla que queremos cargar ya está visible 
            // para no recrearla en vano (compara por el tipo de clase)
            if (P_Principal.Controls.Count > 0 &&
                P_Principal.Controls[0].GetType() == pantallaNueva.GetType())
            {
                return; // Ya estamos en esta pantalla, no hacemos nada
            }

            P_Principal.Controls.Clear();     // Limpiamos el contenedor
            pantallaNueva.Dock = DockStyle.Fill;  // Ajustamos al tamaño disponible
            P_Principal.Controls.Add(pantallaNueva); // Agregamos la nueva pantalla
        }
        // Método auxiliar para asegurarnos de obtener la pantalla de inicio activa
        private UC_Inicio ObtenerPantallaInicio()
        {
            // Si la pantalla actual no es Inicio, la cambiamos primero
            if (P_Principal.Controls.Count == 0 || !(P_Principal.Controls[0] is UC_Inicio))
            {
                CambiarPantalla(new UC_Inicio());
            }

            // Retornamos el UC_Inicio que está viviendo adentro del panelContenedor
            return (UC_Inicio)P_Principal.Controls[0];
        }
        private void BtnPeliculas_Click(object sender, EventArgs e)
        {
            filtroActivo = "PELICULAS";
            ActualizarBotonesFiltro();
            ObtenerPantallaInicio().AplicarFiltroTipo("Pelicula");
        }

        private void BtnSeries_Click(object sender, EventArgs e)
        {
            filtroActivo = "SERIES";
            ActualizarBotonesFiltro();

            ObtenerPantallaInicio().AplicarFiltroTipo("Serie");
        }

        private void BtnTodo_Click(object sender, EventArgs e)
        {
            filtroActivo = "TODO";
            ActualizarBotonesFiltro();
            ObtenerPantallaInicio().AplicarFiltroTipo("Todo");;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // 1. Inicializa y crea la base de datos local SQLite si no existe
            Datos.ConexionSQLite.InicializarBaseDatos();

            // 0x1501 es el mensaje interno de Windows para el "Cue Banner" (Placeholder)
            SendMessage(txtBuscar.Handle, 0x1501, 0, "Buscar...");
            CambiarPantalla(new UC_Inicio());

            ActualizarBotonesFiltro();
        }
        private void BtnConfiguracion_Click(object sender, EventArgs e)
        {
            CambiarPantalla(new UC_Configuracion());
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            CambiarPantalla(new UC_AgregarContenido());
        }
        // Para conectar tu Buscador (TextBox) en el Form1:
        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            ObtenerPantallaInicio().AplicarBusqueda(txtBuscar.Text);
        }

        private void FormInicio_Activated(object sender, EventArgs e)
        {
            // Solo si el panel principal tiene cargada la pantalla de Inicio, la obligamos a refrescarse
            if (P_Principal.Controls.Count > 0 && P_Principal.Controls[0] is UC_Inicio pantallaInicio)
            {
                // Llamamos a un método público para que vuelva a leer de SQLite en vivo
                pantallaInicio.CargarCarruseles();
            }
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            string resultadoGenero = null; // Por defecto asumimos que no hay filtros de género (trae todo)

            // Si el usuario SÍ tiene elementos marcados, armamos la cadena
            if (checkedListBoxFiltros.CheckedItems.Count > 0)
            {
                List<string> generosSeleccionados = new List<string>();

                foreach (var item in checkedListBoxFiltros.CheckedItems)
                {
                    generosSeleccionados.Add(item.ToString());
                }

                // Ejemplo: "Drama, Animación"
                resultadoGenero = string.Join(", ", generosSeleccionados);
            }

            // ¡ESTA LÍNEA AHORA QUEDA AFUERA DEL IF! 
            // Si resultadoGenero es una lista, filtra por ella. Si es null, limpia el filtro por completo.
            ObtenerPantallaInicio().AplicarFiltroGenero(resultadoGenero);
        }
        public void AplicarTemaRecurse(Control controlRaiz, bool oscuro)
        {
            // 🎨 PALETA INTEGRADA: Gris hueso suave para el centro, menú oscuro e intacto
            Color colorFondoVentana = oscuro ? Color.FromArgb(20, 20, 20) : Color.FromArgb(235, 238, 242);
            Color colorFondoPaneles = oscuro ? Color.FromArgb(28, 28, 28) : Color.White;

            // Dejamos tu menú lateral (groupBox2) fijo en el color oscuro original que te guste
            Color colorMenuLateral = oscuro ? Color.FromArgb(24, 24, 24) : Color.FromArgb(34, 38, 46);

            Color colorTextoPrincipal = oscuro ? Color.White : Color.FromArgb(25, 25, 25);
            Color colorTextoSecundario = oscuro ? Color.FromArgb(180, 180, 180) : Color.FromArgb(100, 110, 120);

            // 1. CONDICIONALES FILTRADOS POR TU ESQUEMA REAL
            if (controlRaiz is Form || controlRaiz is UserControl)
            {
                controlRaiz.BackColor = colorFondoVentana;
            }
            // Tu menú lateral entero se queda en una paleta oscura y elegante permanente
            else if (controlRaiz is GroupBox && controlRaiz.Name == "groupMenu")
            {
                controlRaiz.BackColor = colorMenuLateral;
                controlRaiz.ForeColor = Color.White; // Líneas y título del GroupBox en blanco
            }
            else if (controlRaiz is Panel && controlRaiz.Name != "PanelFondo")
            {
                controlRaiz.BackColor = colorFondoPaneles;
            }
            else if (controlRaiz is Label)
            {
                // Si el Label vive adentro del menú lateral oscuro, el texto se queda blanco fijos
                if (controlRaiz.Parent != null && controlRaiz.Parent.Name == "groupMenu")
                {
                    controlRaiz.ForeColor = Color.White;
                }
                else
                {
                    controlRaiz.ForeColor = controlRaiz.Name.StartsWith("lblSub") ? colorTextoSecundario : colorTextoPrincipal;
                }
            }
            else if (controlRaiz is TextBox || controlRaiz is CheckedListBox || controlRaiz is ComboBox)
            {
                // Tu CheckedListBox de filtros mantiene su estética oscura integrada al menú
                if (controlRaiz.Name == "checkedListBoxFiltros")
                {
                    controlRaiz.BackColor = oscuro ? Color.FromArgb(35, 35, 35) : Color.FromArgb(44, 49, 58);
                    controlRaiz.ForeColor = Color.White;
                }
                else
                {
                    controlRaiz.BackColor = oscuro ? Color.FromArgb(40, 40, 40) : Color.White;
                    controlRaiz.ForeColor = colorTextoPrincipal;
                }
            }
            else if (controlRaiz is Button btn)
            {
                // Botones del menú lateral vs botones del contenido central
                if (btn.Parent != null && btn.Parent.Name == "groupMenu")
                {
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 65, 75);
                }
                else
                {
                    btn.ForeColor = oscuro ? Color.OrangeRed : Color.FromArgb(210, 70, 30);
                    btn.FlatAppearance.MouseOverBackColor = oscuro ? Color.FromArgb(50, 50, 50) : Color.FromArgb(225, 225, 225);
                }
            }

            // 2. RECURSIVIDAD COMPLETA
            foreach (Control subControl in controlRaiz.Controls)
            {
                AplicarTemaRecurse(subControl, oscuro);
            }
        }

        // NUEVA LÓGICA CORREGIDA PARA REFRESCAR TODO EL LIENZO
        public void ActualizarTemaVisualGlobal()
        {
            bool oscuro = Properties.Settings.Default.ModoOscuro;

            // A) Pintamos el formulario base (FormInicio), su buscador, botones y el groupBox2
            AplicarTemaRecurse(this, oscuro);

            // B) CORRECCIÓN CLAVE: Buscamos si hay un UserControl real activo dentro de P_Principal
            // (Asegurate de que tu panel se llame 'P_Principal' tal cual muestra tu captura)
            if (P_Principal.Controls.Count > 0)
            {
                // Tomamos el primer control de la lista (que es tu pantalla activa) y lo pintamos
                Control pantallaActiva = P_Principal.Controls[0];
                AplicarTemaRecurse(pantallaActiva, oscuro);

                // ⚡ NUEVO: Si la pantalla activa tiene un método para actualizar íconos, lo ejecutamos
                // Para esto, evaluamos de qué pantalla se trata
                if (pantallaActiva is UC_Configuracion config)
                {
                    config.ActualizarIconosConfiguracion();
                }
            }

            // 2. ⚡ ACTUALIZACIÓN DE ÍCONOS EN TIEMPO REAL:
            // Le pasamos el botón físico y el nombre base que pusiste en tus Resources (sin el _blanco o _negro)
            AsignarIconoDinamico(btnFiltro, "ico_aplicar");
            AsignarIconoDinamico(btnAgregar, "ico_agregar");
            AsignarIconoDinamico(btnConfiguracion, "ico_configuracion");

            // Si tenés botones en la pantalla de configuración (ej: limpiar caché, exportar) también podés pasarlos:
            // AsignarIconoDinamico(btnLimpiarCache, "ico_escoba");
        }

        public void AsignarIconoDinamico(Button boton, string nombreIconoBase)
        {
            bool oscuro = Properties.Settings.Default.ModoOscuro;

            // Determinamos el sufijo según el tema actual
            // Si el botón vive en el menú lateral izquierdo (que se queda oscuro permanente), SIEMPRE usa el blanco
            if (boton.Parent != null && boton.Parent.Name == "groupMenu")
            {
                oscuro = true;
            }

            string sufijo = oscuro ? "_blanco" : "_negro";
            string nombreRecursoCompleto = nombreIconoBase + sufijo;

            try
            {
                // Buscamos la imagen de forma dinámica dentro de los Resources de tu proyecto
                ResourceManager rm = new ResourceManager(this.GetType().Namespace + ".Properties.Resources", Assembly.GetExecutingAssembly());
                Image imagen = (Image)rm.GetObject(nombreRecursoCompleto);

                if (imagen != null)
                {
                    boton.Image = imagen;
                    boton.ImageAlign = ContentAlignment.MiddleLeft; // Alínea el ícono a la izquierda
                    boton.TextImageRelation = TextImageRelation.ImageBeforeText; // Pone el texto al lado del ícono
                }
            }
            catch (Exception)
            {
                // Si el ícono no existe o está mal tipeado, no rompe la app, simplemente lo ignora
                boton.Image = null;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void tlpPrincipal_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}