using System.Drawing;
using System.Windows.Forms;
using System;

namespace Diseño.Servicios
{
    public class GestorEscalado
    {
        public Rectangle ObtenerAreaDisponible(Form formulario)
        {
            Screen pantalla = Screen.FromControl(formulario);

            return pantalla.WorkingArea;
        }

        public float ObtenerDpi(Form formulario)
        {
            return formulario.DeviceDpi;
        }

        public float CalcularEscala(
            Form formulario,
            Size resolucionReferencia)
        {
            Rectangle area = ObtenerAreaDisponible(formulario);

            float escalaX =
                (float)area.Width / resolucionReferencia.Width;

            float escalaY =
                (float)area.Height / resolucionReferencia.Height;

            return Math.Min(escalaX, escalaY);
        }
    }
}