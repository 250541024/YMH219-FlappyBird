using System.Drawing;
using System.Windows.Forms;

namespace FlappyBird.Controls
{
    /// <summary>
    /// Zemin. Üstündeki çimen şeridi, Offset değeri değiştikçe sola kayıyormuş gibi çizilir.
    /// </summary>
    public class GroundControl : Control
    {
        private const int StripeWidth = 24;

        private static readonly Color Grass = Color.FromArgb(120, 200, 70);
        private static readonly Color GrassDark = Color.FromArgb(90, 170, 50);
        private static readonly Color Dirt = Color.FromArgb(222, 205, 140);
        private static readonly Color Line = Color.FromArgb(90, 120, 40);

        private int offset;

        public GroundControl()
        {
            DoubleBuffered = true;
        }

        /// <summary>Çimen şeridini kaydırır (piksel). Zemin oyun hızıyla aynı hızda kayar.</summary>
        public void Scroll(float pixels)
        {
            offset = (int)((offset + pixels) % (StripeWidth * 2));
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (var dirt = new SolidBrush(Dirt))
                g.FillRectangle(dirt, 0, 0, Width, Height);

            using (var grass = new SolidBrush(Grass))
            using (var grassDark = new SolidBrush(GrassDark))
            {
                g.FillRectangle(grass, 0, 0, Width, 16);
                for (int x = -offset; x < Width; x += StripeWidth * 2)
                    g.FillPolygon(grassDark, new[]
                    {
                        new Point(x, 16), new Point(x + StripeWidth, 16),
                        new Point(x + StripeWidth * 2, 0), new Point(x + StripeWidth, 0)
                    });
            }

            using (var pen = new Pen(Line, 2f))
            {
                g.DrawLine(pen, 0, 1, Width, 1);
                g.DrawLine(pen, 0, 17, Width, 17);
            }
        }
    }
}
