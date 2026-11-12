using System.Windows.Forms;

namespace Diseño
{
    public class PanelSuave : Panel
    {
        private const int WM_VSCROLL = 0x0115;
        private const int WM_MOUSEWHEEL = 0x020A;

        public PanelSuave()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint |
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

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            // Fuerza repintado completo mientras scrolleás (evita restos)
            if (m.Msg == WM_VSCROLL || m.Msg == WM_MOUSEWHEEL)
                Invalidate(true);
        }
    }
}