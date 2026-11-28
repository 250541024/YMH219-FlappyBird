namespace FlappyBird.Core
{
    /// <summary>Oyunun içinde bulunabileceği durumlar.</summary>
    public enum GameState
    {
        /// <summary>Oyun başlamaya hazır; kuş yerinde süzülür, ilk tuşu bekler.</summary>
        Ready,

        /// <summary>Oyun oynanıyor.</summary>
        Playing,

        /// <summary>Oyun duraklatıldı; hiçbir şey hareket etmez.</summary>
        Paused,

        /// <summary>Kuş bir engele veya zemine çarptı.</summary>
        GameOver
    }
}
