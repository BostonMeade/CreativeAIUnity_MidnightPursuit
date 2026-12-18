
using System;
using UnityEngine;
using MidnightPursuit.Core;
using MidnightPursuit.Combat;

namespace MidnightPursuit.Difficulty
{
    public class CombatDifficultyController : MonoBehaviour
    {
        [Header("References")]

        [SerializeField]
        private GameManager gameManager;

        [SerializeField]
        private CriminalExhaustionController exhaustion;

        [SerializeField]
        private CombatQTEController combat;

        [SerializeField]
        private ApprehensionController apprehension;

        [Header("Maximum Exhaustion - Combat")]

        [SerializeField, Min(1)]
        private int finalRequiredSuccesses = 5;

        [SerializeField, Min(0.001f)]
        private float finalEarlyTolerance = 0.45f;

        [SerializeField, Min(0.001f)]
        private float finalLateTolerance = 0.45f;

        [Header("Maximum Exhaustion - Apprehension")]

        [SerializeField, Range(0.01f, 100f)]
        private float finalProgressPerPress = 10f;

        [SerializeField, Min(0f)]
        private float finalDecayPerSecond = 2f;

        [Header("Development")]

        [SerializeField]
        private bool showDebugOverlay = true;

        private bool initialised;

        public GameManager GameManager =>
            gameManager;

        public CriminalExhaustionController Exhaustion =>
            exhaustion;

        public CombatQTEController Combat =>
            combat;

        public ApprehensionController Apprehension =>
            apprehension;

        public int FinalRequiredSuccesses =>
            finalRequiredSuccesses;

        public float FinalEarlyTolerance =>
            finalEarlyTolerance;

        public float FinalLateTolerance =>
            finalLateTolerance;

        public float FinalProgressPerPress =>
            finalProgressPerPress;

        public float FinalDecayPerSecond =>
            finalDecayPerSecond;

        public bool ShowDebugOverlay =>
            showDebugOverlay;

        public bool IsInitialised =>
            initialised;

        public CombatDifficultySnapshot CurrentSnapshot
        {
            get;
            private set;
        }

        public CombatDifficultySnapshot LastSnapshot
        {
            get;
            private set;
        }

        public bool HasActiveSnapshot =>
            CurrentSnapshot != null;

        public int TotalSnapshotsCaptured
        {
            get;
            private set;
        }

        public event Action<CombatDifficultySnapshot>
            OnDifficultyCaptured;

