using System;

namespace FlappyBird.Core
{
    /// <summary>
    /// Bir oyunun skor, seviye, hız ve durum bilgilerini tutar. Bu değerler yalnızca bu sınıfın
    /// metotlarıyla değiştirilebilir (özelliklerin set'i private); her değişiklikte olay
    /// tetiklenir ve form ekrandaki bilgileri bu olaylarla günceller.
    /// </summary>
    public class GameSession
    {
        public Difficulty Difficulty { get; private set; } = Difficulty.Normal;
        public int Score { get; private set; }
        public int HighScore { get; private set; }

        /// <summary>Seviye: her GameSettings.PointsPerLevel puanda bir artar.</summary>
        public int Level => 1 + Score / GameSettings.PointsPerLevel;

        /// <summary>Engellerin kayma hızı (piksel/kare); seviye arttıkça artar.</summary>
        public float Speed => Difficulty.SpeedForLevel(Level);

        public GameState State { get; private set; } = GameState.Ready;

        /// <summary>Bu oyunda en yüksek skor geçildi mi?</summary>
        public bool IsNewRecord { get; private set; }

        public event EventHandler ScoreChanged;
        public event EventHandler LevelChanged;
        public event EventHandler StateChanged;

        /// <summary>Yeni oyun: skor sıfırlanır, zorluk ve o zorluğun en yüksek skoru atanır.</summary>
        public void Reset(Difficulty difficulty, int highScore)
        {
            Difficulty = difficulty ?? throw new ArgumentNullException(nameof(difficulty));
            HighScore = Math.Max(0, highScore);
            Score = 0;
            IsNewRecord = false;
            ScoreChanged?.Invoke(this, EventArgs.Empty);
            LevelChanged?.Invoke(this, EventArgs.Empty);
            SetState(GameState.Ready);
        }

        /// <summary>İlk tuşla birlikte oyun başlar (Hazır → Oynanıyor).</summary>
        public void Begin()
        {
            if (State == GameState.Ready)
                SetState(GameState.Playing);
        }

        /// <summary>Kuş bir engeli geçti. Seviye atlanırsa LevelChanged tetiklenir.</summary>
        public void AddPoint()
        {
            if (State != GameState.Playing) return;

            int oldLevel = Level;
            Score++;
            if (Score > HighScore)
            {
                HighScore = Score;
                IsNewRecord = true;
            }
            ScoreChanged?.Invoke(this, EventArgs.Empty);
            if (Level != oldLevel)
                LevelChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Oynanırken duraklatır, duraklatılmışken devam ettirir.</summary>
        public void TogglePause()
        {
            if (State == GameState.Playing) SetState(GameState.Paused);
            else if (State == GameState.Paused) SetState(GameState.Playing);
        }

        /// <summary>Kuş çarptı: oyun biter.</summary>
        public void EndGame()
        {
            if (State == GameState.Playing)
                SetState(GameState.GameOver);
        }

        private void SetState(GameState state)
        {
            State = state;
            StateChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
