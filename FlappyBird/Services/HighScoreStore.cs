using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace FlappyBird.Services
{
    /// <summary>
    /// En yüksek skorları her zorluk seviyesi için ayrı ayrı bir metin dosyasında saklar.
    /// Dosya biçimi (her satırda bir seviye):
    ///   Kolay=12
    ///   Normal=8
    /// Dosya yoksa tüm skorlar 0 kabul edilir; bozuk satırlar atlanır.
    /// </summary>
    public class HighScoreStore
    {
        private readonly Dictionary<string, int> scores = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        public HighScoreStore(string filePath)
        {
            FilePath = filePath;
        }

        public static string DefaultPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "YMH219-FlappyBird", "en-yuksek-skor.txt");

        public string FilePath { get; }

        /// <summary>Dosyada okunamayan (bozuk) satır sayısı.</summary>
        public int SkippedLines { get; private set; }

        /// <summary>
        /// Skorları dosyadan okur. Dosya hiç yoksa hata değildir (ilk çalıştırma).
        /// Dosya okunamazsa HighScoreException fırlatılır.
        /// </summary>
        public void Load()
        {
            scores.Clear();
            SkippedLines = 0;
            if (!File.Exists(FilePath)) return;

            try
            {
                using (var reader = new StreamReader(FilePath, Encoding.UTF8))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        string[] parts = line.Split('=');
                        if (parts.Length == 2 && int.TryParse(parts[1].Trim(), out int value) && value >= 0)
                            scores[parts[0].Trim()] = value;
                        else
                            SkippedLines++;
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new HighScoreException("En yüksek skor dosyası okunamadı: " + ex.Message, ex);
            }
        }

        public int Get(string difficulty)
        {
            return scores.TryGetValue(difficulty, out int value) ? value : 0;
        }

        /// <summary>Skoru kaydeder (yalnızca öncekinden yüksekse). Yazılamazsa HighScoreException.</summary>
        public void Save(string difficulty, int score)
        {
            if (score <= Get(difficulty)) return;
            scores[difficulty] = score;

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                using (var writer = new StreamWriter(FilePath, false, new UTF8Encoding(false)))
                {
                    foreach (KeyValuePair<string, int> pair in scores)
                        writer.WriteLine(pair.Key + "=" + pair.Value);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new HighScoreException("En yüksek skor kaydedilemedi: " + ex.Message, ex);
            }
        }
    }

    /// <summary>En yüksek skor dosyası okunamadığında veya yazılamadığında fırlatılır.</summary>
    public class HighScoreException : Exception
    {
        public HighScoreException(string message, Exception inner) : base(message, inner) { }
    }
}
