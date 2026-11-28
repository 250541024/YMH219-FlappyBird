using System;
using System.Drawing;
using System.Windows.Forms;
using FlappyBird.Core;
using FlappyBird.Rendering;

namespace FlappyBird.Entities
{
    /// <summary>
    /// Oyuncunun kontrol ettiği kuş. Her karede yer çekimi düşüş hızını artırır;
    /// Flap() çağrılınca kuşa yukarı doğru hız verilir.
    /// </summary>
    public class Bird : GameObject, IDisposable
    {
        private readonly Bitmap imageRising;
        private readonly Bitmap imageLevel;
        private readonly Bitmap imageFalling;

        // Konum float tutulur; kontrolün Top değeri tamsayı olduğu için küçük hızlar kaybolmasın
        private float y;

        public Bird(PictureBox view) : base(view)
        {
            imageRising = Sprites.CreateBird(GameSettings.BirdWidth, GameSettings.BirdHeight, -20f, wingUp: true);
            imageLevel = Sprites.CreateBird(GameSettings.BirdWidth, GameSettings.BirdHeight, 0f, wingUp: false);
            imageFalling = Sprites.CreateBird(GameSettings.BirdWidth, GameSettings.BirdHeight, 35f, wingUp: false);

            view.Size = new Size(GameSettings.BirdWidth, GameSettings.BirdHeight);
            view.BackColor = Color.Transparent;
            view.Image = imageLevel;
            Reset();
        }

        /// <summary>Dikey hız (piksel/kare). Negatif = yukarı, pozitif = aşağı.</summary>
        public float VelocityY { get; private set; }

        /// <summary>Resmin kenarlarındaki boşluk çarpışmaya sayılmaz (daha adil oyun).</summary>
        public override Rectangle HitBox
        {
            get
            {
                Rectangle r = View.Bounds;
                r.Inflate(-5, -4);
                return r;
            }
        }

        /// <summary>Kuşu başlangıç konumuna alır ve hızını sıfırlar.</summary>
        public void Reset()
        {
            VelocityY = 0;
            y = (GameSettings.PlayAreaBottom - GameSettings.BirdHeight) / 2f;
            MoveTo(GameSettings.BirdX, (int)y);
            ((PictureBox)View).Image = imageLevel;
        }

        /// <summary>Kanat çırpma: kuşa yukarı doğru sabit bir hız verir.</summary>
        public void Flap()
        {
            VelocityY = GameSettings.FlapVelocity;
        }

        /// <summary>Bir karelik hareket: yer çekimi uygulanır ve kuş yeni konumuna taşınır.</summary>
        public void Update()
        {
            VelocityY = Math.Min(VelocityY + GameSettings.Gravity, GameSettings.MaxFallSpeed);
            y += VelocityY;

            // Tavanın üstüne çıkamaz
            if (y < 0)
            {
                y = 0;
                VelocityY = 0;
            }

            MoveTo(GameSettings.BirdX, (int)y);
            UpdateImage();
        }

        /// <summary>Hazır ekranında kuş yerinde hafifçe süzülür.</summary>
        public void Hover(int frame)
        {
            float baseY = (GameSettings.PlayAreaBottom - GameSettings.BirdHeight) / 2f;
            y = baseY + (float)Math.Sin(frame * 0.12) * 6f;
            MoveTo(GameSettings.BirdX, (int)y);
        }

        /// <summary>Zemine çarpan kuşu zeminin hemen üstüne yerleştirir (zeminin içine girmiş görünmesin).</summary>
        public void LandOnGround()
        {
            VelocityY = 0;
            y = GameSettings.PlayAreaBottom - Height;
            MoveTo(GameSettings.BirdX, (int)y);
            ((PictureBox)View).Image = imageFalling;
        }

        /// <summary>Kuş zemine değdi mi?</summary>
        public bool IsOnGround => HitBox.Bottom >= GameSettings.PlayAreaBottom;

        private void UpdateImage()
        {
            Bitmap wanted = VelocityY < -1f ? imageRising
                          : VelocityY > 4f ? imageFalling
                          : imageLevel;
            var box = (PictureBox)View;
            if (box.Image != wanted) box.Image = wanted;
        }

        public void Dispose()
        {
            ((PictureBox)View).Image = null;
            imageRising.Dispose();
            imageLevel.Dispose();
            imageFalling.Dispose();
        }
    }
}
