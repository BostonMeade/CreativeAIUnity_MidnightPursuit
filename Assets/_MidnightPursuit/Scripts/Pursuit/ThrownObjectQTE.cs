
using System;
using UnityEngine;
using MidnightPursuit.Core;
using MidnightPursuit.QTE;
using MidnightPursuit.Player;
using MidnightPursuit.Environment;

namespace MidnightPursuit.Pursuit
{
    public class ThrownObjectQTE : MonoBehaviour
    {
        [Header("Visual References")]
        [SerializeField]
        private Transform objectVisual;

        [SerializeField]
        private Transform activationPrompt;

        [SerializeField]
        private SpriteRenderer promptBackground;

        [SerializeField]
        private TextMesh promptText;

        [Serializable]
        public sealed class ArtworkEntry
        {
            public string displayName;
            public Sprite sprite;
            [Min(0.01f)] public float worldWidth = 0.5f;
            [Min(0.01f)] public float worldHeight = 0.5f;
        }

        [Header("Thrown Object Artwork")]
        [SerializeField] private SpriteRenderer artworkRenderer;
        [SerializeField] private ArtworkEntry[] artwork = new ArtworkEntry[0];

        private static readonly System.Random artworkRandom = new System.Random();
        public SpriteRenderer ArtworkRenderer => artworkRenderer;
        public ArtworkEntry[] Artwork => artwork;
        public string SelectedArtworkName { get; private set; }

        public static bool IsValidArtwork(ArtworkEntry entry)
        {
            return entry != null && entry.sprite != null &&
                entry.worldWidth > 0f && entry.worldHeight > 0f &&
                !float.IsInfinity(entry.worldWidth) &&
                !float.IsInfinity(entry.worldHeight) &&
                entry.sprite.bounds.size.x > 0f &&
                entry.sprite.bounds.size.y > 0f;
        }

        private void ConfigureArtwork()
        {
            if (artworkRenderer == null || artwork == null ||
                artworkRenderer.transform != objectVisual)
                return;

            int count = 0;
            foreach (ArtworkEntry entry in artwork)
                if (IsValidArtwork(entry)) count++;

            if (count == 0) return;
            int selected = artworkRandom.Next(count);
            foreach (ArtworkEntry entry in artwork)
            {
                if (!IsValidArtwork(entry)) continue;
                if (selected-- != 0) continue;

                artworkRenderer.sprite = entry.sprite;
                artworkRenderer.color = Color.white;
                Vector3 size = entry.sprite.bounds.size;
                Vector3 scale = objectVisual.localScale;
                // Dimensions are relative to the prefab parent (unit scale expected).
                scale.x = entry.worldWidth / size.x;
                scale.y = entry.worldHeight / size.y;
                objectVisual.localScale = scale;
                SelectedArtworkName = entry.displayName;
                return;
            }
        }

        [Header("Presentation")]
        [SerializeField]
        private Color pendingColour = Color.white;

        [SerializeField]
        private Color activeColour = Color.yellow;

        [SerializeField]
        private Color successColour = Color.green;

        [SerializeField]
        private Color failureColour = Color.red;

        private GameManager gameManager;
        private WorldMovementController worldMovement;
        private QTEManager qteManager;
        private QTEActivationZone activationZone;
        private PlayerActionController playerActions;
        private PursuitDistanceController pursuit;
        private Transform player;

        private QTEChallenge ownedChallenge;

        private Vector3 launchPosition;
        private float launchWorldDistance;
        private float targetWorldDistance;
        private float arcHeight;
        private float cleanupDistance;
        private float resolvedWorldDistance;

        private bool initialised;
        private bool resolved;
        private bool cancelled;

        public bool IsResolved => resolved;

        public bool IsInitialised => initialised;

        public QTEDirection RequiredDirection
        {
            get;
            private set;
        }

        public QTEResult Result
        {
            get;
            private set;
        } = QTEResult.Pending;

        public float TargetWorldDistance =>
            targetWorldDistance;

        public Transform ActivationPrompt =>
            activationPrompt;

        public Transform ObjectVisual =>
            objectVisual;

        public SpriteRenderer PromptBackground =>
            promptBackground;

