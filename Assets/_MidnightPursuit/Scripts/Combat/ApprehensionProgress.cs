
using System;

namespace MidnightPursuit.Combat
{
    public sealed class ApprehensionProgress
    {
        public float Duration { get; }

        public float ProgressPerPress { get; }

        public float DecayPerSecond { get; }

        public float Progress { get; private set; }

        public float ElapsedTime { get; private set; }

        public int PressCount { get; private set; }

        public float TimeRemaining =>
            Math.Max(0f, Duration - ElapsedTime);

        public float NormalisedProgress =>
            Progress / 100f;

        public bool IsSuccessful =>
            Progress >= 100f;

        public bool HasExpired =>
            ElapsedTime >= Duration;

        public bool IsFinished =>
            IsSuccessful || HasExpired;

        public ApprehensionProgress(
            float duration,
            float progressPerPress,
            float decayPerSecond)
        {
            Duration = Math.Max(0.01f, duration);

            ProgressPerPress =
                Math.Max(0.01f, progressPerPress);

            DecayPerSecond =
                Math.Max(0f, decayPerSecond);

            Progress = 0f;
            ElapsedTime = 0f;
            PressCount = 0;
        }

        public bool RegisterPress()
        {
            if (IsFinished)
                return false;

            PressCount++;

            Progress = Math.Min(
                100f,
                Progress + ProgressPerPress
            );

            return true;
        }

        public void Tick(float deltaTime)
        {
            if (IsFinished || deltaTime <= 0f)
                return;

            float actualDelta = Math.Min(
                deltaTime,
                TimeRemaining
            );

            Progress = Math.Max(
                0f,
                Progress -
                DecayPerSecond * actualDelta
            );

            ElapsedTime = Math.Min(
                Duration,
                ElapsedTime + actualDelta
            );
        }
    }
}
