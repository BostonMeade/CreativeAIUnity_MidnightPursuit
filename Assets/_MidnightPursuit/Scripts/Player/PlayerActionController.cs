
using UnityEngine;
using MidnightPursuit.Core;
using MidnightPursuit.Environment;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Player
{
    public class PlayerActionController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private Transform playerVisual;

        [SerializeField]
        private GameManager gameManager;

        [SerializeField]
        private WorldMovementController worldMovement;

        [Header("Action Distances")]
        [SerializeField, Min(0.1f)]
        private float actionDistance = 4.5f;

        [SerializeField, Min(0.1f)]
        private float stumbleDistance = 3f;

        [Header("Jump")]
        [SerializeField, Min(0f)]
        private float jumpHeight = 1.6f;

        [Header("Duck")]
        [SerializeField, Range(0.1f, 1f)]
        private float duckHeightMultiplier = 0.45f;

        [Header("Dodge")]
        [SerializeField, Min(0f)]
        private float dodgeDistance = 0.65f;

        [SerializeField, Range(0f, 45f)]
        private float dodgeTilt = 15f;

        [Header("Stumble")]
        [SerializeField, Min(0f)]
        private float stumbleOffset = 0.4f;

        [SerializeField, Range(0f, 45f)]
        private float stumbleTilt = 25f;

        private Vector3 restingPosition;
        private Vector3 restingScale;
        private Quaternion restingRotation;

        private SpriteRenderer visualRenderer;
        private Color restingColour;

        private float travelled;
        private bool initialised;

        public PlayerAction CurrentAction
        {
            get;
            private set;
        } = PlayerAction.None;

        public bool IsPerformingAction =>
            CurrentAction != PlayerAction.None;

        public Transform PlayerVisual => playerVisual;
        public GameManager GameManager => gameManager;

        public WorldMovementController WorldMovement =>
            worldMovement;

        public float ActionDistance => actionDistance;
        public float StumbleDistance => stumbleDistance;
        public float JumpHeight => jumpHeight;

        public float DuckHeightMultiplier =>
            duckHeightMultiplier;

        public float DodgeDistance => dodgeDistance;
        public float DodgeTilt => dodgeTilt;
        public float StumbleOffset => stumbleOffset;
        public float StumbleTilt => stumbleTilt;

        private void Awake()
        {
            if (playerVisual == null)
            {
                Debug.LogError(
                    "[PlayerAction] PlayerVisual is missing.",
                    this
                );

                return;
            }

            restingPosition = playerVisual.localPosition;
            restingScale = playerVisual.localScale;
            restingRotation = playerVisual.localRotation;

            visualRenderer =
                playerVisual.GetComponent<SpriteRenderer>();

            if (visualRenderer != null)
                restingColour = visualRenderer.color;

            initialised = true;
        }

        private void Update()
        {
            if (!initialised || !IsPerformingAction)
                return;

            if (gameManager == null ||
                worldMovement == null)
            {
                ResetAction();
                return;
            }

            if (gameManager.CurrentState !=
                GameState.Running)
            {
                ResetAction();
                return;
            }

            if (gameManager.IsPaused)
                return;

            travelled +=
                worldMovement.CurrentSpeed * Time.deltaTime;

            float durationDistance =
                CurrentAction == PlayerAction.Stumble
                    ? stumbleDistance
                    : actionDistance;

            float progress = Mathf.Clamp01(
                travelled /
                Mathf.Max(0.01f, durationDistance)
            );

            ApplyPose(progress);

            if (progress >= 1f)
                ResetAction();
        }

        public static PlayerAction GetActionForDirection(
            QTEDirection direction)
        {
            switch (direction)
            {
                case QTEDirection.Up:
                    return PlayerAction.Jump;

                case QTEDirection.Down:
                    return PlayerAction.Duck;

                case QTEDirection.Left:
                    return PlayerAction.DodgeLeft;

                case QTEDirection.Right:
                    return PlayerAction.DodgeRight;

                default:
                    return PlayerAction.None;
            }
        }

        public void HandleQTEResult(
            QTEDirection direction,
            QTEResult result)
        {
            switch (result)
            {
                case QTEResult.Success:
                    PerformAction(
                        GetActionForDirection(direction)
                    );
                    break;

                case QTEResult.WrongInput:
                case QTEResult.Missed:
                    PerformAction(PlayerAction.Stumble);
                    break;
            }
        }

        public void PerformAction(PlayerAction action)
        {
            if (!initialised ||
                gameManager == null ||
                worldMovement == null ||
                gameManager.IsPaused ||
                gameManager.CurrentState !=
                    GameState.Running ||
                action == PlayerAction.None)
            {
                return;
            }

            ResetAction();

            CurrentAction = action;
            travelled = 0f;

            ApplyPose(0f);

            Debug.Log($"[PlayerAction] {action}");
        }

        private void ApplyPose(float progress)
        {
            RestorePose();

            float intensity =
                Mathf.Sin(progress * Mathf.PI);

            switch (CurrentAction)
            {
                case PlayerAction.Jump:
                    ApplyJump(intensity);
                    break;

                case PlayerAction.Duck:
                    ApplyDuck(intensity);
                    break;

                case PlayerAction.DodgeLeft:
                    ApplyDodge(-1f, intensity);
                    break;

                case PlayerAction.DodgeRight:
                    ApplyDodge(1f, intensity);
                    break;

                case PlayerAction.Stumble:
                    ApplyStumble(intensity);
                    break;
            }
        }

        private void ApplyJump(float intensity)
        {
            playerVisual.localPosition =
                restingPosition +
                Vector3.up * jumpHeight * intensity;
        }

        private void ApplyDuck(float intensity)
        {
            Vector3 scale = restingScale;

            scale.y *= Mathf.Lerp(
                1f,
                duckHeightMultiplier,
                intensity
            );

            playerVisual.localScale = scale;

            Vector3 position = restingPosition;

            position.y -=
                (restingScale.y - scale.y) * 0.5f;

            playerVisual.localPosition = position;
        }

        private void ApplyDodge(
            float direction,
            float intensity)
        {
            playerVisual.localPosition =
                restingPosition +
                Vector3.right *
                direction *
                dodgeDistance *
                intensity;

            playerVisual.localRotation =
                restingRotation *
                Quaternion.Euler(
                    0f,
                    0f,
                    -direction * dodgeTilt * intensity
                );
        }

        private void ApplyStumble(float intensity)
        {
            playerVisual.localPosition =
                restingPosition -
                Vector3.right *
                stumbleOffset *
                intensity;

            playerVisual.localRotation =
                restingRotation *
                Quaternion.Euler(
                    0f,
                    0f,
                    stumbleTilt * intensity
                );

            if (visualRenderer != null)
            {
                visualRenderer.color = Color.Lerp(
                    restingColour,
                    new Color(1f, 0.35f, 0.35f),
                    intensity
                );
            }
        }

        private void RestorePose()
        {
            if (!initialised)
                return;

            playerVisual.localPosition = restingPosition;
            playerVisual.localScale = restingScale;
            playerVisual.localRotation = restingRotation;

            if (visualRenderer != null)
                visualRenderer.color = restingColour;
        }

        public void ResetAction()
        {
            RestorePose();

            CurrentAction = PlayerAction.None;
            travelled = 0f;
        }

        private void OnDisable()
        {
            ResetAction();
        }

        [ContextMenu("Testing/Jump")]
        private void DebugJump()
        {
            PerformAction(PlayerAction.Jump);
        }

        [ContextMenu("Testing/Duck")]
        private void DebugDuck()
        {
            PerformAction(PlayerAction.Duck);
        }

        [ContextMenu("Testing/Dodge Left")]
        private void DebugDodgeLeft()
        {
            PerformAction(PlayerAction.DodgeLeft);
        }

        [ContextMenu("Testing/Dodge Right")]
        private void DebugDodgeRight()
        {
            PerformAction(PlayerAction.DodgeRight);
        }

        [ContextMenu("Testing/Stumble")]
        private void DebugStumble()
        {
            PerformAction(PlayerAction.Stumble);
        }

        [ContextMenu("Testing/Reset Action")]
        private void DebugReset()
        {
            ResetAction();
        }
    }
}
