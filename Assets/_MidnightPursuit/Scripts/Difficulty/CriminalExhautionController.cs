
using MidnightPursuit.Core;
using MidnightPursuit.Environment;
using MidnightPursuit.Pursuit;
using System;
using UnityEngine;

namespace MidnightPursuit.Difficulty
{
    [DefaultExecutionOrder(-100)]
    public class CriminalExhaustionController :
        MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private GameManager gameManager;

        [SerializeField]
        private WorldMovementController worldMovement;

        [SerializeField]
        private PursuitDistanceController pursuit;

        [SerializeField]
        private CriminalAttackController criminalAttacks;

        [Header("Exhaustion")]
        [SerializeField, Min(1f)]
        private float exhaustionDuration = 120f;

        [Header("Late Pursuit Settings")]
        [SerializeField, Min(0.1f)]
        private float finalMovementSpeed = 4.5f;

        [SerializeField]
        private float finalSuccessModifier = -4f;

        [SerializeField, Min(0f)]
        private float finalWrongInputModifier = 3f;

        [SerializeField, Min(0f)]
        private float finalMissedModifier = 3f;

        [SerializeField, Min(0.01f)]
        private float finalPreparationDuration = 0.6f;

        [Header("Development")]
        [SerializeField]
        private bool showDebugOverlay = false;

        private ExhaustionRules rules;

        private bool initialised;
        private bool maximumExhaustionReported;

        private float initialMovementSpeed;
        private float initialSuccessModifier;
        private float initialWrongInputModifier;
        private float initialMissedModifier;
        private float initialPreparationDuration;

        public GameManager GameManager =>
            gameManager;

        public WorldMovementController WorldMovement =>
            worldMovement;

        public PursuitDistanceController Pursuit =>
            pursuit;

        public CriminalAttackController CriminalAttacks =>
            criminalAttacks;

        public float ExhaustionDuration =>
            exhaustionDuration;

        public float FinalMovementSpeed =>
            finalMovementSpeed;

        public float FinalSuccessModifier =>
            finalSuccessModifier;

        public float FinalWrongInputModifier =>
            finalWrongInputModifier;

        public float FinalMissedModifier =>
            finalMissedModifier;

        public float FinalPreparationDuration =>
            finalPreparationDuration;

        public bool ShowDebugOverlay =>
            showDebugOverlay;

        public bool IsInitialised =>
            initialised;

        public float ActivePursuitTime
        {
            get;
            private set;
        }

        public float NormalisedExhaustion =>
            rules != null
                ? rules.NormalisedExhaustion
                : 0f;

        public bool IsFullyExhausted =>
            rules != null &&
            rules.IsFullyExhausted;

        public float CurrentMovementSpeed =>
            initialised
                ? rules.Evaluate(
                    initialMovementSpeed,
                    finalMovementSpeed)
                : worldMovement != null
                    ? worldMovement.BaseSpeed
                    : 0f;

        public float CurrentSuccessModifier =>
            initialised
                ? rules.Evaluate(
                    initialSuccessModifier,
                    finalSuccessModifier)
                : 0f;

        public float CurrentWrongInputModifier =>
            initialised
                ? rules.Evaluate(
                    initialWrongInputModifier,
                    finalWrongInputModifier)
                : 0f;

        public float CurrentMissedModifier =>
            initialised
                ? rules.Evaluate(
                    initialMissedModifier,
                    finalMissedModifier)
                : 0f;

        public float CurrentPreparationDuration =>
            initialised
                ? rules.Evaluate(
                    initialPreparationDuration,
                    finalPreparationDuration)
                : 0f;

        public event Action<float> OnExhaustionChanged;

        public event Action OnMaximumExhaustionReached;

        private void Start()
        {
            if (!HasValidReferences())
            {
                Debug.LogError(
                    "[Exhaustion] Invalid references.",
                    this
                );

                enabled = false;
                return;
            }

            initialMovementSpeed =
                worldMovement.BaseSpeed;

            initialSuccessModifier =
                pursuit.SuccessfulObstacleModifier;

            initialWrongInputModifier =
                pursuit.WrongInputModifier;

            initialMissedModifier =
                pursuit.MissedObstacleModifier;

            initialPreparationDuration =
                criminalAttacks.PreparationDuration;

            if (initialMovementSpeed <= 0f)
            {
                Debug.LogError(
                    "[Exhaustion] Base movement speed " +
                    "must be greater than zero.",
                    this
                );

                enabled = false;
                return;
            }

            rules = new ExhaustionRules(
                exhaustionDuration
            );

            ActivePursuitTime = 0f;
            maximumExhaustionReported = false;
            initialised = true;

            ApplyEffects();

            Debug.Log(
                "[Exhaustion] Initialised. " +
                $"Duration: {exhaustionDuration:0.0}s."
            );
        }

        private bool HasValidReferences()
        {
            return gameManager != null &&
                   worldMovement != null &&
                   pursuit != null &&
                   criminalAttacks != null &&
                   gameManager.WorldMovement ==
                       worldMovement &&
                   pursuit.GameManager ==
                       gameManager &&
                   criminalAttacks.GameManager ==
                       gameManager &&
                   criminalAttacks.WorldMovement ==
                       worldMovement &&
                   criminalAttacks.Pursuit ==
                       pursuit;
        }

