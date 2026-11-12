using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Diseño
{
    public class PanelFondo : Panel
    {
        private Image _fondo;

        public Image Fondo
        {
            get { return _fondo; }
            set
            {
                if (ReferenceEquals(_fondo, value))
                    return;

                if (_fondo != null)
                    _fondo.Dispose();

                _fondo = value;
                Invalidate();
            }
        }

        public PanelFondo()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaintBackground(
            PaintEventArgs e)
        {
            e.Graphics.Clear(Color.Black);

            if (_fondo == null)
                return;

            float escala = Math.Max(
                (float)Width / _fondo.Width,
                (float)Height / _fondo.Height
            );

            float w = _fondo.Width * escala;
            float h = _fondo.Height * escala;

            float x = (Width - w) / 2f;
            float y = (Height - h) / 2f;

            e.Graphics.InterpolationMode =
                InterpolationMode.HighQualityBicubic;

            e.Graphics.DrawImage(_fondo, x, y, w, h);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _fondo != null)
            {
                _fondo.Dispose();
                _fondo = null;
            }

            base.Dispose(disposing);
        }
    }
}