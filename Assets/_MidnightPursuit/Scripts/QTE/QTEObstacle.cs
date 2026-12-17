
using UnityEngine;
using MidnightPursuit.Core;
using MidnightPursuit.Environment;

namespace MidnightPursuit.QTE
{
    [RequireComponent(typeof(WorldScroller))]
    public class QTEObstacle : MonoBehaviour
    {
        [Header("Visual References")]
        [SerializeField]
        private SpriteRenderer obstacleRenderer;

        [SerializeField]
        private SpriteRenderer promptBackground;

        [SerializeField]
        private TextMesh promptText;

        [Header("Feedback Colours")]
        [SerializeField]
        private Color pendingColour =
            new Color(0.85f, 0.87f, 0.9f);

        [SerializeField]
        private Color activeColour =
            new Color(0.4f, 0.95f, 0.85f);

        [SerializeField]
        private Color successColour =
            new Color(0.25f, 0.85f, 0.4f);

        [SerializeField]
        private Color failureColour =
            new Color(0.95f, 0.3f, 0.3f);

        [Header("Lifecycle")]
        [SerializeField]
        private float cleanupX = -10f;

        private QTEManager qteManager;
        private QTEActivationZone activationZone;
        private GameManager gameManager;

        private QTEChallenge ownedChallenge;

        private bool initialised;
        private bool resolved;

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

        public SpriteRenderer ObstacleRenderer =>
            obstacleRenderer;

        public SpriteRenderer PromptBackground =>
            promptBackground;

        public TextMesh PromptText =>
            promptText;

        public bool IsResolved => resolved;

        public void Initialise(
            QTEDirection direction,
            QTEManager manager,
            QTEActivationZone zone,
            WorldMovementController movement,
            GameManager game)
        {
            RequiredDirection = direction;

            qteManager = manager;
            activationZone = zone;
            gameManager = game;

            GetComponent<WorldScroller>()
                .Initialise(movement);

            GetComponent<WorldScroller>()
                .SetMovementMultiplier(1f);

            initialised = true;

            resolved = false;
            Result = QTEResult.Pending;

            ownedChallenge = null;

            if (promptText != null)
                promptText.text = GetArrow(direction);
            if (promptText != null)
            {
                MeshRenderer textRenderer =
                    promptText.GetComponent<MeshRenderer>();

                if (textRenderer != null)
                {
                    textRenderer.sortingLayerName = "QTE";
                    textRenderer.sortingOrder = 4;
                }
            }

            SetPromptColour(pendingColour);
        }

        private void Update()
        {
            if (!initialised)
                return;

            if (gameManager == null ||
                gameManager.IsPaused)
            {
                return;
            }

            if (transform.position.x < cleanupX)
            {
                Destroy(gameObject);
                return;
            }

            if (resolved)
                return;

            if (gameManager.CurrentState !=
                GameState.Running)
            {
                return;
            }

            float promptX =
                promptBackground.transform.position.x;

            if (ownedChallenge != null)
            {
                if (!ownedChallenge.IsResolved)
                {
                    SetPromptColour(
                        activationZone.IsWithinWindow(promptX)
                            ? activeColour
                            : pendingColour
                    );
                }

                return;
            }

            if (activationZone.HasPassedWindow(promptX))
            {
                ResolveLocally(QTEResult.Missed);
                return;
            }

            if (activationZone.IsWithinWindow(promptX))
            {
                bool started =
                    qteManager.StartPositionQTE(
                        RequiredDirection,
                        promptBackground.transform,
                        activationZone.transform,
                        activationZone.EarlyDistance,
                        activationZone.LateDistance
                    );

                if (started)
                {
                    ownedChallenge =
                        qteManager.ActiveChallenge;

                    if (ownedChallenge != null)
                    {
                        ownedChallenge.OnResolved +=
                            HandleResolution;
                    }

                    SetPromptColour(activeColour);
                }
            }
        }

        private void HandleResolution(
            QTEChallenge challenge,
            QTEResult result)
        {
            challenge.OnResolved -= HandleResolution;

            ownedChallenge = null;

            ResolveLocally(result);
        }

        private void ResolveLocally(QTEResult result)
        {
            if (resolved)
                return;

            resolved = true;
            Result = result;

            switch (result)
            {
                case QTEResult.Success:
                    SetPromptColour(successColour);

                    if (promptText != null)
                        promptText.text = "OK";

                    break;

                case QTEResult.WrongInput:
                case QTEResult.Missed:
                    SetPromptColour(failureColour);

                    if (promptText != null)
                        promptText.text = "X";

                    break;

                case QTEResult.Cancelled:
                    SetPromptColour(Color.gray);

                    if (promptText != null)
                        promptText.text = "-";

                    break;
            }

            Debug.Log(
                $"[QTEObstacle] {RequiredDirection}: {result}"
            );
        }

        private void SetPromptColour(Color colour)
        {
            if (promptBackground != null)
                promptBackground.color = colour;
        }

        public static string GetArrow(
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


        private void OnDestroy()
        {
            if (ownedChallenge != null)
            {
                QTEChallenge challenge = ownedChallenge;

                challenge.OnResolved -= HandleResolution;

                ownedChallenge = null;

                if (!challenge.IsResolved)
                    challenge.Cancel();
            }
        }
    }
}
