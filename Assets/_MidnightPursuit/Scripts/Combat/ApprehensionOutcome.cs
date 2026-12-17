
namespace MidnightPursuit.Combat
{
    public sealed class ApprehensionOutcome
    {
        public bool WasSuccessful { get; }

        public float FinalProgress { get; }

        public int TotalPresses { get; }

        public float Duration { get; }

        public float TimeRemaining { get; }

        public ApprehensionOutcome(
            bool wasSuccessful,
            float finalProgress,
            int totalPresses,
            float duration,
            float timeRemaining)
        {
            WasSuccessful = wasSuccessful;
            FinalProgress = finalProgress;
            TotalPresses = totalPresses;
            Duration = duration;
            TimeRemaining = timeRemaining;
        }
    }
}
