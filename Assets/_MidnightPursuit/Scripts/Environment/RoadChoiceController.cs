
using System;
using UnityEngine;
using MidnightPursuit.Core;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Environment
{
    public class RoadChoiceController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private GameManager gameManager;

        [SerializeField]
        private InputManager inputManager;

        [SerializeField]
        private QTEActivationZone activationZone;

        [Header("Choice Timing")]
        [SerializeField, Min(0.1f)]
        private float choiceDuration = 3f;

        [Header("Safe Crossing")]
        [SerializeField, Min(0.1f)]
        private float trafficWaitDuration = 2f;

        [SerializeField, Min(0.1f)]
        private float safeMovementDuration = 2f;

        [SerializeField, Min(0f)]
        private float trafficClearDistance = 20f;

        [Header("Distance Outcomes")]
        [SerializeField]
        private float safeDistanceModifier = 5f;

        [SerializeField]
        private float riskyThreeSuccesses = -10f;

        [SerializeField]
        private float riskyTwoSuccesses = -5f;

        [SerializeField]
        private float riskyOneSuccess = 5f;

        [SerializeField]
        private float riskyZeroSuccesses = 15f;

        [Header("Presentation")]
        [SerializeField]
        private bool showChoiceOverlay = true;

        [SerializeField, Min(0f)]
        private float outcomeDisplayDuration = 2f;

        private RoadSection activeRoad;

        private Transform safePlayer;
        private Transform safeTraffic;
        private Camera safeCamera;

        private Vector3 originalPlayerPosition;
        private Vector3 originalTrafficPosition;
        private Vector3 originalCameraPosition;

        private float safeElapsed;
        private float outcomeDisplayRemaining;

        private bool encounterActive;
        private bool outcomeRecorded;

        private bool activationLineWasActive;
        private bool activationWindowWasActive;
        private bool activationVisualsCached;

        public bool IsChoosing { get; private set; }

        public bool IsSafeCrossing { get; private set; }

        public bool WasAutomaticChoice
        {
            get;
            private set;
        }

        public float ChoiceTimeRemaining
        {
            get;
            private set;
        }

        public RoadCrossingChoice SelectedChoice
        {
            get;
            private set;
        }

        public RoadCrossingOutcome LastOutcome
        {
            get;
            private set;
        }

        public GameManager GameManager => gameManager;
        public InputManager InputManager => inputManager;

        public QTEActivationZone ActivationZone =>
            activationZone;

        public float ChoiceDuration => choiceDuration;

        public float TrafficWaitDuration =>
            trafficWaitDuration;

        public float SafeMovementDuration =>
            safeMovementDuration;

        public float TrafficClearDistance =>
            trafficClearDistance;

        public float SafeDistanceModifier =>
            safeDistanceModifier;

        public bool ShowChoiceOverlay =>
            showChoiceOverlay;

        public event Action<RoadCrossingChoice>
            OnChoiceSelected;

        public event Action OnSafeCrossingCompleted;

        public event Action<RoadCrossingOutcome>
            OnOutcomeRecorded;

        private void OnEnable()
        {
            if (inputManager != null)
            {
                inputManager.OnDirectionPressed +=
                    HandleDirectionPressed;
            }

            if (gameManager != null)
            {
                gameManager.OnStateChanged +=
                    HandleStateChanged;
            }
        }

        private void OnDisable()
        {
            if (inputManager != null)
            {
                inputManager.OnDirectionPressed -=
                    HandleDirectionPressed;
            }

            if (gameManager != null)
            {
                gameManager.OnStateChanged -=
                    HandleStateChanged;
            }

            CancelEncounter();
        }

        public bool BeginChoice(RoadSection road)
        {
            if (!isActiveAndEnabled ||
                gameManager == null ||
                inputManager == null ||
                road == null ||
                encounterActive ||
                gameManager.IsPaused ||
                gameManager.CurrentState !=
                    GameState.RoadCrossing)
            {
                return false;
            }

            activeRoad = road;

            encounterActive = true;
            outcomeRecorded = false;

            IsChoosing = true;
            IsSafeCrossing = false;

            SelectedChoice = RoadCrossingChoice.None;
            WasAutomaticChoice = false;

            ChoiceTimeRemaining = choiceDuration;
            outcomeDisplayRemaining = 0f;

            CacheAndHideActivationVisuals();

            Debug.Log("[RoadChoice] Choose crossing.");

            return true;
        }

        private void HandleDirectionPressed(
            QTEDirection direction)
        {
            if (!IsChoosing ||
                gameManager == null ||
                gameManager.IsPaused)
            {
                return;
            }

            switch (direction)
            {
                case QTEDirection.Left:
                    SelectChoice(
                        RoadCrossingChoice.Safe,
                        false
                    );
                    break;

                case QTEDirection.Right:
                    SelectChoice(
                        RoadCrossingChoice.Risky,
                        false
                    );
                    break;
            }
        }

        public bool SelectChoice(
            RoadCrossingChoice choice,
            bool automatic = false)
        {
            if (!IsChoosing ||
                gameManager == null ||
                gameManager.IsPaused ||
                gameManager.CurrentState !=
                    GameState.RoadCrossing ||
                (choice != RoadCrossingChoice.Safe &&
                 choice != RoadCrossingChoice.Risky))
            {
                return false;
            }

            IsChoosing = false;

            SelectedChoice = choice;
            WasAutomaticChoice = automatic;

            ChoiceTimeRemaining = 0f;

            Debug.Log(
                $"[RoadChoice] Selected {choice}. " +
                $"Automatic: {automatic}"
            );

            OnChoiceSelected?.Invoke(choice);

            return true;
        }

        public bool BeginSafeCrossing(
            Transform player,
            Camera gameplayCamera)
        {
            if (!encounterActive ||
                IsChoosing ||
                IsSafeCrossing ||
                SelectedChoice !=
                    RoadCrossingChoice.Safe ||
                activeRoad == null ||
                activeRoad.TrafficParent == null ||
                player == null ||
                gameplayCamera == null)
            {
                return false;
            }

            safePlayer = player;
            safeCamera = gameplayCamera;
            safeTraffic = activeRoad.TrafficParent;

            originalPlayerPosition =
                safePlayer.position;

            originalCameraPosition =
                safeCamera.transform.position;

            originalTrafficPosition =
                safeTraffic.localPosition;

            safeElapsed = 0f;
            IsSafeCrossing = true;

            Debug.Log(
                "[RoadChoice] Safe crossing started."
            );

            return true;
        }

        private void Update()
        {
            if (gameManager == null ||
                gameManager.IsPaused)
            {
                return;
            }

            if (outcomeDisplayRemaining > 0f)
            {
                outcomeDisplayRemaining =
                    Mathf.Max(
                        0f,
                        outcomeDisplayRemaining -
                        Time.deltaTime
                    );
            }

            if (!encounterActive)
                return;

            if (gameManager.CurrentState !=
                GameState.RoadCrossing ||
                activeRoad == null)
            {
                CancelEncounter();
                return;
            }

            if (IsChoosing)
            {
                ChoiceTimeRemaining =
                    Mathf.Max(
                        0f,
                        ChoiceTimeRemaining -
                        Time.deltaTime
                    );

                if (ChoiceTimeRemaining <= 0f)
                {
                    SelectChoice(
                        RoadCrossingChoice.Safe,
                        true
                    );
                }

                return;
            }

            if (IsSafeCrossing)
            {
                UpdateSafeCrossing();
            }
        }

        private void UpdateSafeCrossing()
        {
            safeElapsed += Time.deltaTime;

            float trafficProgress =
                Mathf.Clamp01(
                    safeElapsed /
                    trafficWaitDuration
                );

            safeTraffic.localPosition =
                originalTrafficPosition +
                Vector3.left *
                trafficClearDistance *
                trafficProgress;

            if (safeElapsed < trafficWaitDuration)
                return;

            float crossingProgress =
                Mathf.Clamp01(
                    (safeElapsed -
                     trafficWaitDuration) /
                    safeMovementDuration
                );

            Vector3 position =
                originalPlayerPosition;

            position.x = Mathf.Lerp(
                originalPlayerPosition.x,
                activeRoad.RightEdge - 0.5f,
                crossingProgress
            );

            safePlayer.position = position;

            UpdateSafeCamera(position.x);

            if (crossingProgress >= 1f)
            {
                FinishSafeCrossing();
            }
        }

        private void UpdateSafeCamera(float playerX)
        {
            Vector3 position =
                originalCameraPosition;

            position.x +=
                playerX - originalPlayerPosition.x;

            float halfWidth =
                safeCamera.orthographicSize *
                safeCamera.aspect;

            float minimumX =
                originalCameraPosition.x;

            float maximumX = Mathf.Max(
                minimumX,
                activeRoad.RightEdge - halfWidth
            );

            position.x = Mathf.Clamp(
                position.x,
                minimumX,
                maximumX
            );

            safeCamera.transform.position =
                position;
        }

        private void FinishSafeCrossing()
        {
            if (!IsSafeCrossing)
                return;

            IsSafeCrossing = false;

            RestoreSafeTransforms();

            RecordOutcome(0, 0);

            OnSafeCrossingCompleted?.Invoke();
        }

        public void ForceCompleteSafeCrossing()
        {
            if (gameManager == null ||
                gameManager.IsPaused)
            {
                return;
            }

            FinishSafeCrossing();
        }

        public float CalculateDistanceModifier(
            RoadCrossingChoice choice,
            int successfulQTEs)
        {
            if (choice == RoadCrossingChoice.Safe)
                return safeDistanceModifier;

            if (choice != RoadCrossingChoice.Risky)
                return 0f;

            switch (Mathf.Clamp(
                successfulQTEs, 0, 3))
            {
                case 3:
                    return riskyThreeSuccesses;

                case 2:
                    return riskyTwoSuccesses;

                case 1:
                    return riskyOneSuccess;

                default:
                    return riskyZeroSuccesses;
            }
        }

        public bool RecordOutcome(
            int successfulQTEs,
            int failedQTEs)
        {
            if (!encounterActive ||
                outcomeRecorded ||
                SelectedChoice ==
                    RoadCrossingChoice.None)
            {
                return false;
            }

            if (SelectedChoice ==
                RoadCrossingChoice.Safe)
            {
                successfulQTEs = 0;
                failedQTEs = 0;
            }
            else if (
                successfulQTEs < 0 ||
                failedQTEs < 0 ||
                successfulQTEs + failedQTEs != 3)
            {
                Debug.LogError(
                    "[RoadChoice] Invalid QTE score."
                );

                return false;
            }

            outcomeRecorded = true;

            LastOutcome = new RoadCrossingOutcome(
                SelectedChoice,
                successfulQTEs,
                failedQTEs,
                CalculateDistanceModifier(
                    SelectedChoice,
                    successfulQTEs
                ),
                WasAutomaticChoice
            );

            outcomeDisplayRemaining =
                outcomeDisplayDuration;

            Debug.Log(
                $"[RoadChoice] Outcome: " +
                $"{LastOutcome.Choice}, " +
                $"{LastOutcome.SuccessfulQTEs} successful, " +
                $"{LastOutcome.FailedQTEs} failed, " +
                $"Distance: " +
                $"{LastOutcome.DistanceModifier:+0.##;-0.##;0}"
            );

            OnOutcomeRecorded?.Invoke(LastOutcome);

            return true;
        }

        public void EndEncounter()
        {
            RestoreSafeTransforms();
            RestoreActivationVisuals();

            encounterActive = false;

            IsChoosing = false;
            IsSafeCrossing = false;

            ChoiceTimeRemaining = 0f;

            activeRoad = null;
        }

        public void CancelEncounter()
        {
            EndEncounter();

            outcomeDisplayRemaining = 0f;
        }

        private void HandleStateChanged(
            GameState previous,
            GameState next)
        {
            if (previous == GameState.RoadCrossing &&
                next != GameState.RoadCrossing &&
                encounterActive)
            {
                CancelEncounter();
            }
        }

        private void RestoreSafeTransforms()
        {
            if (safePlayer != null)
            {
                safePlayer.position =
                    originalPlayerPosition;
            }

            if (safeCamera != null)
            {
                safeCamera.transform.position =
                    originalCameraPosition;
            }

            if (safeTraffic != null)
            {
                safeTraffic.localPosition =
                    originalTrafficPosition;
            }

            safePlayer = null;
            safeCamera = null;
            safeTraffic = null;
        }

        private void CacheAndHideActivationVisuals()
        {
            if (activationZone == null)
                return;

            activationVisualsCached = true;

            if (activationZone.ActivationLine != null)
            {
                GameObject line =
                    activationZone.ActivationLine
                        .gameObject;

                activationLineWasActive =
                    line.activeSelf;

                line.SetActive(false);
            }

            if (activationZone.WindowVisual != null)
            {
                GameObject window =
                    activationZone.WindowVisual
                        .gameObject;

                activationWindowWasActive =
                    window.activeSelf;

                window.SetActive(false);
            }
        }

        private void RestoreActivationVisuals()
        {
            if (!activationVisualsCached)
                return;

            activationVisualsCached = false;

            if (activationZone == null)
                return;

            if (activationZone.ActivationLine != null)
            {
                activationZone.ActivationLine
                    .gameObject.SetActive(
                        activationLineWasActive
                    );
            }

            if (activationZone.WindowVisual != null)
            {
                activationZone.WindowVisual
                    .gameObject.SetActive(
                        activationWindowWasActive
                    );
            }
        }

        private void OnGUI()
        {
            if (!Application.isPlaying ||
                !showChoiceOverlay ||
                gameManager == null ||
                gameManager.IsPaused ||
                gameManager.IsGameOver)
            {
                return;
            }

            if (IsChoosing)
            {
                DrawChoiceOverlay();
            }
            else if (IsSafeCrossing)
            {
                DrawSafeOverlay();
            }
            else if (outcomeDisplayRemaining > 0f &&
                     LastOutcome != null &&
                     gameManager.CurrentState ==
                         GameState.Running)
            {
                DrawOutcomeOverlay();
            }
        }

        private GUIStyle CreateCentredStyle(
            int fontSize)
        {
            GUIStyle style =
                new GUIStyle(GUI.skin.label);

            style.alignment =
                TextAnchor.MiddleCenter;

            style.fontSize = fontSize;

            return style;
        }

        private void DrawChoiceOverlay()
        {
            const float width = 440f;
            const float height = 230f;

            Rect panel = new Rect(
                (Screen.width - width) * 0.5f,
                20f,
                width,
                height
            );

            GUI.Box(panel, "");

            GUI.Label(
                new Rect(
                    panel.x, panel.y + 10f,
                    width, 30f
                ),
                "ROAD AHEAD",
                CreateCentredStyle(22)
            );

            GUI.Label(
                new Rect(
                    panel.x, panel.y + 40f,
                    width, 25f
                ),
                "Choose your crossing",
                CreateCentredStyle(16)
            );

            GUI.Label(
                new Rect(
                    panel.x, panel.y + 65f,
                    width, 30f
                ),
                $"{ChoiceTimeRemaining:0.00}s",
                CreateCentredStyle(22)
            );

            Rect safePanel = new Rect(
                panel.x + 15f,
                panel.y + 105f,
                200f,
                90f
            );

            Rect riskyPanel = new Rect(
                panel.x + 225f,
                panel.y + 105f,
                200f,
                90f
            );

            GUI.Box(safePanel, "");
            GUI.Box(riskyPanel, "");

            GUI.Label(
                new Rect(
                    safePanel.x,
                    safePanel.y + 5f,
                    safePanel.width,
                    30f
                ),
                "LEFT - SAFE",
                CreateCentredStyle(17)
            );

            GUI.Label(
                new Rect(
                    safePanel.x,
                    safePanel.y + 40f,
                    safePanel.width,
                    30f
                ),
                $"Guaranteed: " +
                $"{safeDistanceModifier:+0.##;-0.##;0}",
                CreateCentredStyle(14)
            );

            GUI.Label(
                new Rect(
                    riskyPanel.x,
                    riskyPanel.y + 5f,
                    riskyPanel.width,
                    30f
                ),
                "RIGHT - RISKY",
                CreateCentredStyle(17)
            );

            GUI.Label(
                new Rect(
                    riskyPanel.x,
                    riskyPanel.y + 40f,
                    riskyPanel.width,
                    30f
                ),
                "Three timed QTEs",
                CreateCentredStyle(14)
            );

            GUI.Label(
                new Rect(
                    panel.x, panel.y + 200f,
                    width, 25f
                ),
                "No input defaults to SAFE",
                CreateCentredStyle(13)
            );
        }

        private void DrawSafeOverlay()
        {
            bool waiting =
                safeElapsed < trafficWaitDuration;

            string message = waiting
                ? "WAITING FOR TRAFFIC"
                : "CROSSING SAFELY";

            Rect panel = new Rect(
                Screen.width * 0.5f - 180f,
                20f,
                360f,
                90f
            );

            GUI.Box(panel, "");

            GUI.Label(
                new Rect(
                    panel.x, panel.y + 8f,
                    panel.width, 30f
                ),
                "SAFE CROSSING",
                CreateCentredStyle(20)
            );

            GUI.Label(
                new Rect(
                    panel.x, panel.y + 45f,
                    panel.width, 25f
                ),
                message,
                CreateCentredStyle(15)
            );
        }

        private void DrawOutcomeOverlay()
        {
            Rect panel = new Rect(
                Screen.width * 0.5f - 180f,
                20f,
                360f,
                100f
            );

            GUI.Box(panel, "");

            GUI.Label(
                new Rect(
                    panel.x, panel.y + 5f,
                    panel.width, 25f
                ),
                $"{LastOutcome.Choice} crossing complete",
                CreateCentredStyle(18)
            );

            string result = LastOutcome.Choice ==
                RoadCrossingChoice.Risky
                    ? $"{LastOutcome.SuccessfulQTEs}/3 QTEs"
                    : "Guaranteed crossing";

            GUI.Label(
                new Rect(
                    panel.x, panel.y + 35f,
                    panel.width, 25f
                ),
                result,
                CreateCentredStyle(15)
            );

            GUIStyle outcomeStyle =
                CreateCentredStyle(18);

            outcomeStyle.normal.textColor =
                LastOutcome.DistanceModifier < 0f
                    ? Color.green
                    : LastOutcome.DistanceModifier > 0f
                        ? Color.red
                        : Color.white;

            GUI.Label(
                new Rect(
                    panel.x, panel.y + 65f,
                    panel.width, 25f
                ),
                $"Distance outcome: " +
                $"{LastOutcome.DistanceModifier:+0.##;-0.##;0}",
                outcomeStyle
            );
        }
    }
}
