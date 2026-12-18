
using System;
using UnityEngine;
using MidnightPursuit.Core;
using MidnightPursuit.QTE;
using MidnightPursuit.Difficulty;

namespace MidnightPursuit.Combat
{
    public class CombatQTEController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private GameManager gameManager;

        [SerializeField]
        private CombatEncounterController encounter;

        [SerializeField]
        private QTEManager qteManager;

        [SerializeField]
        private CombatReactionController reactions;

        [Header("Combat Settings")]
        [SerializeField, Min(1f)]
        private float combatDuration = 10f;

        [SerializeField, Min(1)]
        private int challengeCount = 10;

        [SerializeField, Min(1)]
        private int requiredSuccesses = 7;

        [SerializeField, Min(1)]
        private int maximumConsecutiveDirections = 2;

        [Header("QTE Timing")]
        [SerializeField, Min(0.01f)]
        private float earlyTolerance = 0.3f;

        [SerializeField, Min(0.01f)]
        private float lateTolerance = 0.3f;

        [Header("Presentation")]
        [SerializeField]
        private bool showCombatOverlay = true;

        [SerializeField, Min(0f)]
        private float outcomeDisplayDuration = 1.5f;

        [SerializeField]
        private EncounterRecoveryController recoveryController;
        public EncounterRecoveryController RecoveryController =>
    recoveryController;
        [SerializeField]
        private CombatDifficultyController difficultyController;

        private QTEDirection[] sequence;

        private QTEResult[] results;

        private QTEChallenge ownedChallenge;

        private int ownedChallengeIndex = -1;

        private int nextChallengeIndex;

        private float sequenceStartTime;

        private float elapsed;

        private float outcomeDisplayRemaining;

        private bool initialised;

        private bool attemptedThisEncounter;

        public bool IsSequenceActive
        {
            get;
            private set;
        }

        public int SuccessfulChallenges
        {
            get;
            private set;
        }

        public int WrongInputs
        {
            get;
            private set;
        }

        public int MissedChallenges
        {
            get;
            private set;
        }

        public int FailedChallenges =>
            WrongInputs + MissedChallenges;

        public int ResolvedChallenges =>
            SuccessfulChallenges + FailedChallenges;

        public float ElapsedTime => elapsed;

        public float TimeRemaining =>
            Mathf.Max(0f, combatDuration - elapsed);

        public float NormalisedTimeRemaining =>
            Mathf.Clamp01(
                TimeRemaining /
                Mathf.Max(0.01f, combatDuration)
            );

        public int CurrentChallengeIndex =>
            ownedChallengeIndex;

        public bool IsInputWindowOpen =>
            IsSequenceActive &&
            ownedChallenge != null &&
            !ownedChallenge.IsResolved &&
            qteManager.ActiveChallenge == ownedChallenge &&
            qteManager.IsWithinActiveWindow;

        public CombatOutcome LastOutcome
        {
            get;
            private set;
        }

        public GameManager GameManager => gameManager;

        public CombatEncounterController Encounter =>
            encounter;

        public QTEManager QTEManager => qteManager;

        public CombatReactionController Reactions =>
            reactions;

        public float CombatDuration => combatDuration;

        public int ChallengeCount => challengeCount;

        public int RequiredSuccesses => requiredSuccesses;

        public int MaximumConsecutiveDirections =>
            maximumConsecutiveDirections;

        public float EarlyTolerance => earlyTolerance;

        public float LateTolerance => lateTolerance;


        public CombatDifficultyController DifficultyController =>
            difficultyController;

        private CombatDifficultySnapshot encounterDifficulty;

        public int EffectiveRequiredSuccesses =>
            encounterDifficulty != null
                ? encounterDifficulty.RequiredSuccesses
                : requiredSuccesses;

        public float EffectiveEarlyTolerance =>
            encounterDifficulty != null
                ? encounterDifficulty.EarlyTolerance
                : earlyTolerance;

        public float EffectiveLateTolerance =>
            encounterDifficulty != null
                ? encounterDifficulty.LateTolerance
                : lateTolerance;


        public float ChallengeInterval =>
            combatDuration / Mathf.Max(1, challengeCount);

        public event Action OnSequenceStarted;

        public event Action<int, QTEDirection>
            OnChallengeStarted;

        public event Action<int, QTEResult>
            OnChallengeResolved;

