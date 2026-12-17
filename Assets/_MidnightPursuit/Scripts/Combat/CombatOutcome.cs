
namespace MidnightPursuit.Combat
{
    public sealed class CombatOutcome
    {
        public int TotalChallenges { get; }

        public int SuccessfulChallenges { get; }

        public int WrongInputs { get; }

        public int MissedChallenges { get; }

        public int RequiredSuccesses { get; }

        public float Duration { get; }

        public int FailedChallenges =>
            WrongInputs + MissedChallenges;

        public float SuccessRate =>
            TotalChallenges > 0
                ? (float)SuccessfulChallenges /
                    TotalChallenges
                : 0f;

        public bool WasSuccessful =>
            SuccessfulChallenges >= RequiredSuccesses;

        public CombatOutcome(
            int totalChallenges,
            int successfulChallenges,
            int wrongInputs,
            int missedChallenges,
            int requiredSuccesses,
            float duration)
        {
            TotalChallenges = totalChallenges;

            SuccessfulChallenges =
                successfulChallenges;

            WrongInputs = wrongInputs;

            MissedChallenges = missedChallenges;

            RequiredSuccesses = requiredSuccesses;

            Duration = duration;
        }
    }
}
