using System.Drawing;

namespace FlappyBird.Entities
{
    /// <summary>
    /// Sağdan sola hareket eden engellerin SOYUT temel sınıfı. Ekrandan çıkan engel
    /// silinmez, Reposition ile sağ tarafa yeniden konumlandırılır.
    /// </summary>
    public abstract class Obstacle : ICollidable
    {
        /// <summary>Engelin sol kenarı. float: küçük hızlarda hareket kaybolmasın.</summary>
        public float X { get; protected set; }

        public abstract int Width { get; }

        /// <summary>Kuş bu engeli geçti mi? (puan bir kez verilsin diye)</summary>
        public bool IsPassed { get; private set; }

        /// <summary>Engel ekranın solundan tamamen çıktı mı?</summary>
        public bool IsOffScreen => X + Width < 0;

        /// <summary>Engeli sola kaydırır.</summary>
        public void MoveLeft(float speed)
        {
            X -= speed;
            UpdateView();
        }

        /// <summary>Kuş engelin sağ kenarını geçtiyse true döner (yalnızca ilk seferde).</summary>
        public bool TryPass(int birdX)
        {
            if (!IsPassed && X + Width < birdX)
            {
                IsPassed = true;
                return true;
            }
            return false;
        }

        /// <summary>Engeli yeni bir x konumuna taşır; "geçildi" bilgisi sıfırlanır.</summary>
        protected void ResetPosition(float x)
        {
            X = x;
            IsPassed = false;
        }

        /// <summary>Engelin kontrollerini X değerine göre yerleştirir.</summary>
        protected abstract void UpdateView();

        public abstract bool CollidesWith(Rectangle area);
    }
}