        public event Action OnDifficultyReleased;

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged +=
                    HandleStateChanged;
            }
        }

        private void Start()
        {
            if (!HasValidReferences())
            {
                Debug.LogError(
                    "[CombatDifficulty] Invalid references.",
                    this
                );

                enabled = false;
                return;
            }

            initialised = true;

            Debug.Log(
                "[CombatDifficulty] Initialised.",
                this
            );

            if (gameManager.CurrentState ==
                GameState.Combat)
            {
                CaptureDifficulty();
            }
        }

        private bool HasValidReferences()
        {
            return gameManager != null &&
                   exhaustion != null &&
                   combat != null &&
                   apprehension != null &&
                   exhaustion.GameManager ==
                       gameManager &&
                   combat.GameManager ==
                       gameManager &&
                   apprehension.GameManager ==
                       gameManager;
        }

        public CombatDifficultySnapshot
            CalculateDifficulty(float exhaustionLevel)
        {
            return CombatDifficultyRules.Calculate(
                exhaustionLevel,
                combat.ChallengeCount,
                combat.ChallengeInterval,
                combat.RequiredSuccesses,
                finalRequiredSuccesses,
                combat.EarlyTolerance,
                finalEarlyTolerance,
                combat.LateTolerance,
                finalLateTolerance,
                apprehension.ProgressPerPress,
                finalProgressPerPress,
                apprehension.DecayPerSecond,
                finalDecayPerSecond
            );
        }

        private float ReadExhaustion()
        {
            // Use the existing normalised exhaustion
            // property from CriminalExhaustionController.
            return Mathf.Clamp01(
                exhaustion.NormalisedExhaustion
            );
        }

        private void CaptureDifficulty()
        {
            if (!initialised ||
                CurrentSnapshot != null)
            {
                return;
            }

            CurrentSnapshot = CalculateDifficulty(
                ReadExhaustion()
            );

            LastSnapshot = CurrentSnapshot;

            TotalSnapshotsCaptured++;

            Debug.Log(
                "[CombatDifficulty] Captured: " +
                $"{CurrentSnapshot.Exhaustion:P0} exhaustion. " +
                $"Required successes: " +
                $"{CurrentSnapshot.RequiredSuccesses}. " +
                $"Input window: " +
                $"{CurrentSnapshot.TotalInputWindow:0.000}s. " +
                $"Progress per press: " +
                $"{CurrentSnapshot.ProgressPerPress:0.0}%. " +
                $"Decay: " +
                $"{CurrentSnapshot.DecayPerSecond:0.0}%/s.",
                this
            );

            OnDifficultyCaptured?.Invoke(
                CurrentSnapshot
            );
        }

        private void ReleaseDifficulty()
        {
            if (CurrentSnapshot == null)
                return;

            CurrentSnapshot = null;

            OnDifficultyReleased?.Invoke();

            Debug.Log(
                "[CombatDifficulty] Snapshot released.",
                this
            );
        }

        private void HandleStateChanged(
            GameState previous,
            GameState next)
        {
            if (!initialised)
                return;

            if (next == GameState.Combat)
            {
                CaptureDifficulty();
                return;
            }

            if (next == GameState.Apprehension)
            {
                // Preserve the existing snapshot.
                return;
            }

            ReleaseDifficulty();
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged -=
                    HandleStateChanged;
            }

            ReleaseDifficulty();
        }

        private void OnGUI()
        {
            if (!Application.isPlaying ||
                !initialised ||
                !showDebugOverlay ||
                gameManager.IsPaused ||
                CurrentSnapshot == null)
            {
                return;
            }

            GameState state =
                gameManager.CurrentState;

            if (state != GameState.Combat &&
                state != GameState.Apprehension)
            {
                return;
            }

            float width = 290f;

            Rect panel = new Rect(
                15f,
                Screen.height - 200f,
                width,
                185f
            );

            GUILayout.BeginArea(
                panel,
                GUI.skin.box
            );

            GUIStyle heading =
                new GUIStyle(GUI.skin.label);

            heading.fontSize = 16;
            heading.fontStyle = FontStyle.Bold;

            GUILayout.Label(
                "ENCOUNTER DIFFICULTY",
                heading
            );

            GUILayout.Label(
                $"Exhaustion: " +
                $"{CurrentSnapshot.Exhaustion:P0}"
            );

            GUILayout.Label(
                $"Required successes: " +
                $"{CurrentSnapshot.RequiredSuccesses}" +
                $"/{combat.ChallengeCount}"
            );

            GUILayout.Label(
                $"Early tolerance: " +
                $"{CurrentSnapshot.EarlyTolerance:0.000}s"
            );

            GUILayout.Label(
                $"Late tolerance: " +
                $"{CurrentSnapshot.LateTolerance:0.000}s"
            );

            GUILayout.Label(
                $"Progress per press: " +
                $"{CurrentSnapshot.ProgressPerPress:0.0}%"
            );

            GUILayout.Label(
                $"Decay per second: " +
                $"{CurrentSnapshot.DecayPerSecond:0.0}%"
            );

            GUILayout.Label(
                "Difficulty locked for encounter"
            );

            GUILayout.EndArea();
        }

        private void OnValidate()
        {
            finalRequiredSuccesses =
                Mathf.Max(1, finalRequiredSuccesses);

            finalEarlyTolerance =
                Mathf.Max(0.001f, finalEarlyTolerance);

            finalLateTolerance =
                Mathf.Max(0.001f, finalLateTolerance);

            finalProgressPerPress = Mathf.Clamp(
                finalProgressPerPress,
                0.01f,
                100f
            );

            finalDecayPerSecond =
                Mathf.Max(0f, finalDecayPerSecond);
        }
    }
}
