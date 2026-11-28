using System.Collections.Generic;

namespace FlappyBird.Core
{
    /// <summary>
    /// Zorluk seviyesi: boşluk yüksekliği, başlangıç hızı, seviye başına hız artışı ve
    /// engeller arası mesafe. Hazır nesneler: Easy, Normal, Hard.
    /// </summary>
    public sealed class Difficulty
    {
        public static readonly Difficulty Easy = new Difficulty("Kolay", gapSize: 185, startSpeed: 3.2f, speedStep: 0.35f, maxSpeed: 6f, pipeSpacing: 240);
        public static readonly Difficulty Normal = new Difficulty("Normal", gapSize: 160, startSpeed: 4f, speedStep: 0.5f, maxSpeed: 8f, pipeSpacing: 220);
        public static readonly Difficulty Hard = new Difficulty("Zor", gapSize: 138, startSpeed: 5f, speedStep: 0.6f, maxSpeed: 10f, pipeSpacing: 205);

        public static IReadOnlyList<Difficulty> All { get; } = new[] { Easy, Normal, Hard };

        private Difficulty(string name, int gapSize, float startSpeed, float speedStep, float maxSpeed, int pipeSpacing)
        {
            Name = name;
            GapSize = gapSize;
            StartSpeed = startSpeed;
            SpeedStep = speedStep;
            MaxSpeed = maxSpeed;
            PipeSpacing = pipeSpacing;
        }

        public string Name { get; }
        public int GapSize { get; }
        public float StartSpeed { get; }

        /// <summary>Her seviye atlandığında hıza eklenen değer.</summary>
        public float SpeedStep { get; }

        /// <summary>Hız bu değeri geçmez (oyun oynanamaz hâle gelmesin).</summary>
        public float MaxSpeed { get; }

        public int PipeSpacing { get; }

        /// <summary>Verilen seviyedeki hız.</summary>
        public float SpeedForLevel(int level)
        {
            float speed = StartSpeed + (level - 1) * SpeedStep;
            return speed > MaxSpeed ? MaxSpeed : speed;
        }

        public override string ToString() => Name;
    }
}
