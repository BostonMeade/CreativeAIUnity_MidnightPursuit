
using System;
using UnityEngine;
using MidnightPursuit.Core;
using MidnightPursuit.Pursuit;

namespace MidnightPursuit.Combat
{
    public class EncounterRecoveryController :
        MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private GameManager gameManager;

        [SerializeField]
        private PursuitDistanceController pursuit;

        [Header("Failure Penalties")]
        [SerializeField, Min(0f)]
        private float combatFailurePenalty = 25f;

        [SerializeField, Min(0f)]
        private float apprehensionFailurePenalty = 20f;

        [Header("Encounter Cooldown")]
        [SerializeField, Min(0f)]
        private float cooldownDuration = 6f;

        [Header("Presentation")]
        [SerializeField]
        private bool showRecoveryOverlay = true;

        private EncounterRecoveryRules rules;

        private bool initialised;
        private bool recovering;

        public GameManager GameManager =>
            gameManager;

        public PursuitDistanceController Pursuit =>
            pursuit;

        public float CombatFailurePenalty =>
            combatFailurePenalty;

        public float ApprehensionFailurePenalty =>
            apprehensionFailurePenalty;

        public float CooldownDuration =>
            cooldownDuration;

        public bool ShowRecoveryOverlay =>
            showRecoveryOverlay;

        public bool IsOnCooldown =>
            rules != null &&
            rules.IsOnCooldown;

        public float CooldownRemaining =>
            rules != null
                ? rules.CooldownRemaining
                : 0f;

        public bool CanBeginEncounter =>
            initialised &&
            !recovering &&
            !IsOnCooldown &&
            gameManager != null &&
            !gameManager.IsPaused &&
            !gameManager.IsGameOver &&
            gameManager.CurrentState ==
                GameState.Running;

        public int TotalRecoveries
        {
            get;
            private set;
        }

        public int CombatFailures
        {
            get;
            private set;
        }

        public int ApprehensionFailures
        {
            get;
            private set;
        }

        public float LastDistanceBefore
        {
            get;
            private set;
        }

        public float LastDistanceAfter
        {
            get;
            private set;
        }

        public float LastAppliedPenalty =>
            LastDistanceAfter - LastDistanceBefore;

        public EncounterFailureType? LastFailureType
        {
            get;
            private set;
        }

        public event Action<
            EncounterFailureType,
            float,
            float> OnRecoveryCompleted;

        public event Action OnCooldownStarted;

        public event Action OnCooldownCompleted;

        private void Start()
        {
            if (gameManager == null ||
                pursuit == null ||
                pursuit.GameManager != gameManager)
            {
                Debug.LogError(
                    "[EncounterRecovery] Invalid references.",
                    this
                );

                enabled = false;
                return;
            }

            rules = new EncounterRecoveryRules(
                combatFailurePenalty,
                apprehensionFailurePenalty,
                cooldownDuration
            );

            initialised = true;
        }

        private void Update()
        {
            if (!initialised ||
                gameManager.IsGameOver)
            {
                return;
            }

            bool wasOnCooldown =
                rules.IsOnCooldown;

            rules.Tick(
                Time.deltaTime,
                gameManager.CurrentState ==
                    GameState.Running,
                gameManager.IsPaused
            );

            if (wasOnCooldown &&
                !rules.IsOnCooldown)
            {
                Debug.Log(
                    "[EncounterRecovery] Cooldown completed."
                );

                OnCooldownCompleted?.Invoke();
            }
        }

        public bool RecoverFromCombatFailure()
        {
            return Recover(
                EncounterFailureType.Combat
            );
        }

        public bool RecoverFromApprehensionFailure()
        {
            return Recover(
                EncounterFailureType.Apprehension
            );
        }

