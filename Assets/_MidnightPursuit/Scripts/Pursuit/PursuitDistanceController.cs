
using System;
using UnityEngine;
using MidnightPursuit.Core;
using MidnightPursuit.QTE;
using MidnightPursuit.Environment;

namespace MidnightPursuit.Pursuit
{
    public class PursuitDistanceController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private GameManager gameManager;

        [SerializeField]
        private RoadChoiceController roadChoiceController;

        [Header("Distance Settings")]
        [SerializeField, Min(0f)]
        private float startingDistance = 50f;

        [SerializeField, Min(0f)]
        private float minimumDistance = 0f;

        [SerializeField, Min(1f)]
        private float maximumDistance = 100f;

        [Header("Pursuit Thresholds")]
        [SerializeField, Min(0f)]
        private float visibilityThreshold = 40f;

        [SerializeField, Min(0f)]
        private float encounterThreshold = 5f;

        [Header("Obstacle Outcomes")]
        [SerializeField]
        private float successfulObstacleModifier = -3f;

        [SerializeField]
        private float wrongInputModifier = 5f;

        [SerializeField]
        private float missedObstacleModifier = 5f;

        private bool useDynamicObstacleModifiers;

        private float dynamicSuccessModifier;
        private float dynamicWrongInputModifier;
        private float dynamicMissedModifier;

        public float EffectiveSuccessfulObstacleModifier =>
    useDynamicObstacleModifiers
        ? dynamicSuccessModifier
        : successfulObstacleModifier;

        public float EffectiveWrongInputModifier =>
            useDynamicObstacleModifiers
                ? dynamicWrongInputModifier
                : wrongInputModifier;

        public float EffectiveMissedObstacleModifier =>
            useDynamicObstacleModifiers
                ? dynamicMissedModifier
                : missedObstacleModifier;

        public bool HasDynamicObstacleModifiers =>
            useDynamicObstacleModifiers;

        private bool defeatRequested;

        public float CurrentDistance
        {
            get;
            private set;
        }

        public float StartingDistance =>
            startingDistance;

        public float MinimumDistance =>
            minimumDistance;

        public float MaximumDistance =>
            maximumDistance;

        public float VisibilityThreshold =>
            visibilityThreshold;

        public float EncounterThreshold =>
            encounterThreshold;

        public float SuccessfulObstacleModifier =>
            successfulObstacleModifier;

        public float WrongInputModifier =>
            wrongInputModifier;

        public float MissedObstacleModifier =>
            missedObstacleModifier;

        public GameManager GameManager =>
            gameManager;

        public RoadChoiceController RoadChoiceController =>
            roadChoiceController;

        public float NormalisedDistance =>
            Mathf.InverseLerp(
                minimumDistance,
                maximumDistance,
                CurrentDistance
            );

        public bool IsCriminalWithinVisibilityRange =>
            CurrentDistance <= visibilityThreshold;

        public bool IsCriminalWithinEncounterRange =>
            CurrentDistance <= encounterThreshold;

        public bool HasCriminalEscaped =>
            CurrentDistance >= maximumDistance;

        public string LastChangeReason
        {
            get;
            private set;
        }

        public float LastDistanceChange
        {
            get;
            private set;
        }

        public event Action<float, float>
            OnDistanceChanged;

        public event Action<bool>
            OnVisibilityRangeChanged;

        public event Action<bool>
            OnEncounterRangeChanged;

        public event Action
            OnCriminalEscaped;

        private void Awake()
        {
            CurrentDistance = Mathf.Clamp(
                startingDistance,
                minimumDistance,
                maximumDistance
            );

            LastChangeReason = "Pursuit started";
            LastDistanceChange = 0f;

            defeatRequested = false;
        }