        private void Update()
        {
            if (!initialised ||
                gameManager.IsPaused ||
                gameManager.IsGameOver ||
                gameManager.CurrentState !=
                    GameState.Running)
            {
                return;
            }

            ActivePursuitTime += Time.deltaTime;

            float previousExhaustion =
                NormalisedExhaustion;

            rules.Tick(
                Time.deltaTime,
                true,
                false
            );

            ApplyEffects();

            if (NormalisedExhaustion !=
                previousExhaustion)
            {
                OnExhaustionChanged?.Invoke(
                    NormalisedExhaustion
                );
            }

            ReportMaximumExhaustion();
        }

        private void ApplyEffects()
        {
            if (!initialised)
            {
                return;
            }

            float exhaustionSpeedMultiplier =
                CurrentMovementSpeed /
                initialMovementSpeed;

            worldMovement.SetExhaustionMultiplier(
                exhaustionSpeedMultiplier
            );

            pursuit.SetDynamicObstacleModifiers(
                CurrentSuccessModifier,
                CurrentWrongInputModifier,
                CurrentMissedModifier
            );

            criminalAttacks.SetDynamicPreparationDuration(
                CurrentPreparationDuration
            );
        }

        private void ReportMaximumExhaustion()
        {
            if (!IsFullyExhausted ||
                maximumExhaustionReported)
            {
                return;
            }

            maximumExhaustionReported = true;

            Debug.Log(
                "[Exhaustion] Maximum exhaustion reached."
            );

            OnMaximumExhaustionReached?.Invoke();
        }

        private void OnEnable()
        {
            if (initialised)
            {
                ApplyEffects();
            }
        }

        private void OnDisable()
        {
            if (!initialised)
            {
                return;
            }

            if (worldMovement != null)
            {
                worldMovement.SetExhaustionMultiplier(
                    1f
                );
            }

            if (pursuit != null)
            {
                pursuit.ClearDynamicObstacleModifiers();
            }

            if (criminalAttacks != null)
            {
                criminalAttacks
                    .ClearDynamicPreparationDuration();
            }
        }

        private void SetTestingTime(float seconds)
        {
            if (!Application.isPlaying ||
                !initialised ||
                gameManager.IsGameOver)
            {
                return;
            }

            ActivePursuitTime =
                Mathf.Max(0f, seconds);

            rules.SetElapsedTime(seconds);

            maximumExhaustionReported = false;

            ApplyEffects();

            OnExhaustionChanged?.Invoke(
                NormalisedExhaustion
            );

            ReportMaximumExhaustion();

            Debug.Log(
                $"[Exhaustion] Testing time set to " +
                $"{ActivePursuitTime:0.0}s."
            );
        }

        [ContextMenu("Testing/Set Exhaustion 0 Percent")]
        private void TestZero()
        {
            SetTestingTime(0f);
        }

        [ContextMenu("Testing/Set Exhaustion 25 Percent")]
        private void TestQuarter()
        {
            SetTestingTime(
                exhaustionDuration * 0.25f
            );
        }

        [ContextMenu("Testing/Set Exhaustion 50 Percent")]
        private void TestHalf()
        {
            SetTestingTime(
                exhaustionDuration * 0.5f
            );
        }

        [ContextMenu("Testing/Set Exhaustion 75 Percent")]
        private void TestThreeQuarters()
        {
            SetTestingTime(
                exhaustionDuration * 0.75f
            );
        }

        [ContextMenu("Testing/Set Exhaustion 100 Percent")]
        private void TestMaximum()
        {
            SetTestingTime(exhaustionDuration);
        }

        private void OnGUI()
        {
            if (!Application.isPlaying ||
                !initialised ||
                !showDebugOverlay ||
                gameManager.IsPaused ||
                gameManager.CurrentState !=
                    GameState.Running)
            {
                return;
            }

            Rect panel = new Rect(
                15f,
                Screen.height - 180f,
                285f,
                165f
            );

            GUILayout.BeginArea(
                panel,
                GUI.skin.box
            );

            GUILayout.Label(
                "EXHAUSTION — DEVELOPMENT"
            );

            GUILayout.Label(
                $"Active pursuit: " +
                $"{ActivePursuitTime:0.0}s"
            );

            GUILayout.Label(
                $"Exhaustion: " +
                $"{NormalisedExhaustion * 100f:0.0}%"
            );

            GUILayout.Label(
                $"Base pursuit speed: " +
                $"{CurrentMovementSpeed:0.00}"
            );

            GUILayout.Label(
                $"Actual world speed: " +
                $"{worldMovement.CurrentSpeed:0.00}"
            );

            GUILayout.Label(
                $"QTE: {CurrentSuccessModifier:0.00} / " +
                $"+{CurrentWrongInputModifier:0.00}"
            );

            GUILayout.Label(
                $"Attack preparation: " +
                $"{CurrentPreparationDuration:0.00}s"
            );

            GUILayout.EndArea();
        }

        private void OnValidate()
        {
            exhaustionDuration =
                Mathf.Max(1f, exhaustionDuration);

            finalMovementSpeed =
                Mathf.Max(0.1f, finalMovementSpeed);

            finalSuccessModifier =
                Mathf.Min(0f, finalSuccessModifier);

            finalWrongInputModifier =
                Mathf.Max(0f, finalWrongInputModifier);

            finalMissedModifier =
                Mathf.Max(0f, finalMissedModifier);

            finalPreparationDuration =
                Mathf.Max(
                    0.01f,
                    finalPreparationDuration
                );
        }
    }
}
