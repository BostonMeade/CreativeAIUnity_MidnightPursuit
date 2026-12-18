
using UnityEngine;

namespace MidnightPursuit.Difficulty
{
    public static class CombatDifficultyRules
    {
        public static CombatDifficultySnapshot Calculate(
            float exhaustion,
            int challengeCount,
            float challengeInterval,
            int initialRequiredSuccesses,
            int finalRequiredSuccesses,
            float initialEarlyTolerance,
            float finalEarlyTolerance,
            float initialLateTolerance,
            float finalLateTolerance,
            float initialProgressPerPress,
            float finalProgressPerPress,
            float initialDecayPerSecond,
            float finalDecayPerSecond)
        {
            if (float.IsNaN(exhaustion))
                exhaustion = 0f;

            exhaustion = Mathf.Clamp01(exhaustion);

            challengeCount =
                Mathf.Max(1, challengeCount);

            challengeInterval =
                Mathf.Max(0.01f, challengeInterval);

            int requiredSuccesses = Mathf.Clamp(
                Mathf.RoundToInt(
                    Mathf.Lerp(
                        initialRequiredSuccesses,
                        finalRequiredSuccesses,
                        exhaustion
                    )
                ),
                1,
                challengeCount
            );

            float maximumTolerance =
                challengeInterval * 0.49f;

            float earlyTolerance = Mathf.Clamp(
                Mathf.Lerp(
                    initialEarlyTolerance,
                    finalEarlyTolerance,
                    exhaustion
                ),
                0.001f,
                maximumTolerance
            );

            float lateTolerance = Mathf.Clamp(
                Mathf.Lerp(
                    initialLateTolerance,
                    finalLateTolerance,
                    exhaustion
                ),
                0.001f,
                maximumTolerance
            );

            float progressPerPress = Mathf.Clamp(
                Mathf.Lerp(
                    initialProgressPerPress,
                    finalProgressPerPress,
                    exhaustion
                ),
                0.01f,
                100f
            );

            float decayPerSecond = Mathf.Max(
                0f,
                Mathf.Lerp(
                    initialDecayPerSecond,
                    finalDecayPerSecond,
                    exhaustion
                )
            );

            return new CombatDifficultySnapshot(
                exhaustion,
                requiredSuccesses,
                earlyTolerance,
                lateTolerance,
                progressPerPress,
                decayPerSecond
            );
        }
    }
}
