
using System;

namespace MidnightPursuit.Combat
{
    public enum EncounterFailureType
    {
        Combat,
        Apprehension
    }

    public sealed class EncounterRecoveryRules
    {
        public float CombatPenalty { get; }

        public float ApprehensionPenalty { get; }

        public float CooldownDuration { get; }

        public float CooldownRemaining
        {
            get;
            private set;
        }

        public bool IsOnCooldown =>
            CooldownRemaining > 0f;

        public EncounterRecoveryRules(
            float combatPenalty,
            float apprehensionPenalty,
            float cooldownDuration)
        {
            CombatPenalty =
                Math.Max(0f, combatPenalty);

            ApprehensionPenalty =
                Math.Max(0f, apprehensionPenalty);

            CooldownDuration =
                Math.Max(0f, cooldownDuration);

            CooldownRemaining = 0f;
        }

        public float GetPenalty(
            EncounterFailureType failureType)
        {
            switch (failureType)
            {
                case EncounterFailureType.Combat:
                    return CombatPenalty;

                case EncounterFailureType.Apprehension:
                    return ApprehensionPenalty;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(failureType)
                    );
            }
        }

        public float CalculateRecoveryDistance(
            float currentDistance,
            float minimumDistance,
            float maximumDistance,
            EncounterFailureType failureType)
        {
            float result =
                currentDistance +
                GetPenalty(failureType);

            return Math.Max(
                minimumDistance,
                Math.Min(maximumDistance, result)
            );
        }

        public void BeginCooldown()
        {
            CooldownRemaining = CooldownDuration;
        }

        public void Tick(
            float deltaTime,
            bool isRunning,
            bool isPaused)
        {
            if (!isRunning ||
                isPaused ||
                deltaTime <= 0f ||
                !IsOnCooldown)
            {
                return;
            }

            CooldownRemaining = Math.Max(
                0f,
                CooldownRemaining - deltaTime
            );
        }

        public void Reset()
        {
            CooldownRemaining = 0f;
        }
    }
}
