
using System;
using UnityEngine;

namespace MidnightPursuit.Difficulty
{
    public sealed class ExhaustionRules
    {
        public float Duration { get; }

        public float ElapsedTime
        {
            get;
            private set;
        }

        public float NormalisedExhaustion =>
            Mathf.Clamp01(ElapsedTime / Duration);

        public bool IsFullyExhausted =>
            ElapsedTime >= Duration;

        public ExhaustionRules(float duration)
        {
            Duration = Mathf.Max(0.01f, duration);
            ElapsedTime = 0f;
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

            ElapsedTime = Mathf.Min(
                Duration,
                ElapsedTime + deltaTime
            );
        }

        public float Evaluate(
            float initialValue,
            float finalValue)
        {
            return Mathf.Lerp(
                initialValue,
                finalValue,
                NormalisedExhaustion
            );
        }

        public static float CombineSpeed(
            float baseSpeed,
            float exhaustionMultiplier,
            float flowMultiplier)
        {
            return Mathf.Max(0f, baseSpeed) *
                   Mathf.Max(0f, exhaustionMultiplier) *
                   Mathf.Max(0f, flowMultiplier);
        }

        public void SetElapsedTime(float seconds)
        {
            if (float.IsNaN(seconds) ||
                float.IsInfinity(seconds))
            {
                return;
            }

            ElapsedTime = Mathf.Clamp(
                seconds,
                0f,
                Duration
            );
        }

        public void Reset()
        {
            ElapsedTime = 0f;
        }
    }
}
