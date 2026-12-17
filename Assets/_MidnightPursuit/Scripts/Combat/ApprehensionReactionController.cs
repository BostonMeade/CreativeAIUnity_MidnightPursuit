
using UnityEngine;
using MidnightPursuit.Core;

namespace MidnightPursuit.Combat
{
    public class ApprehensionReactionController :
        MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private GameManager gameManager;

        [SerializeField]
        private Transform playerVisual;

        [SerializeField]
        private Transform criminalVisual;

        [Header("Struggle Settings")]
        [SerializeField, Min(0f)]
        private float approachOffset = 0.65f;

        [SerializeField, Min(0f)]
        private float struggleAmplitude = 0.08f;

        [SerializeField, Min(0f)]
        private float struggleFrequency = 8f;

        [SerializeField, Min(0f)]
        private float struggleTilt = 8f;

        [SerializeField, Min(0.01f)]
        private float approachDuration = 0.25f;

        [SerializeField, Min(0f)]
        private float pressPulseOffset = 0.12f;

        [SerializeField, Min(0.01f)]
        private float pressPulseDuration = 0.15f;

        private Vector3 playerBasePosition;
        private Vector3 criminalBasePosition;

        private Quaternion playerBaseRotation;
        private Quaternion criminalBaseRotation;

        private bool poseCached;
        private bool struggling;

        private float elapsed;
        private float pulseRemaining;
        private float progress;

        public GameManager GameManager =>
            gameManager;

        public Transform PlayerVisual =>
            playerVisual;

        public Transform CriminalVisual =>
            criminalVisual;

        public float ApproachOffset =>
            approachOffset;

        public float ApproachDuration =>
            approachDuration;

        public bool IsStruggling =>
            struggling;

        public bool IsRestrained
        {
            get;
            private set;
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

            ResetPose();
        }

        public bool BeginStruggle()
        {
            ResetPose();

            if (playerVisual == null ||
                criminalVisual == null ||
                playerVisual == criminalVisual)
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

            poseCached = true;
            struggling = true;

            elapsed = 0f;
            progress = 0f;
            pulseRemaining = 0f;

            return true;
        }

        public void SetProgress(float normalised)
        {
            progress = Mathf.Clamp01(normalised);
        }

        public void PlayPressPulse()
        {
            if (!struggling ||
                gameManager == null ||
                gameManager.IsPaused)
            {
                return;
            }

            pulseRemaining = pressPulseDuration;
        }

        private void LateUpdate()
        {
            if (!struggling ||
                gameManager == null ||
                gameManager.IsPaused ||
                gameManager.CurrentState !=
                    GameState.Apprehension)
            {
                return;
            }

            elapsed += Time.deltaTime;

            pulseRemaining = Mathf.Max(
                0f,
                pulseRemaining - Time.deltaTime
            );

            float approach = Mathf.SmoothStep(
                0f,
                1f,
                Mathf.Clamp01(
                    elapsed / approachDuration
                )
            );

            float resistance =
                Mathf.Lerp(1f, 0.25f, progress);

            float wave = Mathf.Sin(
                elapsed *
                struggleFrequency *
                Mathf.PI * 2f
            );

            float shake =
                wave *
                struggleAmplitude *
                resistance *
                approach;

            float pulse =
                pulseRemaining /
                pressPulseDuration *
                pressPulseOffset;

            playerVisual.localPosition =
                playerBasePosition +
                Vector3.right *
                (approachOffset * approach +
                 shake + pulse);

            criminalVisual.localPosition =
                criminalBasePosition +
                Vector3.left *
                (approachOffset * approach - shake);

            playerVisual.localRotation =
                playerBaseRotation *
                Quaternion.Euler(
                    0f,
                    0f,
                    (-struggleTilt +
                     wave * 3f * resistance) *
                    approach
                );

            criminalVisual.localRotation =
                criminalBaseRotation *
                Quaternion.Euler(
                    0f,
                    0f,
                    (struggleTilt -
                     wave * 4f * resistance) *
                    approach
                );
        }

        public void SetRestrainedPose()
        {
            if (!poseCached)
                return;

            struggling = false;
            IsRestrained = true;

            playerVisual.localPosition =
                playerBasePosition +
                Vector3.right * approachOffset;

            criminalVisual.localPosition =
                criminalBasePosition +
                Vector3.left * approachOffset;

            playerVisual.localRotation =
                playerBaseRotation *
                Quaternion.Euler(0f, 0f, -4f);

            criminalVisual.localRotation =
                criminalBaseRotation *
                Quaternion.Euler(0f, 0f, 12f);
        }

        public void ResetPose()
        {
            if (poseCached)
            {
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
            }

            poseCached = false;
            struggling = false;
            IsRestrained = false;

            elapsed = 0f;
            progress = 0f;
            pulseRemaining = 0f;
        }

        private void HandleStateChanged(
            GameState previous,
            GameState next)
        {
            if (next != GameState.Apprehension &&
                next != GameState.Victory)
            {
                ResetPose();
            }
        }

        private void OnValidate()
        {
            approachDuration =
                Mathf.Max(0.01f, approachDuration);

            pressPulseDuration =
                Mathf.Max(0.01f, pressPulseDuration);
        }
    }
}
