
using UnityEngine;
using MidnightPursuit.Core;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Combat
{
    public class CombatReactionController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private GameManager gameManager;

        [SerializeField]
        private Transform playerVisual;

        [SerializeField]
        private Transform criminalVisual;

        [Header("Reaction Settings")]
        [SerializeField, Min(0.01f)]
        private float reactionDuration = 0.25f;

        [SerializeField, Min(0f)]
        private float attackOffset = 0.45f;

        [SerializeField, Min(0f)]
        private float recoilOffset = 0.3f;

        [SerializeField, Min(0f)]
        private float reactionTilt = 12f;

        [SerializeField]
        private Color hitColour =
            new Color(1f, 0.45f, 0.45f);

        private Vector3 playerBasePosition;
        private Vector3 criminalBasePosition;

        private Quaternion playerBaseRotation;
        private Quaternion criminalBaseRotation;

        private Color playerBaseColour;
        private Color criminalBaseColour;

        private SpriteRenderer playerRenderer;
        private SpriteRenderer criminalRenderer;

        private bool poseCached;
        private bool reacting;
        private bool playerAttacking;

        private float elapsed;

        public GameManager GameManager => gameManager;

        public Transform PlayerVisual => playerVisual;

        public Transform CriminalVisual => criminalVisual;

        public float ReactionDuration => reactionDuration;

        public bool IsReacting => reacting;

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

            ResetReaction();
        }

        public bool CacheCombatPose()
        {
            ResetReaction();

            if (playerVisual == null ||
                criminalVisual == null)
            {
                return false;
            }

            playerRenderer =
                playerVisual.GetComponentInChildren
                    <SpriteRenderer>(true);

            criminalRenderer =
                criminalVisual.GetComponentInChildren
                    <SpriteRenderer>(true);

            if (playerRenderer == null ||
                criminalRenderer == null)
            {
                return false;
            }

            playerBasePosition =
                playerVisual.localPosition;

            criminalBasePosition =
                criminalVisual.localPosition;

            playerBaseRotation =
                playerVisual.localRotation;

            criminalBaseRotation =
                criminalVisual.localRotation;

            playerBaseColour = playerRenderer.color;

            criminalBaseColour = criminalRenderer.color;

            poseCached = true;

            return true;
        }

        public void PlayReaction(QTEResult result)
        {
            if (!poseCached ||
                gameManager == null ||
                gameManager.IsPaused ||
                gameManager.CurrentState != GameState.Combat)
            {
                return;
            }

            if (result != QTEResult.Success &&
                result != QTEResult.WrongInput &&
                result != QTEResult.Missed)
            {
                return;
            }

            RestorePose();

            playerAttacking =
                result == QTEResult.Success;

            elapsed = 0f;
            reacting = true;
        }

        private void Update()
        {
            if (!reacting ||
                gameManager == null ||
                gameManager.IsPaused)
            {
                return;
            }

            if (gameManager.CurrentState != GameState.Combat)
            {
                ResetReaction();
                return;
            }

            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / reactionDuration
            );

            float intensity =
                Mathf.Sin(progress * Mathf.PI);

            if (playerAttacking)
            {
                playerVisual.localPosition =
                    playerBasePosition +
                    Vector3.right *
                    attackOffset * intensity;

                criminalVisual.localPosition =
                    criminalBasePosition +
                    Vector3.right *
                    recoilOffset * intensity;

                playerVisual.localRotation =
                    playerBaseRotation *
                    Quaternion.Euler(
                        0f, 0f,
                        -reactionTilt * intensity
                    );

                criminalVisual.localRotation =
                    criminalBaseRotation *
                    Quaternion.Euler(
                        0f, 0f,
                        -reactionTilt * intensity
                    );

                criminalRenderer.color =
                    Color.Lerp(
                        criminalBaseColour,
                        hitColour,
                        intensity
                    );
            }
            else
            {
                criminalVisual.localPosition =
                    criminalBasePosition +
                    Vector3.left *
                    attackOffset * intensity;

                playerVisual.localPosition =
                    playerBasePosition +
                    Vector3.left *
                    recoilOffset * intensity;

                criminalVisual.localRotation =
                    criminalBaseRotation *
                    Quaternion.Euler(
                        0f, 0f,
                        reactionTilt * intensity
                    );

                playerVisual.localRotation =
                    playerBaseRotation *
                    Quaternion.Euler(
                        0f, 0f,
                        reactionTilt * intensity
                    );

                playerRenderer.color =
                    Color.Lerp(
                        playerBaseColour,
                        hitColour,
                        intensity
                    );
            }

            if (progress >= 1f)
            {
                RestorePose();
                reacting = false;
            }
        }

        private void RestorePose()
        {
            if (!poseCached)
                return;

            if (playerVisual != null)
            {
                playerVisual.localPosition =
                    playerBasePosition;

                playerVisual.localRotation =
                    playerBaseRotation;
            }

            if (criminalVisual != null)
            {
                criminalVisual.localPosition =
                    criminalBasePosition;

                criminalVisual.localRotation =
                    criminalBaseRotation;
            }

            if (playerRenderer != null)
            {
                playerRenderer.color =
                    playerBaseColour;
            }

            if (criminalRenderer != null)
            {
                criminalRenderer.color =
                    criminalBaseColour;
            }
        }

        public void ResetReaction()
        {
            RestorePose();

            reacting = false;
            poseCached = false;
            elapsed = 0f;
        }

        private void HandleStateChanged(
            GameState previous,
            GameState next)
        {
            if (previous == GameState.Combat &&
                next != GameState.Combat)
            {
                ResetReaction();
            }
        }

        private void OnValidate()
        {
            reactionDuration =
                Mathf.Max(0.01f, reactionDuration);
        }
    }
}