        public bool Recover(
            EncounterFailureType failureType)
        {
            if (!initialised ||
                recovering ||
                gameManager.IsPaused ||
                gameManager.IsGameOver ||
                pursuit.HasCriminalEscaped)
            {
                return false;
            }

            GameState expectedState;

            switch (failureType)
            {
                case EncounterFailureType.Combat:
                    expectedState = GameState.Combat;
                    break;

                case EncounterFailureType.Apprehension:
                    expectedState =
                        GameState.Apprehension;
                    break;

                default:
                    return false;
            }

            if (gameManager.CurrentState !=
                expectedState)
            {
                return false;
            }

            if (!GameManager.CanTransition(
                    expectedState,
                    GameState.Running))
            {
                return false;
            }

            recovering = true;

            try
            {
                float previousDistance =
                    pursuit.CurrentDistance;

                float targetDistance =
                    rules.CalculateRecoveryDistance(
                        previousDistance,
                        pursuit.MinimumDistance,
                        pursuit.MaximumDistance,
                        failureType
                    );

                string reason =
                    failureType ==
                        EncounterFailureType.Combat
                        ? "Combat failure"
                        : "Apprehension failure";

                // Apply the penalty before returning
                // to Running so character visibility
                // and positioning use the new distance.

                pursuit.SetDistance(
                    targetDistance,
                    reason
                );

                if (!Mathf.Approximately(
                        pursuit.CurrentDistance,
                        targetDistance))
                {
                    Debug.LogError(
                        "[EncounterRecovery] Distance " +
                        "penalty could not be applied.",
                        this
                    );

                    return false;
                }

                // Start cooldown before the state
                // transition to prevent re-entry.

                rules.BeginCooldown();

                if (!gameManager.TryChangeState(
                        GameState.Running))
                {
                    rules.Reset();

                    Debug.LogError(
                        "[EncounterRecovery] Failed to " +
                        "return to Running.",
                        this
                    );

                    return false;
                }

                LastFailureType = failureType;

                LastDistanceBefore =
                    previousDistance;

                LastDistanceAfter =
                    pursuit.CurrentDistance;

                TotalRecoveries++;

                if (failureType ==
                    EncounterFailureType.Combat)
                {
                    CombatFailures++;
                }
                else
                {
                    ApprehensionFailures++;
                }

                Debug.Log(
                    $"[EncounterRecovery] {reason}: " +
                    $"{LastDistanceBefore:0.##} -> " +
                    $"{LastDistanceAfter:0.##}. " +
                    $"Cooldown: {CooldownRemaining:0.0}s"
                );

                if (rules.IsOnCooldown)
                {
                    OnCooldownStarted?.Invoke();
                }

                OnRecoveryCompleted?.Invoke(
                    failureType,
                    LastDistanceBefore,
                    LastDistanceAfter
                );

                return true;
            }
            finally
            {
                recovering = false;
            }
        }

        private void OnGUI()
        {
            if (!Application.isPlaying ||
                !initialised ||
                !showRecoveryOverlay ||
                !IsOnCooldown ||
                gameManager.IsPaused ||
                gameManager.CurrentState !=
                    GameState.Running)
            {
                return;
            }

            float width = Mathf.Min(
                280f,
                Screen.width - 30f
            );

            Rect panel = new Rect(
                Screen.width - width - 15f,
                20f,
                width,
                95f
            );

            GUILayout.BeginArea(
                panel,
                GUI.skin.box
            );

            GUIStyle heading =
                new GUIStyle(GUI.skin.label);

            heading.fontStyle = FontStyle.Bold;
            heading.fontSize = 17;

            GUILayout.Label(
                "RECOVERING",
                heading
            );

            GUILayout.Label(
                $"Combat available in " +
                $"{CooldownRemaining:0.0}s"
            );

            GUILayout.Label(
                $"Distance lost: " +
                $"+{LastAppliedPenalty:0.##}"
            );

            Rect bar =
                GUILayoutUtility.GetRect(
                    10f,
                    10f,
                    GUILayout.ExpandWidth(true)
                );

            Color previousColour = GUI.color;

            GUI.color = Color.gray;

            GUI.DrawTexture(
                bar,
                Texture2D.whiteTexture
            );

            Rect fill = bar;

            fill.width *= Mathf.Clamp01(
                CooldownRemaining /
                Mathf.Max(0.01f, cooldownDuration)
            );

            GUI.color =
                new Color(0.9f, 0.65f, 0.2f);

            GUI.DrawTexture(
                fill,
                Texture2D.whiteTexture
            );

            GUI.color = previousColour;

            GUILayout.EndArea();
        }

        private void OnValidate()
        {
            combatFailurePenalty =
                Mathf.Max(0f, combatFailurePenalty);

            apprehensionFailurePenalty =
                Mathf.Max(0f,
                    apprehensionFailurePenalty);

            cooldownDuration =
                Mathf.Max(0f, cooldownDuration);
        }
    }
}
