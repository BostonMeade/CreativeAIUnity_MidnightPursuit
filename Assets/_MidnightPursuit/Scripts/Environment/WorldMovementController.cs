
using UnityEngine;

namespace MidnightPursuit.Environment
{
    public class WorldMovementController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField, Min(0f)]
        private float baseSpeed = 6f;

        [SerializeField, Min(0f)]
        private float speedMultiplier = 1f;

        [SerializeField]
        private bool startMoving = true;

        public float BaseSpeed => baseSpeed;
        public float SpeedMultiplier => speedMultiplier;

        public bool IsMoving { get; private set; }

        public float DistanceTravelled { get; private set; }

        public float CurrentSpeed =>
            IsMoving ? baseSpeed * speedMultiplier : 0f;

        private void Awake()
        {
            IsMoving = startMoving;
            DistanceTravelled = 0f;
        }

        private void Update()
        {
            DistanceTravelled += CurrentSpeed * Time.deltaTime;
        }

        public void PauseMovement()
        {
            IsMoving = false;
        }

        public void ResumeMovement()
        {
            IsMoving = true;
        }

        public void SetBaseSpeed(float speed)
        {
            baseSpeed = Mathf.Max(0f, speed);
        }

        public void SetSpeedMultiplier(float multiplier)
        {
            speedMultiplier = Mathf.Max(0f, multiplier);
        }

        public void ResetDistance()
        {
            DistanceTravelled = 0f;
        }

        [ContextMenu("Pause Movement")]
        private void DebugPause()
        {
            PauseMovement();
        }

        [ContextMenu("Resume Movement")]
        private void DebugResume()
        {
            ResumeMovement();
        }
    }
}
