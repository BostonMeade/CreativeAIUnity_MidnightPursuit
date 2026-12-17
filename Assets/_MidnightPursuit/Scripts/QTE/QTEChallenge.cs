
using System;

namespace MidnightPursuit.QTE
{
    public sealed class QTEChallenge
    {
        public QTEDirection RequiredDirection { get; }

        public float TargetTime { get; }

        public float EarlyTolerance { get; }

        public float LateTolerance { get; }

        public float WindowStart =>
            TargetTime - EarlyTolerance;

        public float WindowEnd =>
            TargetTime + LateTolerance;

        public QTEResult Result { get; private set; }

        public bool IsResolved =>
            Result != QTEResult.Pending;

        public event Action<QTEChallenge, QTEResult>
            OnResolved;

        public QTEChallenge(
            QTEDirection direction,
            float targetTime,
            float earlyTolerance,
            float lateTolerance)
        {
            RequiredDirection = direction;
            TargetTime = targetTime;

            EarlyTolerance =
                Math.Max(0f, earlyTolerance);

            LateTolerance =
                Math.Max(0f, lateTolerance);

            Result = QTEResult.Pending;
        }

        public bool IsWithinWindow(float currentTime)
        {
            return currentTime >= WindowStart &&
                   currentTime <= WindowEnd;
        }

        public bool SubmitInput(
            QTEDirection direction,
            float currentTime)
        {
            if (IsResolved)
                return false;

            if (currentTime < WindowStart)
                return false;

            if (currentTime > WindowEnd)
            {
                Resolve(QTEResult.Missed);
                return false;
            }

            Resolve(
                direction == RequiredDirection
                    ? QTEResult.Success
                    : QTEResult.WrongInput
            );

            return true;
        }

        public void Tick(float currentTime)
        {
            if (IsResolved)
                return;

            if (currentTime > WindowEnd)
            {
                Resolve(QTEResult.Missed);
            }
        }

        public void Cancel()
        {
            Resolve(QTEResult.Cancelled);
        }

        private void Resolve(QTEResult result)
        {
            if (IsResolved)
                return;

            Result = result;

            OnResolved?.Invoke(this, result);
        }
    }
}
