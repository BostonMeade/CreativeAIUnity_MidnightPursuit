
namespace MidnightPursuit.Difficulty
{
    public sealed class CombatDifficultySnapshot
    {
        public float Exhaustion { get; }

        public int RequiredSuccesses { get; }

        public float EarlyTolerance { get; }

        public float LateTolerance { get; }

        public float ProgressPerPress { get; }

        public float DecayPerSecond { get; }

        public float TotalInputWindow =>
            EarlyTolerance + LateTolerance;

        public CombatDifficultySnapshot(
            float exhaustion,
            int requiredSuccesses,
            float earlyTolerance,
            float lateTolerance,
            float progressPerPress,
            float decayPerSecond)
        {
            Exhaustion = exhaustion;

            RequiredSuccesses = requiredSuccesses;

            EarlyTolerance = earlyTolerance;

            LateTolerance = lateTolerance;

            ProgressPerPress = progressPerPress;

            DecayPerSecond = decayPerSecond;
        }
    }
}
