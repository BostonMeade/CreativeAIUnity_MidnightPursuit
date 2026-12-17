
namespace MidnightPursuit.Environment
{
    public sealed class RoadCrossingOutcome
    {
        public RoadCrossingChoice Choice { get; }

        public int SuccessfulQTEs { get; }

        public int FailedQTEs { get; }

        public float DistanceModifier { get; }

        public bool WasAutomaticChoice { get; }

        public RoadCrossingOutcome(
            RoadCrossingChoice choice,
            int successfulQTEs,
            int failedQTEs,
            float distanceModifier,
            bool wasAutomaticChoice)
        {
            Choice = choice;
            SuccessfulQTEs = successfulQTEs;
            FailedQTEs = failedQTEs;
            DistanceModifier = distanceModifier;
            WasAutomaticChoice = wasAutomaticChoice;
        }
    }
}
