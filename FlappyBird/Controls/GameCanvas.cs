using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FlappyBird.Controls
{
    /// <summary>
    /// Oyun alanı. Kuş, engeller ve zemin bu panelin içindeki kontrollerdir; oyun sırasında
    /// konumları (Location) değiştirilerek hareket ettirilir. Panel yalnızca gökyüzünü çizer.
    /// Çift tamponlama, kontroller her karede yer değiştirirken titremeyi azaltır.
    /// </summary>
    public class GameCanvas : Panel
    {
        private static readonly Color SkyTop = Color.FromArgb(78, 192, 232);
        private static readonly Color SkyBottom = Color.FromArgb(200, 238, 250);

        public GameCanvas()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.Selectable, true); // Klavye odağını alabilsin
            TabStop = true;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (var brush = new LinearGradientBrush(ClientRectangle, SkyTop, SkyBottom, LinearGradientMode.Vertical))
                e.Graphics.FillRectangle(brush, ClientRectangle);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            Focus(); // Panele tıklanınca klavye olayları tekrar oyuna gelsin
            base.OnMouseDown(e);
        }
    }
}
