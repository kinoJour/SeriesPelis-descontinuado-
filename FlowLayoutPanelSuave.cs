using System.Windows.Forms;

namespace Diseño
{
    public class FlowLayoutPanelSuave : FlowLayoutPanel
    {

        public FlowLayoutPanelSuave()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED: pinta los hijos en un buffer
                return cp;
            }
        }
    }
}