        public void SetDynamicObstacleModifiers(
    float success,
    float wrongInput,
    float missed)
        {
            if (float.IsNaN(success) ||
                float.IsNaN(wrongInput) ||
                float.IsNaN(missed) ||
                float.IsInfinity(success) ||
                float.IsInfinity(wrongInput) ||
                float.IsInfinity(missed))
            {
                return;
            }

            dynamicSuccessModifier =
                Mathf.Min(0f, success);

            dynamicWrongInputModifier =
                Mathf.Max(0f, wrongInput);

            dynamicMissedModifier =
                Mathf.Max(0f, missed);

            useDynamicObstacleModifiers = true;
        }

        public void ClearDynamicObstacleModifiers()
        {
            useDynamicObstacleModifiers = false;
        }
        private void OnEnable()
        {
            QTEObstacle.OnObstacleResolved +=
                HandleObstacleResolved;

            if (roadChoiceController != null)
            {
                roadChoiceController.OnOutcomeRecorded +=
                    HandleRoadOutcome;
            }
        }

        private void OnDisable()
        {
            QTEObstacle.OnObstacleResolved -=
                HandleObstacleResolved;

            if (roadChoiceController != null)
            {
                roadChoiceController.OnOutcomeRecorded -=
                    HandleRoadOutcome;
            }
        }

        private void Update()
        {
            if (HasCriminalEscaped)
            {
                TryRequestDefeat();
            }
        }


        public float CalculateObstacleModifier(
            QTEResult result)
        {
            switch (result)
            {
                case QTEResult.Success:
                    return EffectiveSuccessfulObstacleModifier;

                case QTEResult.WrongInput:
                    return EffectiveWrongInputModifier;

                case QTEResult.Missed:
                    return EffectiveMissedObstacleModifier;

                default:
                    return 0f;
            }
        }


        private void HandleObstacleResolved(
            QTEObstacle obstacle,
            QTEResult result)
        {
            if (gameManager == null ||
                gameManager.CurrentState !=
                    GameState.Running)
            {
                return;
            }

            if (result == QTEResult.Cancelled ||
                result == QTEResult.Pending)
            {
                return;
            }

            float modifier =
                CalculateObstacleModifier(result);

            ApplyDistanceModifier(
                modifier,
                $"Obstacle: {result}"
            );
        }

        private void HandleRoadOutcome(
            RoadCrossingOutcome outcome)
        {
            if (outcome == null ||
                gameManager == null ||
                gameManager.CurrentState !=
                    GameState.RoadCrossing)
            {
                return;
            }

            ApplyDistanceModifier(
                outcome.DistanceModifier,
                $"Road: {outcome.Choice}"
            );
        }

        public bool ApplyDistanceModifier(
            float modifier,
            string reason)
        {
            if (!CanChangeDistance())
                return false;

            if (float.IsNaN(modifier) ||
                float.IsInfinity(modifier))
            {
                return false;
            }

            return SetDistance(
                CurrentDistance + modifier,
                reason
            );
        }

        public bool SetDistance(
            float distance,
            string reason)
        {
            if (!CanChangeDistance())
                return false;

            if (float.IsNaN(distance) ||
                float.IsInfinity(distance))
            {
                return false;
            }

            float previousDistance =
                CurrentDistance;

            bool previouslyVisible =
                IsCriminalWithinVisibilityRange;

            bool previouslyInEncounterRange =
                IsCriminalWithinEncounterRange;

            CurrentDistance = Mathf.Clamp(
                distance,
                minimumDistance,
                maximumDistance
            );

            if (Mathf.Approximately(
                    previousDistance,
                    CurrentDistance))
            {
                return false;
            }

            LastDistanceChange =
                CurrentDistance - previousDistance;

            LastChangeReason = reason;

            Debug.Log(
                $"[Pursuit] {reason}: " +
                $"{previousDistance:0.##} -> " +
                $"{CurrentDistance:0.##} " +
                $"({LastDistanceChange:+0.##;-0.##;0})"
            );

            OnDistanceChanged?.Invoke(
                previousDistance,
                CurrentDistance
            );

            if (previouslyVisible !=
                IsCriminalWithinVisibilityRange)
            {
                Debug.Log(
                    "[Pursuit] Criminal visibility range: " +
                    IsCriminalWithinVisibilityRange
                );

                OnVisibilityRangeChanged?.Invoke(
                    IsCriminalWithinVisibilityRange
                );
            }

            if (previouslyInEncounterRange !=
                IsCriminalWithinEncounterRange)
            {
                Debug.Log(
                    "[Pursuit] Criminal encounter range: " +
                    IsCriminalWithinEncounterRange
                );

                OnEncounterRangeChanged?.Invoke(
                    IsCriminalWithinEncounterRange
                );
            }

            // Defeat is evaluated in Update so that
            // road completion can finish its transition.

            return true;
        }

