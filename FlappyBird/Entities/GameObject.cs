using System.Drawing;
using System.Windows.Forms;

namespace FlappyBird.Entities
{
    /// <summary>
    /// Ekranda bir kontrol ile gösterilen oyun nesnelerinin SOYUT temel sınıfı.
    /// Nesnenin konumu, kontrolün konumudur: nesne hareket edince kontrol de
    /// oyun alanında yer değiştirir (görsel bileşenin çalışma zamanında hareketi).
    /// </summary>
    public abstract class GameObject
    {
        protected GameObject(Control view)
        {
            View = view;
        }

        /// <summary>Nesneyi ekranda gösteren kontrol (PictureBox, Panel vb.).</summary>
        public Control View { get; }

        public int X => View.Left;
        public int Y => View.Top;
        public int Width => View.Width;
        public int Height => View.Height;

        /// <summary>
        /// Çarpışma kontrolünde kullanılan alan. virtual: alt sınıflar (ör. Bird)
        /// resmin boş köşelerini saymamak için daha küçük bir alan verebilir.
        /// </summary>
        public virtual Rectangle HitBox => View.Bounds;

        protected void MoveTo(int x, int y)
        {
            View.Location = new Point(x, y);
        }
    }
}
