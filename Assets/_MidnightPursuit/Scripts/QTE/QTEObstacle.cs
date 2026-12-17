
using UnityEngine;
using MidnightPursuit.Core;
using MidnightPursuit.Environment;
using MidnightPursuit.Player;
using System;

namespace MidnightPursuit.QTE
{
    [RequireComponent(typeof(WorldScroller))]
    public class QTEObstacle : MonoBehaviour
    {
        private GameManager gameManager;
        private PlayerActionController playerActions;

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

        private QTEChallenge ownedChallenge;

        private bool initialised;
        private bool resolved;

        public static event Action<QTEObstacle, QTEResult>
    OnObstacleResolved;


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

        public ObstacleDefinition Definition
        {
            get;
            private set;
        }

        public Transform ActivationPrompt =>
    promptBackground.transform;

        public void Initialise(
            ObstacleDefinition definition,
            QTEManager manager,
            QTEActivationZone zone,
            WorldMovementController movement,
            GameManager game,
            PlayerActionController actions = null)
        {
            if (definition == null)
            {
                Debug.LogError(
                    "[QTEObstacle] Missing obstacle definition.",
                    this
                );

                Destroy(gameObject);
                return;
            }

            Initialise(
                definition.RequiredDirection,
                manager,
                zone,
                movement,
                game,
                actions
            );

            Definition = definition;

            ApplyObstacleDefinition(definition);

            gameObject.name =
                $"Obstacle_{definition.DisplayName}";
        }

        private void ApplyObstacleDefinition(
            ObstacleDefinition definition)
        {
            if (obstacleRenderer != null)
            {
                if (definition.ObstacleSprite != null)
                {
                    obstacleRenderer.sprite =
                        definition.ObstacleSprite;
                }

                obstacleRenderer.color =
                    definition.ObstacleColour;

                Transform visual =
                    obstacleRenderer.transform;

                Vector3 scale = visual.localScale;

                Sprite sprite = obstacleRenderer.sprite;

                float spriteWidth = sprite != null
                    ? Mathf.Max(0.01f, sprite.bounds.size.x)
                    : 1f;

                float spriteHeight = sprite != null
                    ? Mathf.Max(0.01f, sprite.bounds.size.y)
                    : 1f;

                scale.x =
                    definition.Dimensions.x / spriteWidth;

                scale.y =
                    definition.Dimensions.y / spriteHeight;

                visual.localScale = scale;

                Vector3 position = new Vector3(
                    0f,
                    definition.CentreHeight,
                    0f
                );

                // Account for sprites with non-centred pivots.
                if (sprite != null)
                {
                    position.x -=
                        sprite.bounds.center.x * scale.x;

                    position.y -=
                        sprite.bounds.center.y * scale.y;
                }

                visual.localPosition = position;
            }

            if (promptBackground != null)
            {
                Transform prompt =
                    promptBackground.transform.parent;

                if (prompt != null && prompt != transform)
                {
                    Vector3 position = prompt.localPosition;

                    position.x = 0f;
                    position.y = definition.PromptHeight;

                    prompt.localPosition = position;
                }
            }
        }



        public void Initialise(
    QTEDirection direction,
    QTEManager manager,
    QTEActivationZone zone,
    WorldMovementController movement,
    GameManager game,
    PlayerActionController actions = null)
        {
            gameManager = game;
            playerActions = actions;
            Definition = null;
            RequiredDirection = direction;
            ConfigureObstacleVisual(direction);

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


        private void ConfigureObstacleVisual(
            QTEDirection direction)
        {
            if (obstacleRenderer == null)
                return;

            Transform visual = obstacleRenderer.transform;

            switch (direction)
            {
                case QTEDirection.Up:
                    visual.localPosition =
                        new Vector3(0f, 0.4f, 0f);

                    visual.localScale =
                        new Vector3(1.2f, 0.8f, 1f);

                    obstacleRenderer.color =
                        new Color(0.47f, 0.51f, 0.58f);

                    break;

                case QTEDirection.Down:
                    visual.localPosition =
                        new Vector3(0f, 1.8f, 0f);

                    visual.localScale =
                        new Vector3(1.8f, 0.5f, 1f);

                    obstacleRenderer.color =
                        new Color(0.56f, 0.48f, 0.36f);

                    break;

                case QTEDirection.Left:
                    visual.localPosition =
                        new Vector3(0f, 0.75f, 0f);

                    visual.localScale =
                        new Vector3(0.7f, 1.5f, 1f);

                    obstacleRenderer.color =
                        new Color(0.40f, 0.55f, 0.60f);

                    break;

                case QTEDirection.Right:
                    visual.localPosition =
                        new Vector3(0f, 0.75f, 0f);

                    visual.localScale =
                        new Vector3(0.7f, 1.5f, 1f);

                    obstacleRenderer.color =
                        new Color(0.60f, 0.45f, 0.48f);

                    break;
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

            if (playerActions != null)
            {
                playerActions.HandleQTEResult(
                    RequiredDirection,
                    result
                );
            }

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

            OnObstacleResolved?.Invoke(this, Result);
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