        private bool CanChangeDistance()
        {
            return gameManager != null &&
                   !gameManager.IsPaused &&
                   !gameManager.IsGameOver &&
                   !HasCriminalEscaped;
        }

        private void TryRequestDefeat()
        {
            if (defeatRequested ||
                gameManager == null ||
                gameManager.IsPaused ||
                gameManager.IsGameOver)
            {
                return;
            }

            // Allow an active road encounter to finish
            // restoring the environment first.
            if (gameManager.CurrentState !=
                GameState.Running)
            {
                return;
            }

            defeatRequested = true;

            if (!gameManager.TryChangeState(
                    GameState.Defeat))
            {
                defeatRequested = false;
                return;
            }

            Debug.Log(
                "[Pursuit] The criminal has escaped."
            );

            OnCriminalEscaped?.Invoke();
        }

        private void OnValidate()
        {
            minimumDistance =
                Mathf.Max(0f, minimumDistance);

            maximumDistance = Mathf.Max(
                minimumDistance + 1f,
                maximumDistance
            );

            startingDistance = Mathf.Clamp(
                startingDistance,
                minimumDistance,
                maximumDistance
            );

            visibilityThreshold = Mathf.Clamp(
                visibilityThreshold,
                minimumDistance,
                maximumDistance
            );

            encounterThreshold = Mathf.Clamp(
                encounterThreshold,
                minimumDistance,
                visibilityThreshold
            );
        }

        [ContextMenu("Testing/Distance 50")]
        private void DebugDistance50()
        {
            if (Application.isPlaying)
                SetDistance(50f, "Debug");
        }

        [ContextMenu("Testing/Distance 21")]
        private void DebugDistance21()
        {
            if (Application.isPlaying)
                SetDistance(21f, "Debug");
        }

        [ContextMenu("Testing/Distance 20")]
        private void DebugDistance20()
        {
            if (Application.isPlaying)
                SetDistance(20f, "Debug");
        }

        [ContextMenu("Testing/Distance 10")]
        private void DebugDistance10()
        {
            if (Application.isPlaying)
                SetDistance(10f, "Debug");
        }

        [ContextMenu("Testing/Distance 0")]
        private void DebugDistance0()
        {
            if (Application.isPlaying)
                SetDistance(0f, "Debug");
        }

        [ContextMenu("Testing/Distance 95")]
        private void DebugDistance95()
        {
            if (Application.isPlaying)
                SetDistance(95f, "Debug");
        }

        [ContextMenu("Testing/Distance 100")]
        private void DebugDistance100()
        {
            if (Application.isPlaying)
                SetDistance(100f, "Debug");
        }

        [ContextMenu("Testing/Simulate Success")]
        private void DebugSuccess()
        {
            if (Application.isPlaying)
            {
                ApplyDistanceModifier(
                    successfulObstacleModifier,
                    "Debug success"
                );
            }
        }

        [ContextMenu("Testing/Simulate Failure")]
        private void DebugFailure()
        {
            if (Application.isPlaying)
            {
                ApplyDistanceModifier(
                    wrongInputModifier,
                    "Debug failure"
                );
            }
        }
    }
}
