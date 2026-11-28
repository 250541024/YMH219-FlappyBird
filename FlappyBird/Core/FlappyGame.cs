using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using FlappyBird.Controls;
using FlappyBird.Entities;

namespace FlappyBird.Core
{
    /// <summary>
    /// Oyun dünyası: kuş, engeller, zemin ve bulutlar burada tutulur ve her karede güncellenir.
    /// Form yalnızca Timer'ı çalıştırır ve klavye girişini bu sınıfa iletir.
    /// </summary>
    public class FlappyGame : IDisposable
    {
        private readonly Random random = new Random();
        private readonly List<PipePair> pipes = new List<PipePair>();
        private readonly List<Cloud> clouds = new List<Cloud>();
        private readonly Control canvas;

        public FlappyGame(Control canvas)
        {
            this.canvas = canvas;

            // Z sırası: bulutlar en arkada, sonra borular, zemin ve en önde kuş
            clouds.Add(AddCloud(60, 70, 110));
            clouds.Add(AddCloud(300, 150, 90));
            clouds.Add(AddCloud(520, 40, 130));

            for (int i = 0; i < GameSettings.PipeCount; i++)
                pipes.Add(new PipePair(canvas, StartX(i), RandomGapCenter(null), GapSize));

            Ground = new Ground(new GroundControl());
            canvas.Controls.Add(Ground.View);

            Bird = new Bird(new PictureBox());
            canvas.Controls.Add(Bird.View);

            ArrangeZOrder();
        }

        public Bird Bird { get; }
        public Ground Ground { get; }
        public IReadOnlyList<PipePair> Pipes => pipes;

        /// <summary>Engellerin kaç piksel/kare hızla kaydığı.</summary>
        public float Speed { get; set; } = 4f;

        /// <summary>Boruların arasındaki boşluğun yüksekliği.</summary>
        public int GapSize { get; set; } = 160;

        /// <summary>Art arda gelen iki engel arasındaki yatay mesafe.</summary>
        public int PipeSpacing { get; set; } = 220;

        /// <summary>Zorluk seviyesinin boşluk, mesafe ve başlangıç hızı değerlerini uygular.</summary>
        public void ApplyDifficulty(Difficulty difficulty)
        {
            GapSize = difficulty.GapSize;
            PipeSpacing = difficulty.PipeSpacing;
            Speed = difficulty.StartSpeed;
        }

        /// <summary>Kuş, engeller ve zemin başlangıç durumuna döner.</summary>
        public void ResetWorld()
        {
            Bird.Reset();
            PipePair previous = null;
            for (int i = 0; i < pipes.Count; i++)
            {
                pipes[i].Reposition(StartX(i), RandomGapCenter(previous), GapSize);
                previous = pipes[i];
            }
        }

        /// <summary>Arka plan (bulutlar ve zemin). Oyun başlamadan önce de çalışır.</summary>
        public void UpdateScenery()
        {
            foreach (Cloud cloud in clouds)
                cloud.MoveLeft(Speed, random);
            Ground.Scroll(Speed);
        }

        /// <summary>
        /// Engelleri sola kaydırır. Ekrandan çıkan engel silinmez; en sağdaki engelin
        /// PipeSpacing kadar arkasına yeniden konumlandırılır ve boşluğu yeniden seçilir.
        /// </summary>
        public void UpdateObstacles()
        {
            foreach (PipePair pipe in pipes)
                pipe.MoveLeft(Speed);

            foreach (PipePair pipe in pipes)
            {
                if (!pipe.IsOffScreen) continue;
                PipePair last = pipes.OrderByDescending(p => p.X).First();
                pipe.Reposition(last.X + PipeSpacing, RandomGapCenter(last), GapSize);
            }
        }

        /// <summary>Kuş bir engele veya zemine çarptı mı?</summary>
        public bool CheckCollision()
        {
            var bounds = Bird.HitBox;
            if (Ground.CollidesWith(bounds))
                return true;

            // POLİMORFİZM: engeller ve zemin ICollidable üzerinden aynı şekilde sorgulanır
            foreach (ICollidable obstacle in pipes)
            {
                if (obstacle.CollidesWith(bounds))
                    return true;
            }
            return false;
        }

        /// <summary>Bu karede kuşun geçtiği engel sayısı (her engel yalnızca bir kez sayılır).</summary>
        public int CountPassedObstacles()
        {
            int passed = 0;
            foreach (PipePair pipe in pipes)
            {
                if (pipe.TryPass(Bird.HitBox.Left))
                    passed++;
            }
            return passed;
        }

        private float StartX(int index) => GameSettings.AreaWidth + 80 + index * PipeSpacing;

        /// <summary>
        /// Rastgele bir boşluk merkezi seçer. Önceki engelin boşluğundan çok uzak olmaz;
        /// böylece kuşun yetişemeyeceği kadar ani bir yükseklik farkı oluşmaz.
        /// </summary>
        private int RandomGapCenter(PipePair previous)
        {
            int min = GameSettings.PipeMargin + GapSize / 2;
            int max = GameSettings.PlayAreaBottom - GameSettings.PipeMargin - GapSize / 2;
            if (previous != null)
            {
                min = Math.Max(min, previous.GapCenterY - 120);
                max = Math.Min(max, previous.GapCenterY + 120);
            }
            return random.Next(min, max + 1);
        }

        private Cloud AddCloud(int x, int y, int width)
        {
            var cloud = new Cloud(new PictureBox(), x, y, width);
            canvas.Controls.Add(cloud.View);
            return cloud;
        }

        private void ArrangeZOrder()
        {
            foreach (Cloud cloud in clouds) cloud.View.BringToFront();
            foreach (PipePair pipe in pipes) pipe.BringToFront();
            Ground.View.BringToFront();
            Bird.View.BringToFront();
        }

        public void Dispose()
        {
            Bird.Dispose();
            foreach (Cloud cloud in clouds) cloud.Dispose();
        }
    }
}
