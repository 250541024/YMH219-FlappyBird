namespace FlappyBird.Core
{
    /// <summary>
    /// Oyunun sabit ayarları tek yerde toplanır. Bir değeri değiştirmek için
    /// kodun içinde sayı aramak yerine bu sınıfa bakmak yeterlidir.
    /// </summary>
    public static class GameSettings
    {
        // Oyun alanı (piksel)
        public const int AreaWidth = 480;
        public const int AreaHeight = 600;
        public const int GroundHeight = 70;

        /// <summary>Zeminin üst kenarı: kuş bu çizgiye değerse oyun biter.</summary>
        public const int PlayAreaBottom = AreaHeight - GroundHeight;

        /// <summary>Oyun döngüsü zamanlayıcısının aralığı (ms). 20 ms ≈ saniyede 50 kare.</summary>
        public const int TimerInterval = 20;

        // Kuş
        public const int BirdX = 110;
        public const int BirdWidth = 44;
        public const int BirdHeight = 32;
        public const float Gravity = 0.45f;        // Her karede düşüş hızına eklenen değer
        public const float FlapVelocity = -7.2f;   // Kanat çırpınca verilen yukarı hız
        public const float MaxFallSpeed = 10f;

        // Engeller
        public const int PipeWidth = 72;
        public const int PipeCount = 3;            // Aynı anda kullanılan engel sayısı
        public const int PipeMargin = 50;          // Boşluğun tavana/zemine en az uzaklığı

        // Seviye: her bu kadar puanda bir seviye atlanır ve oyun hızlanır
        public const int PointsPerLevel = 5;
    }
}
