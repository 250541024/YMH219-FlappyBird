using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FlappyBird.Controls
{
    /// <summary>
    /// Tek bir boru (üst veya alt). Engel çifti iki PipeControl'den oluşur.
    /// Borunun ağız kısmı (kapak), boşluğa bakan uçta çizilir.
    /// </summary>
    public class PipeControl : Control
    {
        public const int CapHeight = 26;
        public const int CapOverhang = 4;

        private static readonly Color Light = Color.FromArgb(140, 215, 80);
        private static readonly Color Dark = Color.FromArgb(55, 125, 35);
        private static readonly Color Border = Color.FromArgb(35, 75, 20);

        public PipeControl(bool capAtBottom)
        {
            CapAtBottom = capAtBottom;
            DoubleBuffered = true;
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        /// <summary>true: üst boru (kapak altta). false: alt boru (kapak üstte).</summary>
        public bool CapAtBottom { get; }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width <= 0 || Height <= 0) return;

            var body = new Rectangle(CapOverhang, 0, Width - CapOverhang * 2 - 1, Height - 1);
            var cap = CapAtBottom
                ? new Rectangle(0, Height - CapHeight, Width - 1, CapHeight - 1)
                : new Rectangle(0, 0, Width - 1, CapHeight - 1);

            DrawPart(e.Graphics, body);
            DrawPart(e.Graphics, cap);
        }

        private static void DrawPart(Graphics g, Rectangle r)
        {
            if (r.Width <= 0 || r.Height <= 0) return;
            using (var brush = new LinearGradientBrush(r, Light, Dark, LinearGradientMode.Horizontal))
            using (var pen = new Pen(Border, 2f))
            {
                g.FillRectangle(brush, r);
                g.DrawRectangle(pen, r);
            }
        }
    }
}
