
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using MidnightPursuit.Core;
using MidnightPursuit.Difficulty;

namespace MidnightPursuit.Combat
{
    public class ApprehensionController :
        MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private GameManager gameManager;

        [SerializeField]
        private InputManager inputManager;

        [SerializeField]
        private CombatEncounterController encounter;

        [SerializeField]
        private ApprehensionReactionController reactions;

        [SerializeField]
        private CombatDifficultyController difficultyController;

        [Header("Apprehension Settings")]
        [SerializeField, Min(0.01f)]
        private float apprehensionDuration = 6f;

        [SerializeField, Min(0.01f)]
        private float progressPerPress = 6f;

        [SerializeField, Min(0f)]
        private float decayPerSecond = 5f;


        public CombatDifficultyController DifficultyController =>
            difficultyController;

        private CombatDifficultySnapshot encounterDifficulty;

        public float EffectiveProgressPerPress =>
            encounterDifficulty != null
                ? encounterDifficulty.ProgressPerPress
                : progressPerPress;

        public float EffectiveDecayPerSecond =>
            encounterDifficulty != null
                ? encounterDifficulty.DecayPerSecond
                : decayPerSecond;


        [SerializeField]
        private EncounterRecoveryController recoveryController;
        public EncounterRecoveryController RecoveryController =>
    recoveryController;

        [Header("Presentation")]
        [SerializeField]
        private bool showOverlay = true;

        [SerializeField, Min(0f)]
        private float failureDisplayDuration = 1.5f;

        private ApprehensionProgress attempt;

        private bool initialised;
        private bool attemptedThisState;
        private bool waitingForRelease;

        private float lastClockTime;
        private float failureDisplayRemaining;

        public bool IsAttemptActive
        {
            get;
            private set;
        }

        public float Progress =>
            attempt != null
                ? attempt.Progress
                : 0f;

        public float NormalisedProgress =>
            Progress / 100f;

        public float TimeRemaining =>
            attempt != null
                ? attempt.TimeRemaining
                : apprehensionDuration;

        public int PressCount =>
            attempt != null
                ? attempt.PressCount
                : 0;

        public ApprehensionOutcome LastOutcome
        {
            get;
            private set;
        }

        public GameManager GameManager =>
            gameManager;

        public InputManager InputManager =>
            inputManager;

        public CombatEncounterController Encounter =>
            encounter;

        public ApprehensionReactionController Reactions =>
            reactions;

        public float ApprehensionDuration =>
            apprehensionDuration;

        public float ProgressPerPress =>
            progressPerPress;

        public float DecayPerSecond =>
            decayPerSecond;

        public bool ShowOverlay =>
            showOverlay;

        public event Action OnAttemptStarted;

        public event Action<float> OnProgressChanged;

