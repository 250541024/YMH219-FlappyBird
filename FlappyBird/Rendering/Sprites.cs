using System.Drawing;
using System.Drawing.Drawing2D;

namespace FlappyBird.Rendering
{
    /// <summary>
    /// Oyundaki resimleri kod ile üretir; böylece projede harici resim dosyası gerekmez.
    /// Kuşun üç hâli vardır: yükselirken (kanat yukarı), düz uçarken ve düşerken (burun aşağı).
    /// </summary>
    public static class Sprites
    {
        /// <summary>Üç daireden oluşan basit bir bulut.</summary>
        public static Bitmap CreateCloud(int width, int height)
        {
            var bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            using (var brush = new SolidBrush(Color.FromArgb(235, 255, 255, 255)))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                g.FillEllipse(brush, 0, height * 0.35f, width * 0.45f, height * 0.6f);
                g.FillEllipse(brush, width * 0.22f, 0, width * 0.5f, height * 0.9f);
                g.FillEllipse(brush, width * 0.5f, height * 0.3f, width * 0.48f, height * 0.65f);
            }
            return bmp;
        }

        public static Bitmap CreateBird(int width, int height, float tiltDegrees, bool wingUp)
        {
            var bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Kuşu merkezinden döndür (yükselirken yukarı, düşerken aşağı bakar)
                g.TranslateTransform(width / 2f, height / 2f);
                g.RotateTransform(tiltDegrees);
                g.TranslateTransform(-width / 2f, -height / 2f);

                var body = new RectangleF(4, 4, width - 12, height - 8);
                using (var bodyBrush = new LinearGradientBrush(body, Color.FromArgb(255, 221, 64), Color.FromArgb(240, 160, 20), LinearGradientMode.Vertical))
                using (var outline = new Pen(Color.FromArgb(120, 70, 10), 2f))
                {
                    g.FillEllipse(bodyBrush, body);
                    g.DrawEllipse(outline, body);
                }

                // Kanat
                var wing = wingUp
                    ? new RectangleF(6, height / 2f - 10, 16, 10)
                    : new RectangleF(6, height / 2f, 16, 10);
                using (var wingBrush = new SolidBrush(Color.FromArgb(255, 245, 200)))
                using (var outline = new Pen(Color.FromArgb(120, 70, 10), 1.5f))
                {
                    g.FillEllipse(wingBrush, wing);
                    g.DrawEllipse(outline, wing);
                }

                // Göz
                g.FillEllipse(Brushes.White, width - 20, 6, 11, 11);
                g.DrawEllipse(Pens.Black, width - 20, 6, 11, 11);
                g.FillEllipse(Brushes.Black, width - 14, 9, 4, 5);

                // Gaga
                PointF[] beak =
                {
                    new PointF(width - 12, height / 2f - 1),
                    new PointF(width - 1, height / 2f + 3),
                    new PointF(width - 12, height / 2f + 7)
                };
                using (var beakBrush = new SolidBrush(Color.FromArgb(240, 90, 40)))
                    g.FillPolygon(beakBrush, beak);
            }
            return bmp;
        }
    }
}
