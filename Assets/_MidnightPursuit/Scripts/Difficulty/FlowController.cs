
using System;
using System.Collections.Generic;
using UnityEngine;
using MidnightPursuit.Core;
using MidnightPursuit.Combat;
using MidnightPursuit.Environment;
using MidnightPursuit.Pursuit;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Difficulty
{
    [DefaultExecutionOrder(-90)]
    public class FlowController : MonoBehaviour
    {
        [Header("References")]

        [SerializeField]
        private GameManager gameManager;

        [SerializeField]
        private WorldMovementController worldMovement;

        [SerializeField]
        private CriminalExhaustionController exhaustion;

        [SerializeField]
        private CriminalAttackController criminalAttacks;

        [SerializeField]
        private EncounterRecoveryController recovery;

        [Header("Flow Settings")]

        [SerializeField, Min(0f)]
        private float bonusPerSuccess = 0.05f;

        [SerializeField, Min(0f)]
        private float maximumBonus = 0.5f;

        [SerializeField, Min(0f)]
        private float transitionDuration = 0.3f;

        [Header("Development")]

        [SerializeField]
        private bool showDebugOverlay = true;

        private FlowRules rules;

        private bool initialised;

        private readonly HashSet<ThrownObjectQTE>
            trackedObjects =
                new HashSet<ThrownObjectQTE>();

        public GameManager GameManager =>
            gameManager;

        public WorldMovementController WorldMovement =>
            worldMovement;

        public CriminalExhaustionController Exhaustion =>
            exhaustion;

        public CriminalAttackController CriminalAttacks =>
            criminalAttacks;

        public EncounterRecoveryController Recovery =>
            recovery;

        public float BonusPerSuccess =>
            bonusPerSuccess;

        public float MaximumBonus =>
            maximumBonus;

        public float TransitionDuration =>
            transitionDuration;

        public bool ShowDebugOverlay =>
            showDebugOverlay;

        public bool IsInitialised =>
            initialised;

        public int CurrentStreak =>
            rules != null
                ? rules.CurrentStreak
                : 0;

        public int HighestStreak =>
            rules != null
                ? rules.HighestStreak
                : 0;

        public int TotalSuccesses =>
            rules != null
                ? rules.TotalSuccesses
                : 0;

        public int TotalFlowBreaks =>
            rules != null
                ? rules.TotalFlowBreaks
                : 0;

        public float TargetBonus =>
            rules != null
                ? rules.TargetBonus
                : 0f;

        public float TargetMultiplier =>
            rules != null
                ? rules.TargetMultiplier
                : 1f;

        public float CurrentMultiplier =>
            rules != null
                ? rules.CurrentMultiplier
                : 1f;

        public bool IsAtMaximumFlow =>
            rules != null &&
            rules.IsAtMaximumFlow;

        public event Action<int> OnStreakChanged;

        public event Action OnFlowBroken;

        public event Action OnMaximumFlowReached;

        private void OnEnable()
        {
            QTEObstacle.OnObstacleResolved +=
                HandleObstacleResolved;

            if (criminalAttacks != null)
            {
                criminalAttacks.OnAttackThrown +=
                    HandleAttackThrown;
            }

            if (recovery != null)
            {
                recovery.OnRecoveryCompleted +=
                    HandleEncounterRecovery;
            }

            if (gameManager != null)
            {
                gameManager.OnStateChanged +=
                    HandleStateChanged;
            }

            if (initialised &&
                worldMovement != null)
            {
                worldMovement.SetFlowMultiplier(
                    CurrentMultiplier
                );
            }
        }

        private void Start()
        {
            if (!HasValidReferences())
            {
                Debug.LogError(
                    "[Flow] Invalid references.",
                    this
                );

                enabled = false;
                return;
            }

            rules = new FlowRules(
                bonusPerSuccess,
                maximumBonus,
                transitionDuration
            );

            initialised = true;

            worldMovement.SetFlowMultiplier(1f);

            Debug.Log(
                "[Flow] Initialised. " +
                $"Bonus per success: " +
                $"{bonusPerSuccess * 100f:0.#}%. " +
                $"Maximum: " +
                $"{maximumBonus * 100f:0.#}%."
            );
        }

        private bool HasValidReferences()
        {
            return gameManager != null &&
                   worldMovement != null &&
                   exhaustion != null &&
                   criminalAttacks != null &&
                   recovery != null &&
                   gameManager.WorldMovement ==
                       worldMovement &&
                   exhaustion.GameManager ==
                       gameManager &&
                   exhaustion.WorldMovement ==
                       worldMovement &&
                   criminalAttacks.GameManager ==
                       gameManager &&
                   criminalAttacks.WorldMovement ==
                       worldMovement &&
                   recovery.GameManager ==
                       gameManager;
        }

        private void Update()
        {
            if (!initialised)
                return;

            trackedObjects.RemoveWhere(
                item => item == null
            );

            if (gameManager.IsPaused ||
                gameManager.IsGameOver ||
                gameManager.CurrentState !=
                    GameState.Running)
            {
                return;
            }

            rules.Tick(
                Time.deltaTime,
                true,
                false
            );

            worldMovement.SetFlowMultiplier(
                rules.CurrentMultiplier
            );
        }

        private bool CanProcessResult()
        {
            return initialised &&
                   isActiveAndEnabled &&
                   !gameManager.IsPaused &&
                   !gameManager.IsGameOver &&
                   gameManager.CurrentState ==
                       GameState.Running;
        }

        private void HandleObstacleResolved(
            QTEObstacle obstacle,
            QTEResult result)
        {
            if (obstacle == null ||
                !CanProcessResult())
            {
                return;
            }

            ProcessResult(result);
        }

        private void HandleAttackThrown(
            ThrownObjectQTE item)
        {
            if (!initialised ||
                item == null)
            {
                return;
            }

            if (trackedObjects.Add(item))
            {
                item.OnResolved +=
                    HandleThrownObjectResolved;
            }
        }

        private void HandleThrownObjectResolved(
            ThrownObjectQTE item,
            QTEResult result)
        {
            if (item != null)
            {
                item.OnResolved -=
                    HandleThrownObjectResolved;

                trackedObjects.Remove(item);
            }

            if (!CanProcessResult())
                return;

            ProcessResult(result);
        }

        private void ProcessResult(
            QTEResult result)
        {
            if (!CanProcessResult())
                return;

            int previousStreak =
                rules.CurrentStreak;

            bool wasAtMaximum =
                rules.IsAtMaximumFlow;

            if (!rules.RegisterResult(result))
                return;

            OnStreakChanged?.Invoke(
                rules.CurrentStreak
            );

            if (rules.CurrentStreak == 0 &&
                previousStreak > 0)
            {
                Debug.Log(
                    $"[Flow] Broken at " +
                    $"{previousStreak} successes."
                );

                OnFlowBroken?.Invoke();
            }
            else
            {
                Debug.Log(
                    $"[Flow] Streak: {CurrentStreak}. " +
                    $"Target bonus: " +
                    $"{TargetBonus * 100f:0.#}%."
                );
            }

            if (!wasAtMaximum &&
                rules.IsAtMaximumFlow)
            {
                OnMaximumFlowReached?.Invoke();
            }
        }

        private void HandleEncounterRecovery(
            EncounterFailureType failureType,
            float previousDistance,
            float newDistance)
        {
            BreakFlow();
        }

        private void BreakFlow()
        {
            if (!initialised)
                return;

            if (!rules.BreakFlow())
                return;

            OnStreakChanged?.Invoke(0);

            OnFlowBroken?.Invoke();

            Debug.Log(
                "[Flow] Streak reset."
            );
        }

        private void HandleStateChanged(
            GameState previous,
            GameState next)
        {
            if (next != GameState.Running)
            {
                ClearTrackedObjects();
            }
        }

        private void ClearTrackedObjects()
        {
            foreach (ThrownObjectQTE item
                     in trackedObjects)
            {
                if (item != null)
                {
                    item.OnResolved -=
                        HandleThrownObjectResolved;
                }
            }

            trackedObjects.Clear();
        }

        private void OnDisable()
        {
            QTEObstacle.OnObstacleResolved -=
                HandleObstacleResolved;

            if (criminalAttacks != null)
            {
                criminalAttacks.OnAttackThrown -=
                    HandleAttackThrown;
            }

            if (recovery != null)
            {
                recovery.OnRecoveryCompleted -=
                    HandleEncounterRecovery;
            }

            if (gameManager != null)
            {
                gameManager.OnStateChanged -=
                    HandleStateChanged;
            }

            ClearTrackedObjects();

            if (worldMovement != null)
            {
                worldMovement.SetFlowMultiplier(1f);
            }
        }

        [ContextMenu("Testing/Simulate Successful QTE")]
        private void TestSuccess()
        {
            if (Application.isPlaying)
            {
                ProcessResult(QTEResult.Success);
            }
        }

        [ContextMenu("Testing/Simulate Incorrect QTE")]
        private void TestWrongInput()
        {
            if (Application.isPlaying)
            {
                ProcessResult(QTEResult.WrongInput);
            }
        }

        [ContextMenu("Testing/Simulate Missed QTE")]
        private void TestMissed()
        {
            if (Application.isPlaying)
            {
                ProcessResult(QTEResult.Missed);
            }
        }

        [ContextMenu("Testing/Build Maximum Flow")]
        private void TestMaximumFlow()
        {
            if (!Application.isPlaying ||
                !CanProcessResult() ||
                bonusPerSuccess <= 0f)
            {
                return;
            }

            int required = Mathf.CeilToInt(
                maximumBonus / bonusPerSuccess
            );

            int remaining = Mathf.Clamp(
                required - CurrentStreak,
                0,
                1000
            );

            for (int i = 0; i < remaining; i++)
            {
                ProcessResult(QTEResult.Success);
            }
        }

        [ContextMenu("Testing/Break Flow")]
        private void TestBreakFlow()
        {
            if (Application.isPlaying &&
                CanProcessResult())
            {
                BreakFlow();
            }
        }

        [ContextMenu("Testing/Reset Flow Statistics")]
        private void TestReset()
        {
            if (!Application.isPlaying ||
                !initialised)
            {
                return;
            }

            rules.Reset();

            worldMovement.SetFlowMultiplier(1f);

            OnStreakChanged?.Invoke(0);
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

            float width = 270f;

            Rect panel = new Rect(
                Screen.width - width - 15f,
                Screen.height - 165f,
                width,
                150f
            );

            GUILayout.BeginArea(
                panel,
                GUI.skin.box
            );

            GUIStyle heading =
                new GUIStyle(GUI.skin.label);

            heading.fontSize = 18;
            heading.fontStyle = FontStyle.Bold;

            GUILayout.Label(
                $"FLOW — {CurrentStreak}x",
                heading
            );

            GUILayout.Label(
                $"Target bonus: " +
                $"+{TargetBonus * 100f:0.#}%"
            );

            GUILayout.Label(
                $"Applied bonus: " +
                $"+{(CurrentMultiplier - 1f) * 100f:0.#}%"
            );

            GUILayout.Label(
                $"World speed: " +
                $"{worldMovement.CurrentSpeed:0.00}"
            );

            GUILayout.Label(
                $"Highest streak: {HighestStreak}"
            );

            Rect bar =
                GUILayoutUtility.GetRect(
                    10f,
                    12f,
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
                TargetBonus /
                Mathf.Max(0.01f, maximumBonus)
            );

            GUI.color = new Color(
                0.9f,
                0.65f,
                0.2f
            );

            GUI.DrawTexture(
                fill,
                Texture2D.whiteTexture
            );

            GUI.color = previousColour;

            GUILayout.EndArea();
        }

        private void OnValidate()
        {
            bonusPerSuccess =
                Mathf.Max(0f, bonusPerSuccess);

            maximumBonus =
                Mathf.Max(0f, maximumBonus);

            transitionDuration =
                Mathf.Max(0f, transitionDuration);
        }
    }
}