        public event Action<ApprehensionOutcome>
            OnAttemptCompleted;

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged +=
                    HandleStateChanged;
            }

            if (inputManager != null)
            {
                inputManager.OnApprehendPressed +=
                    HandleApprehendPressed;
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged -=
                    HandleStateChanged;
            }

            if (inputManager != null)
            {
                inputManager.OnApprehendPressed -=
                    HandleApprehendPressed;
            }

            CancelAttempt();
        }

        private void Start()
        {
            if (!HasValidReferences())
            {
                Debug.LogError(
                    "[Apprehension] Invalid references.",
                    this
                );

                enabled = false;
                return;
            }

            initialised = true;
        }


        private bool HasValidReferences()
        {
            return gameManager != null &&
                   inputManager != null &&
                   encounter != null &&
                   reactions != null &&
                   recoveryController != null &&
                   encounter.GameManager == gameManager &&
                   reactions.GameManager == gameManager &&
                   recoveryController.GameManager == gameManager &&
                   reactions.PlayerVisual != null &&
                   reactions.CriminalVisual != null;
        }


        private void Update()
        {
            if (!initialised ||
                gameManager.IsPaused)
            {
                return;
            }

            if (failureDisplayRemaining > 0f)
            {
                failureDisplayRemaining -=
                    Time.deltaTime;
            }

            if (gameManager.CurrentState !=
                GameState.Apprehension)
            {
                return;
            }

            if (!IsAttemptActive)
            {
                if (!attemptedThisState)
                {
                    BeginAttempt();
                }

                return;
            }

            // A held key must be released before
            // another physical press can be accepted.
            if (waitingForRelease &&
                !IsSpaceHeld())
            {
                waitingForRelease = false;
            }

            AdvanceClock();
        }

        public bool BeginAttempt()
        {
            if (!initialised ||
                IsAttemptActive ||
                attemptedThisState ||
                gameManager.IsPaused ||
                gameManager.CurrentState !=
                    GameState.Apprehension)
            {
                return false;
            }

            if (difficultyController == null ||
                difficultyController.CurrentSnapshot == null)
            {
                Debug.LogError(
                    "[Apprehension] Encounter difficulty unavailable.",
                    this
                );

                return false;
            }

            encounterDifficulty =
                difficultyController.CurrentSnapshot;

            if (!reactions.BeginStruggle())
            {
                Debug.LogError(
                    "[Apprehension] Could not initialise " +
                    "character struggle.",
                    this
                );

                attemptedThisState = true;
                return false;
            }

            attempt = new ApprehensionProgress(
    apprehensionDuration,
    EffectiveProgressPerPress,
    EffectiveDecayPerSecond
);

            LastOutcome = null;

            failureDisplayRemaining = 0f;

            attemptedThisState = true;
            IsAttemptActive = true;

            // Do not count a key held before
            // the apprehension sequence began.
            waitingForRelease = IsSpaceHeld();

            lastClockTime = Time.time;

            Debug.Log(
                "[Apprehension] Attempt started."
            );

            OnAttemptStarted?.Invoke();
            OnProgressChanged?.Invoke(0f);

            return true;
        }

        private static bool IsSpaceHeld()
        {
            return Keyboard.current != null &&
                   Keyboard.current.spaceKey.isPressed;
        }

        private void AdvanceClock()
        {
            if (!IsAttemptActive ||
                attempt == null)
            {
                return;
            }

            float now = Time.time;

            float deltaTime = Mathf.Max(
                0f,
                now - lastClockTime
            );

            lastClockTime = now;

            float previousProgress =
                attempt.Progress;

            attempt.Tick(deltaTime);

            reactions.SetProgress(
                attempt.NormalisedProgress
            );

            if (!Mathf.Approximately(
                    previousProgress,
                    attempt.Progress))
            {
                OnProgressChanged?.Invoke(
                    attempt.Progress
                );
            }

            if (attempt.IsFinished)
            {
                FinishAttempt();
            }
        }

        private void HandleApprehendPressed()
        {
            if (!initialised ||
                !IsAttemptActive ||
                attempt == null ||
                gameManager.IsPaused ||
                gameManager.IsGameOver ||
                gameManager.CurrentState !=
                    GameState.Apprehension)
            {
                return;
            }

            // Check the deadline before accepting
            // the input.
            AdvanceClock();

            if (!IsAttemptActive)
                return;

            if (waitingForRelease)
                return;

            // This version targets the existing
            // keyboard Space binding.
            if (!IsSpaceHeld())
                return;

            waitingForRelease = true;

            if (!attempt.RegisterPress())
                return;

            reactions.SetProgress(
                attempt.NormalisedProgress
            );

            reactions.PlayPressPulse();

            OnProgressChanged?.Invoke(
                attempt.Progress
            );

            Debug.Log(
                $"[Apprehension] Press {PressCount}: " +
                $"{Progress:0.0}%"
            );

            if (attempt.IsSuccessful)
            {
                FinishAttempt();
            }
        }

        private void FinishAttempt()
        {
            if (!IsAttemptActive ||
                attempt == null ||
                !attempt.IsFinished)
            {
                return;
            }

            IsAttemptActive = false;

            ApprehensionOutcome outcome =
                new ApprehensionOutcome(
                    attempt.IsSuccessful,
                    attempt.Progress,
                    attempt.PressCount,
                    attempt.ElapsedTime,
                    attempt.TimeRemaining
                );

            LastOutcome = outcome;

            Debug.Log(
                $"[Apprehension] Completed. " +
                $"Success: {outcome.WasSuccessful}, " +
                $"Progress: {outcome.FinalProgress:0.0}%, " +
                $"Presses: {outcome.TotalPresses}, " +
                $"Duration: {outcome.Duration:0.00}s"
            );

            if (outcome.WasSuccessful)
            {
                reactions.SetRestrainedPose();

                if (!gameManager.TryChangeState(
                        GameState.Victory))
                {
                    Debug.LogError(
                        "[Apprehension] Victory " +
                        "transition failed.",
                        this
                    );
                }
            }

            else
            {
                reactions.ResetPose();

                failureDisplayRemaining =
                    failureDisplayDuration;

                if (!recoveryController
                        .RecoverFromApprehensionFailure())
                {
                    Debug.LogError(
                        "[Apprehension] Failure recovery unsuccessful.",
                        this
                    );
                }
            }


            OnAttemptCompleted?.Invoke(outcome);
        }

        public void CancelAttempt()
        {
            IsAttemptActive = false;
            waitingForRelease = false;

            if (reactions != null)
            {
                reactions.ResetPose();
            }
        }

        private void HandleStateChanged(
            GameState previous,
            GameState next)
        {

            if (next == GameState.Apprehension &&
                previous != GameState.Apprehension)
            {
                attemptedThisState = false;

                attempt = null;
                LastOutcome = null;
                encounterDifficulty = null;

                failureDisplayRemaining = 0f;
            }

            if (previous == GameState.Apprehension &&
                next != GameState.Apprehension)
            {
                IsAttemptActive = false;
                waitingForRelease = false;

                if (next != GameState.Victory)
                {
                    CancelAttempt();
                }
            }

            if (next == GameState.Defeat ||
                next == GameState.Victory)
            {
                failureDisplayRemaining = 0f;
            }
        }

        private void OnGUI()
        {
            if (!Application.isPlaying ||
                !initialised ||
                !showOverlay ||
                gameManager.IsPaused)
            {
                return;
            }

            switch (gameManager.CurrentState)
            {
                case GameState.Apprehension:
                    DrawApprehensionOverlay();
                    break;

                case GameState.Victory:
                    DrawVictoryOverlay();
                    break;

                case GameState.Running:
                    if (failureDisplayRemaining > 0f &&
                        LastOutcome != null &&
                        !LastOutcome.WasSuccessful)
                    {
                        DrawFailureOverlay();
                    }
                    break;
            }
        }

        private void DrawApprehensionOverlay()
        {
            float width = Mathf.Min(
                480f,
                Screen.width - 30f
            );

            Rect panel = new Rect(
                (Screen.width - width) * 0.5f,
                20f,
                width,
                235f
            );

            GUILayout.BeginArea(panel, GUI.skin.box);

            GUILayout.Label(
                "APPREHEND THE CRIMINAL",
                CreateHeading(22)
            );

            if (!IsAttemptActive)
            {
                GUILayout.Label(
                    "Preparing restraint..."
                );

                GUILayout.EndArea();
                return;
            }

            GUILayout.Label(
                $"{TimeRemaining:0.0}s",
                CreateHeading(30)
            );

            DrawBar(
                TimeRemaining /
                apprehensionDuration,
                new Color(0.9f, 0.7f, 0.2f),
                8f
            );

            GUILayout.Space(8f);

            GUILayout.Label(
                "[ SPACE ]",
                CreateHeading(30)
            );

            GUILayout.Label(
                waitingForRelease
                    ? "RELEASE AND PRESS AGAIN"
                    : "PRESS REPEATEDLY",
                CreateHeading(15)
            );

            GUILayout.Space(8f);

            DrawBar(
                NormalisedProgress,
                new Color(0.2f, 0.7f, 0.4f),
                22f
            );

            GUILayout.Label(
                $"Progress: {Progress:0.0}%    " +
                $"Presses: {PressCount}",
                CreateHeading(15)
            );

            GUILayout.EndArea();
        }

        private void DrawVictoryOverlay()
        {
            DrawRectangle(
                new Rect(
                    0f, 0f,
                    Screen.width,
                    Screen.height
                ),
                new Color(0f, 0f, 0f, 0.65f)
            );

            float width = Mathf.Min(
                440f,
                Screen.width - 30f
            );

            float height = 300f;

            GUILayout.BeginArea(
                new Rect(
                    (Screen.width - width) * 0.5f,
                    (Screen.height - height) * 0.5f,
                    width,
                    height
                ),
                GUI.skin.box
            );

            GUILayout.Space(10f);

            GUIStyle victoryHeading =
                CreateHeading(34);

            victoryHeading.normal.textColor =
                new Color(0.45f, 1f, 0.6f);

            GUILayout.Label(
                "VICTORY",
                victoryHeading
            );

            GUILayout.Label(
                "CRIMINAL APPREHENDED",
                CreateHeading(20)
            );

            GUILayout.Space(12f);

            TimeSpan pursuitTime =
                TimeSpan.FromSeconds(
                    gameManager.ElapsedPursuitTime
                );

            GUILayout.Label(
                $"Pursuit time: " +
                $"{pursuitTime.Minutes:00}:" +
                $"{pursuitTime.Seconds:00}." +
                $"{pursuitTime.Milliseconds / 100}",
                CreateHeading(18)
            );

            if (LastOutcome != null)
            {
                GUILayout.Label(
                    $"Apprehension time: " +
                    $"{LastOutcome.Duration:0.00}s",
                    CreateHeading(16)
                );

                GUILayout.Label(
                    $"Total Space presses: " +
                    $"{LastOutcome.TotalPresses}",
                    CreateHeading(16)
                );
            }

            GUILayout.FlexibleSpace();

            if (GUILayout.Button(
                    "RESTART PURSUIT",
                    GUILayout.Height(40f)))
            {
                gameManager.RestartGame();
            }

            GUILayout.Space(10f);

            GUILayout.EndArea();
        }

        private void DrawFailureOverlay()
        {
            float width = Mathf.Min(
                380f,
                Screen.width - 30f
            );

            GUILayout.BeginArea(
                new Rect(
                    (Screen.width - width) * 0.5f,
                    20f,
                    width,
                    85f
                ),
                GUI.skin.box
            );

            GUILayout.Label(
                "CRIMINAL BROKE FREE",
                CreateHeading(20)
            );

            GUILayout.Label(
                $"Final progress: " +
                $"{LastOutcome.FinalProgress:0.0}%",
                CreateHeading(15)
            );

            GUILayout.EndArea();
        }

        private static GUIStyle CreateHeading(
            int fontSize)
        {
            GUIStyle style =
                new GUIStyle(GUI.skin.label);

            style.fontSize = fontSize;
            style.fontStyle = FontStyle.Bold;
            style.alignment =
                TextAnchor.MiddleCenter;

            return style;
        }

        private static void DrawBar(
            float normalised,
            Color colour,
            float height)
        {
            Rect area = GUILayoutUtility.GetRect(
                10f,
                height,
                GUILayout.ExpandWidth(true)
            );

            DrawRectangle(
                area,
                new Color(0.2f, 0.2f, 0.2f)
            );

            Rect fill = area;

            fill.width *=
                Mathf.Clamp01(normalised);

            DrawRectangle(fill, colour);
        }

        private static void DrawRectangle(
            Rect rectangle,
            Color colour)
        {
            Color previous = GUI.color;

            GUI.color = colour;

            GUI.DrawTexture(
                rectangle,
                Texture2D.whiteTexture
            );

            GUI.color = previous;
        }

        private void OnValidate()
        {
            apprehensionDuration =
                Mathf.Max(0.01f,
                    apprehensionDuration);

            progressPerPress =
                Mathf.Clamp(
                    progressPerPress,
                    0.01f,
                    100f
                );

            decayPerSecond =
                Mathf.Max(0f, decayPerSecond);
        }
    }
}
