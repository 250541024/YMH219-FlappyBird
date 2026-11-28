using System;

namespace FlappyBird.Core
{
    /// <summary>
    /// Bir oyunun skor, hız ve durum bilgilerini tutar. Bu değerler yalnızca bu sınıfın
    /// metotlarıyla değiştirilebilir (özelliklerin set'i private); her değişiklikte olay
    /// tetiklenir ve form ekrandaki bilgileri bu olaylarla günceller.
    /// </summary>
    public class GameSession
    {
        public const float StartSpeed = 4f;

        public int Score { get; private set; }
        public int HighScore { get; private set; }
        public float Speed { get; private set; } = StartSpeed;
        public GameState State { get; private set; } = GameState.Ready;

        /// <summary>Bu oyunda en yüksek skor geçildi mi?</summary>
        public bool IsNewRecord { get; private set; }

        public event EventHandler ScoreChanged;
        public event EventHandler StateChanged;

        /// <summary>Yeni oyun: skor sıfırlanır, oyun Hazır durumuna geçer.</summary>
        public void Reset()
        {
            Score = 0;
            Speed = StartSpeed;
            IsNewRecord = false;
            ScoreChanged?.Invoke(this, EventArgs.Empty);
            SetState(GameState.Ready);
        }

        /// <summary>İlk tuşla birlikte oyun başlar (Hazır → Oynanıyor).</summary>
        public void Begin()
        {
            if (State == GameState.Ready)
                SetState(GameState.Playing);
        }

        /// <summary>Kuş bir engeli geçti.</summary>
        public void AddPoint()
        {
            if (State != GameState.Playing) return;

            Score++;
            if (Score > HighScore)
            {
                HighScore = Score;
                IsNewRecord = true;
            }
            ScoreChanged?.Invoke(this, EventArgs.Empty);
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
