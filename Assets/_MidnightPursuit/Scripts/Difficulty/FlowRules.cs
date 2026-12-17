
using UnityEngine;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Difficulty
{
    public sealed class FlowRules
    {
        public float BonusPerSuccess { get; }

        public float MaximumBonus { get; }

        public float TransitionDuration { get; }

        public int CurrentStreak
        {
            get;
            private set;
        }

        public int HighestStreak
        {
            get;
            private set;
        }

        public int TotalSuccesses
        {
            get;
            private set;
        }

        public int TotalFlowBreaks
        {
            get;
            private set;
        }

        public float TargetBonus =>
            Mathf.Min(
                MaximumBonus,
                CurrentStreak * BonusPerSuccess
            );

        public float TargetMultiplier =>
            1f + TargetBonus;

        public float CurrentMultiplier
        {
            get;
            private set;
        } = 1f;

        public bool IsAtMaximumFlow =>
            MaximumBonus > 0f &&
            TargetBonus >= MaximumBonus;

        public FlowRules(
            float bonusPerSuccess,
            float maximumBonus,
            float transitionDuration)
        {
            BonusPerSuccess =
                Mathf.Max(0f, bonusPerSuccess);

            MaximumBonus =
                Mathf.Max(0f, maximumBonus);

            TransitionDuration =
                Mathf.Max(0f, transitionDuration);
        }

        public bool RegisterResult(QTEResult result)
        {
            switch (result)
            {
                case QTEResult.Success:

                    if (CurrentStreak < int.MaxValue)
                        CurrentStreak++;

                    if (TotalSuccesses < int.MaxValue)
                        TotalSuccesses++;

                    HighestStreak = Mathf.Max(
                        HighestStreak,
                        CurrentStreak
                    );

                    return true;

                case QTEResult.WrongInput:
                case QTEResult.Missed:

                    return BreakFlow();

                default:
                    return false;
            }
        }

        public bool BreakFlow()
        {
            if (CurrentStreak == 0)
                return false;

            CurrentStreak = 0;

            if (TotalFlowBreaks < int.MaxValue)
                TotalFlowBreaks++;

            return true;
        }

        public void Tick(
            float deltaTime,
            bool isRunning,
            bool isPaused)
        {
            if (!isRunning ||
                isPaused ||
                deltaTime <= 0f ||
                float.IsNaN(deltaTime) ||
                float.IsInfinity(deltaTime))
            {
                return;
            }

            if (TransitionDuration <= 0f)
            {
                CurrentMultiplier =
                    TargetMultiplier;

                return;
            }

            float transitionSpeed =
                MaximumBonus /
                TransitionDuration;

            CurrentMultiplier = Mathf.MoveTowards(
                CurrentMultiplier,
                TargetMultiplier,
                transitionSpeed * deltaTime
            );
        }

        public void Reset()
        {
            CurrentStreak = 0;
            HighestStreak = 0;
            TotalSuccesses = 0;
            TotalFlowBreaks = 0;

            CurrentMultiplier = 1f;
        }
    }
}
