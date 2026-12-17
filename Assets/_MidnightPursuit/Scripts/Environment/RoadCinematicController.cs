using System;
using UnityEngine;
using MidnightPursuit.Core;
using MidnightPursuit.Player;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Environment
{
    public class RoadCinematicController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RoadCrossingController roadController;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private QTEManager qteManager;
        [SerializeField] private PlayerActionController playerActions;
        [SerializeField] private Transform player;
        [SerializeField] private Transform playerVisual;
        [SerializeField] private Camera gameplayCamera;
        [SerializeField] private QTEActivationZone activationZone;

        [Header("Sequence Timing")]
        [SerializeField, Min(1f)] private float stageDuration = 2f;
        [SerializeField, Min(0.1f)] private float qteLeadTime = 0.75f;
        [SerializeField, Min(0.01f)] private float earlyTolerance = 0.25f;
        [SerializeField, Min(0.01f)] private float lateTolerance = 0.25f;

        [Header("Cinematic Movement")]
        [SerializeField, Min(0f)] private float dodgeHeight = 0.25f;
        [SerializeField, Min(0f)] private float slideHeight = 1.5f;
        [SerializeField, Min(0f)] private float landingHeight = 0.5f;
        [SerializeField, Min(0f)] private float trafficTravelDistance = 2f;

        [Header("Presentation")]
        [SerializeField] private bool showCinematicOverlay = true;

        private RoadSection activeRoad;
        private RoadCinematicAnchors anchors;
        private Transform traffic;
        private QTEChallenge ownedChallenge;
        private Vector3 originalPlayerPosition;
        private Vector3 originalCameraPosition;
        private float originalCameraSize;
        private Vector3 originalVisualPosition;
        private Vector3 originalVisualScale;
        private Quaternion originalVisualRotation;
        private Vector3 originalTrafficPosition;
        private SpriteRenderer visualRenderer;
        private Color originalVisualColour;
        private bool lineWasActive;
        private bool windowWasActive;
        private bool activationVisualsCached;
        private float stageStartTime;
        private float stageElapsed;
        private float resolvedAt;
        private int stageIndex;
        private int successfulQTEs;
        private int failedQTEs;
        private QTEResult currentResult = QTEResult.Pending;

        private readonly QTEDirection[] directions =
        {
            QTEDirection.Left, QTEDirection.Up, QTEDirection.Down
        };

        private readonly RoadQTEStage[] stages =
        {
            RoadQTEStage.TrafficDodge,
            RoadQTEStage.BonnetSlide,
            RoadQTEStage.Landing
        };

        public bool IsSequenceActive { get; private set; }
        public RoadQTEStage CurrentStage { get; private set; } = RoadQTEStage.Inactive;
        public int SuccessfulQTEs => successfulQTEs;
        public int FailedQTEs => failedQTEs;
        public int TotalStages => stages.Length;
        public int LastSuccessfulQTEs { get; private set; }
        public int LastFailedQTEs { get; private set; }
        public QTEResult CurrentResult => currentResult;
        public float StageElapsed => stageElapsed;
        public float StageDuration => stageDuration;
        public float QTELeadTime => qteLeadTime;
        public float EarlyTolerance => earlyTolerance;
        public float LateTolerance => lateTolerance;
        public float DodgeHeight => dodgeHeight;
        public float SlideHeight => slideHeight;
        public float LandingHeight => landingHeight;
        public float TrafficTravelDistance => trafficTravelDistance;
        public RoadCrossingController RoadController => roadController;
        public GameManager GameManager => gameManager;
        public QTEManager QTEManager => qteManager;
        public PlayerActionController PlayerActions => playerActions;
        public Transform Player => player;
        public Transform PlayerVisual => playerVisual;
        public Camera GameplayCamera => gameplayCamera;
        public QTEActivationZone ActivationZone => activationZone;
        public bool ShowCinematicOverlay => showCinematicOverlay;

        public event Action<int, int> OnSequenceCompleted;
        public event Action<RoadQTEStage, QTEResult> OnStageResolved;

        private bool HasValidReferences()
        {
            return roadController != null && gameManager != null &&
                   qteManager != null && playerActions != null &&
                   player != null && playerVisual != null &&
                   gameplayCamera != null && gameplayCamera.orthographic &&
                   activationZone != null &&
                   activationZone.ActivationLine != null &&
                   activationZone.WindowVisual != null;
        }

        public bool BeginSequence(RoadSection road)
        {
            if (!isActiveAndEnabled || IsSequenceActive ||
                !HasValidReferences() || road == null ||
                gameManager.IsPaused ||
                gameManager.CurrentState != GameState.RoadCrossing ||
                qteManager.HasActiveChallenge)
                return false;

            if (stageDuration <= qteLeadTime + lateTolerance ||
                qteLeadTime < earlyTolerance)
            {
                Debug.LogError("[RoadCinematic] Invalid stage timing.");
                return false;
            }

            anchors = road.GetComponent<RoadCinematicAnchors>();
            if (anchors == null || !anchors.IsConfigured(road))
            {
                Debug.LogError("[RoadCinematic] Missing or invalid anchors.");
                return false;
            }

            activeRoad = road;
            traffic = road.TrafficParent;
            playerActions.ResetAction();
            CacheOriginalTransforms();
            HideActivationVisuals();

            stageIndex = 0;
            successfulQTEs = 0;
            failedQTEs = 0;
            IsSequenceActive = true;

            if (!BeginStage())
            {
                CancelSequence();
                return false;
            }

            Debug.Log("[RoadCinematic] Anchor sequence started.");
            return true;
        }

        private void CacheOriginalTransforms()
        {
            originalPlayerPosition = player.position;
            originalCameraPosition = gameplayCamera.transform.position;
            originalCameraSize = gameplayCamera.orthographicSize;
            originalVisualPosition = playerVisual.localPosition;
            originalVisualScale = playerVisual.localScale;
            originalVisualRotation = playerVisual.localRotation;
            originalTrafficPosition = traffic.localPosition;
            visualRenderer = playerVisual.GetComponent<SpriteRenderer>();

            if (visualRenderer != null)
                originalVisualColour = visualRenderer.color;
        }

        private void HideActivationVisuals()
        {
            lineWasActive = activationZone.ActivationLine.gameObject.activeSelf;
            windowWasActive = activationZone.WindowVisual.gameObject.activeSelf;
            activationVisualsCached = true;
            activationZone.ActivationLine.gameObject.SetActive(false);
            activationZone.WindowVisual.gameObject.SetActive(false);
        }

        private void RestoreActivationVisuals()
        {
            if (!activationVisualsCached) return;
            activationVisualsCached = false;

            if (activationZone == null) return;

            if (activationZone.ActivationLine != null)
                activationZone.ActivationLine.gameObject.SetActive(lineWasActive);

            if (activationZone.WindowVisual != null)
                activationZone.WindowVisual.gameObject.SetActive(windowWasActive);
        }

        private bool BeginStage()
        {
            stageStartTime = Time.time;
            stageElapsed = 0f;
            resolvedAt = 0f;
            currentResult = QTEResult.Pending;
            CurrentStage = stages[stageIndex];

            if (!qteManager.StartQTE(
                directions[stageIndex], qteLeadTime,
                earlyTolerance, lateTolerance))
                return false;

            ownedChallenge = qteManager.ActiveChallenge;
            if (ownedChallenge == null) return false;
            ownedChallenge.OnResolved += HandleQTEResolution;

            Debug.Log($"[RoadCinematic] Stage {stageIndex + 1}: {CurrentStage}");
            return true;
        }

        private void HandleQTEResolution(QTEChallenge challenge, QTEResult result)
        {
            if (challenge != ownedChallenge) return;
            challenge.OnResolved -= HandleQTEResolution;
            ownedChallenge = null;

            if (!IsSequenceActive || result == QTEResult.Cancelled ||
                currentResult != QTEResult.Pending)
                return;

            RecordResult(result);
        }

        private void RecordResult(QTEResult result)
        {
            currentResult = result;
            resolvedAt = Mathf.Clamp(Time.time - stageStartTime, 0f, stageDuration);
            if (result == QTEResult.Success) successfulQTEs++;
            else failedQTEs++;

            Debug.Log($"[RoadCinematic] {CurrentStage}: {result}. " +
                      $"Score: {successfulQTEs}/{TotalStages}");
            OnStageResolved?.Invoke(CurrentStage, result);
        }

        private void Update()
        {
            if (!IsSequenceActive) return;

            if (gameManager == null ||
                gameManager.CurrentState != GameState.RoadCrossing ||
                activeRoad == null || anchors == null)
            {
                CancelSequence();
                return;
            }

            if (gameManager.IsPaused) return;

            stageElapsed = Mathf.Max(0f, Time.time - stageStartTime);

            if (stageElapsed >= stageDuration &&
                currentResult == QTEResult.Pending)
            {
                ReleaseOwnedChallenge();
                RecordResult(QTEResult.Missed);
            }

            if (!IsSequenceActive) return;
            UpdateCinematicMovement();

            if (stageElapsed >= stageDuration)
                AdvanceStage();
        }

        // Pure helper, also exercised by the editor validator.
        public static float EvaluateActionProgress(
            float elapsed, float resolutionTime, float duration, bool resolved)
        {
            if (!resolved) return 0f;
            if (elapsed >= duration) return 1f;
            return Mathf.Clamp01(
                (elapsed - resolutionTime) /
                Mathf.Max(0.001f, duration - resolutionTime));
        }

        private static float Ease(float value)
        {
            return Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(value));
        }

        private void UpdateCinematicMovement()
        {
            float stageProgress = Mathf.Clamp01(stageElapsed / stageDuration);
            float sequenceProgress =
                Mathf.Clamp01((stageIndex + stageProgress) / TotalStages);

            // Move traffic first; anchor world positions follow the car.
            UpdateTraffic(sequenceProgress);

            bool resolved = currentResult != QTEResult.Pending;
            float p = EvaluateActionProgress(
                stageElapsed, resolvedAt, stageDuration, resolved);
            float intensity = Mathf.Sin(p * Mathf.PI);

            RestoreVisualPose();

            Vector3 approach = anchors.ApproachPoint.position;
            Vector3 slide = anchors.SlidePoint.position;
            Vector3 landing = anchors.LandingPoint.position;
            Vector3 exit = anchors.ExitPoint.position;
            Vector3 target = player.position;
            float tilt = 0f;

            switch (CurrentStage)
            {
                case RoadQTEStage.TrafficDodge:
                    target = Vector3.Lerp(
                        originalPlayerPosition, approach, Ease(stageProgress));
                    target.y += dodgeHeight * intensity;
                    tilt = 25f * intensity;
                    break;

                case RoadQTEStage.BonnetSlide:
                    // Remain at approach until QTE resolves. Rise before
                    // travelling across the vehicle to avoid cutting through it.
                    if (p <= 0.35f)
                    {
                        Vector3 lifted = approach;
                        lifted.y = slide.y + slideHeight * 0.2f;
                        target = Vector3.Lerp(approach, lifted, Ease(p / 0.35f));
                    }
                    else
                    {
                        Vector3 lifted = approach;
                        lifted.y = slide.y + slideHeight * 0.2f;
                        target = Vector3.Lerp(
                            lifted, slide, Ease((p - 0.35f) / 0.65f));
                    }
                    tilt = Mathf.Lerp(0f, -80f, Ease(p));
                    break;

                case RoadQTEStage.Landing:
                    // Stay on the bonnet until QTE resolution, then move
                    // clear of the car before descending to the ground.
                    Vector3 aboveLanding = landing;
                    aboveLanding.y = slide.y + landingHeight * 0.4f;

                    if (p <= 0.35f)
                    {
                        target = Vector3.Lerp(
                            slide, aboveLanding, Ease(p / 0.35f));
                        tilt = -80f;
                    }
                    else if (p <= 0.65f)
                    {
                        float descent = Ease((p - 0.35f) / 0.3f);
                        target = Vector3.Lerp(aboveLanding, landing, descent);
                        tilt = Mathf.Lerp(-80f, 0f, descent);
                    }
                    else
                    {
                        target = Vector3.Lerp(
                            landing, exit, Ease((p - 0.65f) / 0.35f));
                    }
                    break;
            }

            player.position = target;

            bool failed = currentResult == QTEResult.WrongInput ||
                          currentResult == QTEResult.Missed;

            if (failed)
            {
                tilt += 35f * intensity;
                if (visualRenderer != null)
                    visualRenderer.color = Color.Lerp(
                        originalVisualColour,
                        new Color(1f, 0.35f, 0.35f),
                        intensity);
            }

            playerVisual.localRotation = originalVisualRotation *
                Quaternion.Euler(0f, 0f, tilt);

            AlignPlaceholderToAnchor();
            UpdateCamera();
        }

        private void AlignPlaceholderToAnchor()
        {
            // Temporary square sprite alignment. Replace with authored
            // animation offsets when the final character art is introduced.
            if (visualRenderer == null) return;
            float correction = player.position.y - visualRenderer.bounds.min.y;
            playerVisual.position += Vector3.up * correction;
        }

        private void UpdateTraffic(float progress)
        {
            if (traffic == null) return;
            Vector3 position = originalTrafficPosition;
            position.x -= Mathf.Sin(progress * Mathf.PI) * trafficTravelDistance;
            traffic.localPosition = position;
        }

        public static float ClampCameraX(
            float desiredX, float originalX, float roadLeft,
            float roadRight, float halfViewWidth)
        {
            float maxX = roadRight - halfViewWidth;
            float minX = Mathf.Min(originalX, roadLeft + halfViewWidth);
            minX = Mathf.Min(minX, maxX);
            return Mathf.Clamp(desiredX, minX, maxX);
        }

        private void UpdateCamera()
        {
            float aspect = Mathf.Max(0.01f, gameplayCamera.aspect);
            gameplayCamera.orthographicSize = Mathf.Min(
                originalCameraSize, activeRoad.Width / (2f * aspect));
            float halfViewWidth = gameplayCamera.orthographicSize * aspect;
            float desiredX = originalCameraPosition.x +
                             player.position.x - originalPlayerPosition.x;

            Vector3 position = originalCameraPosition;
            position.x = ClampCameraX(
                desiredX, originalCameraPosition.x, activeRoad.LeftEdge,
                activeRoad.RightEdge, halfViewWidth);
            gameplayCamera.transform.position = position;
        }

        private void AdvanceStage()
        {
            stageIndex++;
            if (stageIndex >= TotalStages)
            {
                FinishSequence();
                return;
            }

            if (!BeginStage())
            {
                Debug.LogError("[RoadCinematic] Sequence interrupted.");
                ForceCompleteSequence();
            }
        }

        private void RestoreVisualPose()
        {
            if (playerVisual == null) return;
            playerVisual.localPosition = originalVisualPosition;
            playerVisual.localScale = originalVisualScale;
            playerVisual.localRotation = originalVisualRotation;
            if (visualRenderer != null) visualRenderer.color = originalVisualColour;
        }

        private void RestoreOriginalTransforms()
        {
            RestoreVisualPose();
            if (player != null) player.position = originalPlayerPosition;
            if (gameplayCamera != null)
            {
                gameplayCamera.transform.position = originalCameraPosition;
                gameplayCamera.orthographicSize = originalCameraSize;
            }
            if (traffic != null) traffic.localPosition = originalTrafficPosition;
            RestoreActivationVisuals();
        }

        private void ReleaseOwnedChallenge()
        {
            if (ownedChallenge == null) return;
            QTEChallenge challenge = ownedChallenge;
            ownedChallenge = null;
            challenge.OnResolved -= HandleQTEResolution;
            if (!challenge.IsResolved) challenge.Cancel();
        }

        private void FinishSequence()
        {
            if (!IsSequenceActive) return;

            ReleaseOwnedChallenge();
            LastSuccessfulQTEs = successfulQTEs;
            LastFailedQTEs = failedQTEs;
            RestoreOriginalTransforms();

            IsSequenceActive = false;
            CurrentStage = RoadQTEStage.Inactive;
            activeRoad = null;
            anchors = null;
            traffic = null;

            Debug.Log($"[RoadCinematic] Completed: {LastSuccessfulQTEs}/{TotalStages} " +
                      $"successful, {LastFailedQTEs} failed.");
            roadController.CompleteCinematicCrossing();
            OnSequenceCompleted?.Invoke(LastSuccessfulQTEs, LastFailedQTEs);
        }

        public void CancelSequence()
        {
            if (!IsSequenceActive) return;
            IsSequenceActive = false;
            ReleaseOwnedChallenge();
            RestoreOriginalTransforms();
            CurrentStage = RoadQTEStage.Inactive;
            activeRoad = null;
            anchors = null;
            traffic = null;
            Debug.Log("[RoadCinematic] Sequence cancelled.");
        }

        public void ForceCompleteSequence()
        {
            if (!IsSequenceActive || gameManager.IsPaused) return;
            failedQTEs = TotalStages - successfulQTEs;
            FinishSequence();
        }

        private void OnDisable() => CancelSequence();

        private string GetStageName()
        {
            switch (CurrentStage)
            {
                case RoadQTEStage.TrafficDodge: return "DODGE";
                case RoadQTEStage.BonnetSlide: return "SLIDE";
                case RoadQTEStage.Landing: return "LAND";
                default: return "";
            }
        }

        private string GetResultText()
        {
            switch (currentResult)
            {
                case QTEResult.Success: return "SUCCESS";
                case QTEResult.WrongInput: return "WRONG INPUT";
                case QTEResult.Missed: return "MISSED";
                default:
                    return ownedChallenge != null && qteManager.IsWithinActiveWindow
                        ? "PRESS NOW" : "WAIT";
            }
        }

        private void OnGUI()
        {
            if (!Application.isPlaying || !showCinematicOverlay ||
                !IsSequenceActive || gameManager.IsPaused)
                return;

            const float width = 340f;
            Rect panel = new Rect(Screen.width * 0.5f - width * 0.5f, 20f, width, 210f);
            GUI.Box(panel, "");

            GUIStyle centred = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 16
            };

            GUI.Label(new Rect(panel.x, panel.y + 8f, width, 25f),
                $"ROAD CROSSING - {stageIndex + 1}/{TotalStages}", centred);
            GUI.Label(new Rect(panel.x, panel.y + 35f, width, 25f), GetStageName(), centred);

            GUIStyle arrowStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 32
            };

            GUI.Box(new Rect(panel.center.x - 30f, panel.y + 65f, 60f, 55f),
                QTEObstacle.GetArrow(directions[stageIndex]), arrowStyle);

            DrawTimingBar(new Rect(panel.x + 30f, panel.y + 135f, width - 60f, 20f));

            GUIStyle resultStyle = new GUIStyle(centred);
            if (currentResult == QTEResult.Success)
                resultStyle.normal.textColor = Color.green;
            else if (currentResult != QTEResult.Pending)
                resultStyle.normal.textColor = Color.red;

            GUI.Label(new Rect(panel.x, panel.y + 160f, width, 25f),
                GetResultText(), resultStyle);
            GUI.Label(new Rect(panel.x, panel.y + 185f, width, 20f),
                $"Successful QTEs: {successfulQTEs}/{TotalStages}", centred);
        }

        private void DrawTimingBar(Rect rect)
        {
            Color previousColor = GUI.color;
            GUI.color = new Color(0.25f, 0.28f, 0.33f);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);

            float span = Mathf.Max(qteLeadTime, lateTolerance);
            float remaining = ownedChallenge != null
                ? ownedChallenge.TargetTime - Time.time
                : qteLeadTime - stageElapsed;
            float normalised = Mathf.Clamp01(0.5f + remaining / (2f * span));
            float earlyWidth = rect.width * earlyTolerance / (2f * span);
            float lateWidth = rect.width * lateTolerance / (2f * span);

            GUI.color = new Color(0.25f, 0.8f, 0.55f);
            GUI.DrawTexture(
                new Rect(rect.center.x - lateWidth, rect.y,
                    earlyWidth + lateWidth, rect.height), Texture2D.whiteTexture);

            GUI.color = Color.white;
            GUI.DrawTexture(
                new Rect(rect.center.x - 1f, rect.y - 3f, 2f, rect.height + 6f),
                Texture2D.whiteTexture);

            if (currentResult == QTEResult.Pending)
                GUI.DrawTexture(
                    new Rect(rect.x + rect.width * normalised - 4f,
                        rect.y - 4f, 8f, rect.height + 8f), Texture2D.whiteTexture);

            GUI.color = previousColor;
        }
    }
}
