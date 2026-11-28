using System;
using System.Drawing;
using System.Windows.Forms;
using FlappyBird.Core;
using FlappyBird.Rendering;

namespace FlappyBird.Entities
{
    /// <summary>
    /// Arka plandaki bulut. Engellerden daha yavaş kayar (uzaktaymış gibi görünür);
    /// ekrandan çıkınca sağ tarafa rastgele bir yüksekliğe yeniden konumlandırılır.
    /// </summary>
    public class Cloud : GameObject, IDisposable
    {
        private const float SpeedFactor = 0.3f;
        private readonly Bitmap image;
        private float x;

        public Cloud(PictureBox view, float x, int y, int width) : base(view)
        {
            image = Sprites.CreateCloud(width, width / 2);
            view.Size = image.Size;
            view.BackColor = Color.Transparent;
            view.Image = image;
            this.x = x;
            MoveTo((int)x, y);
        }

        public void MoveLeft(float gameSpeed, Random random)
        {
            x -= gameSpeed * SpeedFactor;
            int y = Y;
            if (x + Width < 0)
            {
                // Yeniden konumlandırma: sağ kenarın biraz dışına, rastgele bir yüksekliğe
                x = GameSettings.AreaWidth + random.Next(0, 120);
                y = random.Next(20, 220);
            }
            MoveTo((int)x, y);
        }

        public void Dispose()
        {
            ((PictureBox)View).Image = null;
            image.Dispose();
        }
    }
}