        public TextMesh PromptText =>
            promptText;

        public event Action<ThrownObjectQTE, QTEResult>
            OnResolved;

        public bool Initialise(
            QTEDirection direction,
            Vector3 origin,
            float targetDistance,
            float throwArcHeight,
            float objectCleanupDistance,
            GameManager game,
            WorldMovementController movement,
            QTEManager manager,
            QTEActivationZone zone,
            PlayerActionController actions,
            PursuitDistanceController pursuitController,
            Transform playerTransform)
        {
            if (initialised ||
                game == null ||
                movement == null ||
                manager == null ||
                zone == null ||
                actions == null ||
                pursuitController == null ||
                playerTransform == null ||
                objectVisual == null ||
                activationPrompt == null ||
                promptBackground == null ||
                promptText == null)
            {
                return false;
            }

            if (targetDistance <=
                movement.DistanceTravelled)
            {
                return false;
            }

            gameManager = game;
            worldMovement = movement;
            qteManager = manager;
            activationZone = zone;
            playerActions = actions;
            pursuit = pursuitController;
            player = playerTransform;

            RequiredDirection = direction;

            launchPosition = origin;
            launchWorldDistance =
                movement.DistanceTravelled;

            targetWorldDistance = targetDistance;

            arcHeight =
                Mathf.Max(0f, throwArcHeight);

            cleanupDistance =
                Mathf.Max(0.1f, objectCleanupDistance);

            Result = QTEResult.Pending;
            resolved = false;
            cancelled = false;
            initialised = true;

            transform.position = origin;

            objectVisual.position = origin;

            ConfigureArtwork();
            ConfigurePromptRendering();

            promptText.text =
                GetDirectionArrow(direction);

            promptBackground.color =
                pendingColour;

            UpdatePromptPosition();

            return true;
        }

        private void Update()
        {
            if (!initialised)
                return;

            if (gameManager.IsGameOver ||
                gameManager.CurrentState !=
                    GameState.Running)
            {
                CancelAndDestroy();
                return;
            }

            if (gameManager.IsPaused)
                return;

            UpdatePromptPosition();
            UpdateObjectPosition();

            if (resolved)
            {
                if (worldMovement.DistanceTravelled -
                    resolvedWorldDistance >=
                    cleanupDistance)
                {
                    Destroy(gameObject);
                }

                return;
            }

            UpdateChallenge();
        }

        private void UpdatePromptPosition()
        {
            float remainingDistance =
                targetWorldDistance -
                worldMovement.DistanceTravelled;

            Vector3 position =
                activationPrompt.position;

            position.x =
                activationZone.transform.position.x +
                remainingDistance;

            position.y =
                objectVisual.position.y + 0.8f;

            activationPrompt.position = position;
        }

        private void UpdateObjectPosition()
        {
            float currentDistance =
                worldMovement.DistanceTravelled;

            float flightDistance =
                targetWorldDistance -
                launchWorldDistance;

            float progress = Mathf.Clamp01(
                (currentDistance -
                 launchWorldDistance) /
                Mathf.Max(0.01f, flightDistance)
            );

            Vector3 destination =
                new Vector3(
                    player.position.x,
                    player.position.y + 1f,
                    launchPosition.z
                );

            Vector3 position = Vector3.Lerp(
                launchPosition,
                destination,
                progress
            );

            position.y +=
                Mathf.Sin(progress * Mathf.PI) *
                arcHeight;

            if (currentDistance >
                targetWorldDistance)
            {
                position.x -=
                    currentDistance -
                    targetWorldDistance;
            }

            objectVisual.position = position;

            objectVisual.localRotation =
                Quaternion.Euler(
                    0f,
                    0f,
                    -progress * 360f
                );
        }

