using System.Drawing;
using System.Windows.Forms;
using FlappyBird.Controls;
using FlappyBird.Core;

namespace FlappyBird.Entities
{
    /// <summary>
    /// Üst ve alt borudan oluşan engel. Kuş aradaki boşluktan geçmelidir.
    /// İki boru da birer kontroldür (PipeControl) ve oyun alanında birlikte hareket eder.
    /// </summary>
    public class PipePair : Obstacle
    {
        private readonly PipeControl top = new PipeControl(capAtBottom: true);
        private readonly PipeControl bottom = new PipeControl(capAtBottom: false);

        public PipePair(Control parent, float x, int gapCenterY, int gapSize)
        {
            parent.Controls.Add(top);
            parent.Controls.Add(bottom);
            Reposition(x, gapCenterY, gapSize);
        }

        public override int Width => GameSettings.PipeWidth;

        /// <summary>Boşluğun ortasının y konumu.</summary>
        public int GapCenterY { get; private set; }

        /// <summary>Boşluğun yüksekliği (zorluk seviyesine göre değişir).</summary>
        public int GapSize { get; private set; }

        private int GapTop => GapCenterY - GapSize / 2;
        private int GapBottom => GapCenterY + GapSize / 2;

        /// <summary>Ekrandan çıkan engeli sağa taşır ve boşluğunu yeniden belirler.</summary>
        public void Reposition(float x, int gapCenterY, int gapSize)
        {
            ResetPosition(x);
            GapCenterY = gapCenterY;
            GapSize = gapSize;

            // Boru yükseklikleri yalnızca yeniden konumlandırmada değişir; her karede sadece X değişir
            top.Size = new Size(Width, GapTop);
            bottom.Size = new Size(Width, GameSettings.PlayAreaBottom - GapBottom);
            UpdateView();
        }

        protected override void UpdateView()
        {
            top.Location = new Point((int)X, 0);
            bottom.Location = new Point((int)X, GapBottom);
        }

        public override bool CollidesWith(Rectangle area)
        {
            return area.IntersectsWith(top.Bounds) || area.IntersectsWith(bottom.Bounds);
        }

        /// <summary>Boruları z sırasında öne alır (bulutların önünde görünsünler).</summary>
        public void BringToFront()
        {
            top.BringToFront();
            bottom.BringToFront();
        }
    }
}