        public event Action<CombatOutcome>
            OnSequenceCompleted;

        private void Start()
        {
            if (!HasValidReferences() ||
                !HasValidTiming())
            {
                Debug.LogError(
                    "[CombatQTE] Invalid configuration.",
                    this
                );

                enabled = false;
                return;
            }

            initialised = true;
        }

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged +=
                    HandleStateChanged;
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged -=
                    HandleStateChanged;
            }

            CancelSequence();
        }

        private bool HasValidReferences()
        {
            return gameManager != null &&
                   encounter != null &&
                   qteManager != null &&
                   reactions != null &&
                   encounter.GameManager == gameManager &&
                   encounter.QTEManager == qteManager &&
                   reactions.GameManager == gameManager && recoveryController != null;
        }

        public bool HasValidTiming()
        {
            return combatDuration > 0f &&
                   challengeCount > 0 &&
                   requiredSuccesses > 0 &&
                   requiredSuccesses <= challengeCount &&
                   maximumConsecutiveDirections > 0 &&
                   earlyTolerance > 0f &&
                   lateTolerance > 0f &&
                   earlyTolerance <
                       ChallengeInterval * 0.5f &&
                   lateTolerance <
                       ChallengeInterval * 0.5f;
        }

        public float GetChallengeStartTime(int index)
        {
            return index * ChallengeInterval;
        }

        public float GetChallengeTargetTime(int index)
        {
            return GetChallengeStartTime(index) +
                   ChallengeInterval * 0.5f;
        }

        public QTEDirection GetDirection(int index)
        {
            if (sequence == null ||
                index < 0 ||
                index >= sequence.Length)
            {
                return QTEDirection.Up;
            }

            return sequence[index];
        }

        public QTEResult GetResult(int index)
        {
            if (results == null ||
                index < 0 ||
                index >= results.Length)
            {
                return QTEResult.Pending;
            }

            return results[index];
        }

        private void Update()
        {
            if (!initialised ||
                gameManager.IsPaused)
            {
                return;
            }

            if (outcomeDisplayRemaining > 0f)
            {
                outcomeDisplayRemaining -= Time.deltaTime;
            }

            if (gameManager.CurrentState != GameState.Combat)
                return;

            if (!IsSequenceActive)
            {
                if (!attemptedThisEncounter &&
                    encounter.IsCombatReady)
                {
                    BeginSequence();
                }

                return;
            }

            elapsed = Mathf.Clamp(
                Time.time - sequenceStartTime,
                0f,
                combatDuration
            );

            UpdateChallengeScheduling();

            if (elapsed >= combatDuration)
            {
                FinishSequence();
            }
        }

        public bool BeginSequence()
        {
            if (!initialised ||
                IsSequenceActive ||
                attemptedThisEncounter ||
                gameManager.IsPaused ||
                gameManager.CurrentState != GameState.Combat ||
                !encounter.IsCombatReady ||
                qteManager.HasActiveChallenge)
            {
                return false;
            }

            if (difficultyController == null ||
                difficultyController.CurrentSnapshot == null)
            {
                Debug.LogError(
                    "[CombatQTE] Encounter difficulty unavailable.",
                    this
                );

                return false;
            }

            encounterDifficulty =
                difficultyController.CurrentSnapshot;

            if (!reactions.CacheCombatPose())
            {
                Debug.LogError(
                    "[CombatQTE] Could not cache combat pose.",
                    this
                );

                attemptedThisEncounter = true;
                return false;
            }

            sequence = CombatSequenceGenerator.Generate(
                challengeCount,
                maximumConsecutiveDirections
            );

            results = new QTEResult[challengeCount];

            for (int i = 0; i < results.Length; i++)
            {
                results[i] = QTEResult.Pending;
            }

            SuccessfulChallenges = 0;
            WrongInputs = 0;
            MissedChallenges = 0;

            nextChallengeIndex = 0;
            ownedChallengeIndex = -1;

            ownedChallenge = null;

            elapsed = 0f;
            sequenceStartTime = Time.time;

            LastOutcome = null;
            outcomeDisplayRemaining = 0f;

            attemptedThisEncounter = true;
            IsSequenceActive = true;

            Debug.Log(
                "[CombatQTE] Sequence started."
            );

            OnSequenceStarted?.Invoke();

            UpdateChallengeScheduling();

            return true;
        }

        private void UpdateChallengeScheduling()
        {
            if (!IsSequenceActive)
                return;

            // Resolve an expired challenge before starting
            // another, even if script update order varies.
            if (ownedChallenge != null)
            {
                ownedChallenge.Tick(Time.time);
            }

            while (IsSequenceActive &&
                   nextChallengeIndex < challengeCount &&
                   ownedChallenge == null)
            {
                int index = nextChallengeIndex;

                float slotStart =
                    GetChallengeStartTime(index);

                if (elapsed < slotStart)
                    return;

                float targetTime =
                    GetChallengeTargetTime(index);

                float windowEnd =
                    targetTime + EffectiveLateTolerance;

                // Handle frame skips without extending
                // the overall ten-second sequence.
                if (elapsed > windowEnd)
                {
                    nextChallengeIndex++;

                    RecordResult(
                        index,
                        QTEResult.Missed
                    );

                    continue;
                }

                if (qteManager.HasActiveChallenge)
                    return;

                float leadTime =
                    targetTime - elapsed;

                // StartQTE expects a future target.
                // If a frame has already crossed the target,
                // create the remaining portion of the window.
                float adjustedEarly = EffectiveEarlyTolerance;
                float adjustedLate = EffectiveLateTolerance;

                if (leadTime < 0f)
                {
                    adjustedLate =
                        Mathf.Max(
                            0f,
                            windowEnd - elapsed
                        );

                    leadTime = 0f;
                }

                qteManager.StartQTE(
                    sequence[index],
                    leadTime,
                    adjustedEarly,
                    adjustedLate
                );

                QTEChallenge challenge =
                    qteManager.ActiveChallenge;

                if (challenge == null)
                    return;

                ownedChallenge = challenge;
                ownedChallengeIndex = index;

                nextChallengeIndex++;

                ownedChallenge.OnResolved +=
                    HandleChallengeResolved;

                Debug.Log(
                    $"[CombatQTE] Challenge " +
                    $"{index + 1}/{challengeCount}: " +
                    $"{sequence[index]}"
                );

                OnChallengeStarted?.Invoke(
                    index,
                    sequence[index]
                );

                return;
            }
        }

        private void HandleChallengeResolved(
            QTEChallenge challenge,
            QTEResult result)
        {
            if (challenge != ownedChallenge)
                return;

            int index = ownedChallengeIndex;

            challenge.OnResolved -=
                HandleChallengeResolved;

            ownedChallenge = null;
            ownedChallengeIndex = -1;

            if (!IsSequenceActive)
                return;

            if (result == QTEResult.Cancelled)
            {
                // Unexpected cancellation while combat is
                // still running counts as a missed challenge.
                // Leaving Combat cancels the whole sequence.
                if (gameManager.CurrentState ==
                    GameState.Combat)
                {
                    RecordResult(
                        index,
                        QTEResult.Missed
                    );
                }

                return;
            }

            RecordResult(index, result);
        }

        private void RecordResult(
            int index,
            QTEResult result)
        {
            if (results == null ||
                index < 0 ||
                index >= results.Length ||
                results[index] != QTEResult.Pending)
            {
                return;
            }

            switch (result)
            {
                case QTEResult.Success:
                    SuccessfulChallenges++;
                    break;

                case QTEResult.WrongInput:
                    WrongInputs++;
                    break;

                case QTEResult.Missed:
                    MissedChallenges++;
                    break;

                default:
                    return;
            }

            results[index] = result;

            reactions.PlayReaction(result);

            Debug.Log(
                $"[CombatQTE] Challenge {index + 1}: " +
                $"{result}. Successes: " +
                $"{SuccessfulChallenges}/{challengeCount}"
            );

            OnChallengeResolved?.Invoke(
                index,
                result
            );
        }

        private void ReleaseOwnedChallenge()
        {
            QTEChallenge challenge = ownedChallenge;

            if (challenge == null)
                return;

            challenge.OnResolved -=
                HandleChallengeResolved;

            ownedChallenge = null;
            ownedChallengeIndex = -1;

            // Never cancel a QTE owned by another system.
            if (qteManager != null &&
                qteManager.ActiveChallenge == challenge)
            {
                qteManager.CancelActiveQTE();
            }
        }

        private void FinishSequence()
        {
            if (!IsSequenceActive)
                return;

            ReleaseOwnedChallenge();

            // Ensure all ten challenges have a result,
            // including any skipped by a long frame.
            for (int i = 0; i < challengeCount; i++)
            {
                if (results[i] == QTEResult.Pending)
                {
                    RecordResult(
                        i,
                        QTEResult.Missed
                    );
                }
            }

            IsSequenceActive = false;

            elapsed = combatDuration;

            reactions.ResetReaction();


            LastOutcome = new CombatOutcome(
                challengeCount,
                SuccessfulChallenges,
                WrongInputs,
                MissedChallenges,
                EffectiveRequiredSuccesses,
                combatDuration
            );


            outcomeDisplayRemaining =
                outcomeDisplayDuration;

            CombatOutcome outcome = LastOutcome;

            Debug.Log(
                $"[CombatQTE] Combat complete. " +
                $"Success: {outcome.SuccessfulChallenges}, " +
                $"Wrong: {outcome.WrongInputs}, " +
                $"Missed: {outcome.MissedChallenges}, " +
                $"Won: {outcome.WasSuccessful}"
            );

            if (outcome.WasSuccessful)
            {
                gameManager.TryChangeState(
                    GameState.Apprehension
                );
            }
            else
            {
                if (!recoveryController.RecoverFromCombatFailure())
                {
                    Debug.LogError(
                        "[CombatQTE] Failure recovery unsuccessful.",
                        this
                    );
                }
            }

            OnSequenceCompleted?.Invoke(outcome);
        }

        public void CancelSequence()
        {
            IsSequenceActive = false;

            ReleaseOwnedChallenge();

            if (reactions != null)
            {
                reactions.ResetReaction();
            }
        }

        private void HandleStateChanged(
            GameState previous,
            GameState next)
        {
            if (next == GameState.Combat &&
                previous != GameState.Combat)
            {
                attemptedThisEncounter = false;

                elapsed = 0f;

                SuccessfulChallenges = 0;
                WrongInputs = 0;
                MissedChallenges = 0;

                LastOutcome = null;
                outcomeDisplayRemaining = 0f;
                encounterDifficulty = null;
            }

            if (previous == GameState.Combat &&
                next != GameState.Combat)
            {
                CancelSequence();
            }

            if (next == GameState.Victory ||
                next == GameState.Defeat)
            {
                outcomeDisplayRemaining = 0f;
            }
        }

        private static string GetDirectionLabel(
            QTEDirection direction)
        {
            switch (direction)
            {
                case QTEDirection.Up:
                    return "UP";

                case QTEDirection.Down:
                    return "DOWN";

                case QTEDirection.Left:
                    return "LEFT";

                case QTEDirection.Right:
                    return "RIGHT";

                default:
                    return "?";
            }
        }

        private void OnGUI()
        {
            if (!Application.isPlaying ||
                !initialised ||
                !showCombatOverlay ||
                gameManager.IsPaused)
            {
                return;
            }

            if (gameManager.CurrentState ==
                GameState.Combat)
            {
                DrawCombatOverlay();
            }
            
            else if (outcomeDisplayRemaining > 0f &&
                     LastOutcome != null &&
                     gameManager.CurrentState ==
                         GameState.Running)
            {
                DrawOutcomeOverlay();
            }
        }

        private void DrawCombatOverlay()
        {
            float width =
                Mathf.Min(520f, Screen.width - 30f);

            Rect panel = new Rect(
                (Screen.width - width) * 0.5f,
                20f,
                width,
                265f
            );

            GUILayout.BeginArea(panel, GUI.skin.box);

            GUIStyle heading =
                new GUIStyle(GUI.skin.label);

            heading.fontSize = 24;
            heading.fontStyle = FontStyle.Bold;
            heading.alignment =
                TextAnchor.MiddleCenter;

            GUILayout.Label("COMBAT", heading);

            if (!IsSequenceActive)
            {
                GUILayout.Label(
                    "Preparing confrontation..."
                );

                GUILayout.EndArea();
                return;
            }

            GUILayout.Label(
                $"Time remaining: {TimeRemaining:0.0}s",
                heading
            );

            DrawProgressBar(
                NormalisedTimeRemaining,
                new Color(0.9f, 0.7f, 0.2f)
            );

            GUILayout.Space(6f);

            GUILayout.Label(
                $"Successful: {SuccessfulChallenges}    " +
                $"Wrong: {WrongInputs}    " +
                $"Missed: {MissedChallenges}"
            );

            GUILayout.Label(
                $"Required: {EffectiveRequiredSuccesses}/" +
                $"{challengeCount}"
            );

            DrawChallengeResults();

            GUILayout.Space(5f);

            if (ownedChallenge != null)
            {
                bool open = IsInputWindowOpen;

                GUIStyle directionStyle =
                    new GUIStyle(heading);

                directionStyle.fontSize = 30;

                directionStyle.normal.textColor =
                    open
                        ? new Color(0.45f, 1f, 0.55f)
                        : Color.white;

                GUILayout.Label(
                    GetDirectionLabel(
                        sequence[ownedChallengeIndex]
                    ),
                    directionStyle
                );

                GUILayout.Label(
                    open ? "PRESS NOW" : "GET READY",
                    heading
                );
            }
            else
            {
                GUILayout.Label(
                    "Next challenge...",
                    heading
                );
            }

            GUILayout.EndArea();
        }

        private void DrawChallengeResults()
        {
            if (results == null)
                return;

            Rect area = GUILayoutUtility.GetRect(
                10f,
                28f,
                GUILayout.ExpandWidth(true)
            );

            float spacing = 3f;

            float cellWidth =
                (area.width -
                 spacing * (challengeCount - 1)) /
                challengeCount;

            for (int i = 0; i < challengeCount; i++)
            {
                Rect cell = new Rect(
                    area.x + i * (cellWidth + spacing),
                    area.y,
                    cellWidth,
                    area.height
                );

                Color colour =
                    new Color(0.25f, 0.28f, 0.32f);

                string label = (i + 1).ToString();

                switch (results[i])
                {
                    case QTEResult.Success:
                        colour =
                            new Color(0.2f, 0.65f, 0.35f);
                        label = "OK";
                        break;

                    case QTEResult.WrongInput:
                        colour =
                            new Color(0.75f, 0.2f, 0.2f);
                        label = "X";
                        break;

                    case QTEResult.Missed:
                        colour =
                            new Color(0.75f, 0.2f, 0.2f);
                        label = "-";
                        break;

                    default:
                        if (i == ownedChallengeIndex)
                        {
                            colour =
                                new Color(
                                    0.8f, 0.6f, 0.15f
                                );
                        }
                        break;
                }

                DrawRectangle(cell, colour);

                GUIStyle style =
                    new GUIStyle(GUI.skin.label);

                style.alignment =
                    TextAnchor.MiddleCenter;

                style.normal.textColor = Color.white;

                GUI.Label(cell, label, style);
            }
        }

        private void DrawProgressBar(
            float progress,
            Color colour)
        {
            Rect area = GUILayoutUtility.GetRect(
                10f,
                10f,
                GUILayout.ExpandWidth(true)
            );

            DrawRectangle(
                area,
                new Color(0.2f, 0.2f, 0.2f)
            );

            Rect fill = area;

            fill.width *= Mathf.Clamp01(progress);

            DrawRectangle(fill, colour);
        }

        private void DrawOutcomeOverlay()
        {
            float width =
                Mathf.Min(380f, Screen.width - 30f);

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
                LastOutcome.WasSuccessful
                    ? "COMBAT SUCCESSFUL"
                    : "COMBAT FAILED"
            );

            GUILayout.Label(
                $"Successful QTEs: " +
                $"{LastOutcome.SuccessfulChallenges}/" +
                $"{LastOutcome.TotalChallenges}"
            );

            GUILayout.EndArea();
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
            combatDuration =
                Mathf.Max(1f, combatDuration);

            challengeCount =
                Mathf.Max(1, challengeCount);

            requiredSuccesses =
                Mathf.Clamp(
                    requiredSuccesses,
                    1,
                    challengeCount
                );

            maximumConsecutiveDirections =
                Mathf.Max(
                    1,
                    maximumConsecutiveDirections
                );

            float maximumTolerance =
                Mathf.Max(
                    0.001f,
                    ChallengeInterval * 0.49f
                );

            earlyTolerance =
                Mathf.Clamp(
                    earlyTolerance,
                    0.001f,
                    maximumTolerance
                );

            lateTolerance =
                Mathf.Clamp(
                    lateTolerance,
                    0.001f,
                    maximumTolerance
                );
        }
    }
}