        private void UpdateChallenge()
        {
            float progress =
                activationZone.GetProgress(
                    activationPrompt.position.x
                );

            if (ownedChallenge != null)
            {
                promptBackground.color =
                    qteManager.IsWithinActiveWindow
                        ? activeColour
                        : pendingColour;

                return;
            }

            if (progress >
                activationZone.LateDistance)
            {
                Resolve(QTEResult.Missed);
                return;
            }

            if (!activationZone.IsWithinWindow(
                    activationPrompt.position.x))
            {
                return;
            }

            if (qteManager.HasActiveChallenge)
                return;

            bool started =
                qteManager.StartPositionQTE(
                    RequiredDirection,
                    activationPrompt,
                    activationZone.transform,
                    activationZone.EarlyDistance,
                    activationZone.LateDistance
                );

            if (!started)
                return;

            ownedChallenge =
                qteManager.ActiveChallenge;

            if (ownedChallenge != null)
            {
                ownedChallenge.OnResolved +=
                    HandleChallengeResolved;
            }

            promptBackground.color =
                activeColour;
        }

        private void HandleChallengeResolved(
            QTEChallenge challenge,
            QTEResult result)
        {
            if (challenge != ownedChallenge)
                return;

            ReleaseChallenge();

            Resolve(result);
        }

        private void Resolve(QTEResult result)
        {
            if (resolved || cancelled)
                return;

            resolved = true;
            Result = result;

            resolvedWorldDistance =
                worldMovement.DistanceTravelled;

            if (result == QTEResult.Cancelled)
            {
                Destroy(gameObject);
                return;
            }

            playerActions.HandleQTEResult(
                RequiredDirection,
                result
            );

            float modifier =
                pursuit.CalculateObstacleModifier(
                    result
                );

            pursuit.ApplyDistanceModifier(
                modifier,
                $"Thrown object: {result}"
            );

            if (result == QTEResult.Success)
            {
                promptText.text = "OK";
                promptBackground.color =
                    successColour;
            }
            else
            {
                promptText.text = "X";
                promptBackground.color =
                    failureColour;
            }

            Debug.Log(
                $"[ThrownObject] Resolved: {result}"
            );

            OnResolved?.Invoke(this, result);
        }

        private void ReleaseChallenge()
        {
            if (ownedChallenge == null)
                return;

            ownedChallenge.OnResolved -=
                HandleChallengeResolved;

            ownedChallenge = null;
        }

        public void CancelAndDestroy()
        {
            if (cancelled)
                return;

            cancelled = true;

            QTEChallenge challenge =
                ownedChallenge;

            ReleaseChallenge();

            if (challenge != null &&
                !challenge.IsResolved)
            {
                challenge.Cancel();
            }

            if (!resolved)
            {
                Result = QTEResult.Cancelled;
            }

            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            QTEChallenge challenge =
                ownedChallenge;

            ReleaseChallenge();

            if (challenge != null &&
                !challenge.IsResolved)
            {
                challenge.Cancel();
            }
        }

        private void ConfigurePromptRendering()
        {
            if (promptText == null ||
                promptBackground == null)
            {
                return;
            }

            activationPrompt.gameObject.SetActive(true);

            promptBackground.gameObject.SetActive(true);
            promptBackground.enabled = true;

            promptText.gameObject.SetActive(true);

            // Ensure the text is centred over the background.
            promptText.transform.localPosition =
                new Vector3(0f, 0f, -0.05f);

            promptText.transform.localRotation =
                Quaternion.identity;

            promptText.anchor = TextAnchor.MiddleCenter;
            promptText.alignment = TextAlignment.Center;

            // Ensure sufficient contrast.
            promptText.color = Color.black;

            MeshRenderer textRenderer =
                promptText.GetComponent<MeshRenderer>();

            if (textRenderer != null)
            {
                textRenderer.enabled = true;

                // Render the text above the prompt background.
                textRenderer.sortingLayerID =
                    promptBackground.sortingLayerID;

                textRenderer.sortingOrder =
                    promptBackground.sortingOrder + 1;
            }
            else
            {
                Debug.LogError(
                    "[ThrownObject] Missing text MeshRenderer.",
                    promptText
                );
            }
        }

        public static string GetDirectionArrow(
            QTEDirection direction)
        {
            switch (direction)
            {
                case QTEDirection.Up:
                    return "\u2191";

                case QTEDirection.Down:
                    return "\u2193";

                case QTEDirection.Left:
                    return "\u2190";

                case QTEDirection.Right:
                    return "\u2192";

                default:
                    return "?";
            }
        }
    }
}
