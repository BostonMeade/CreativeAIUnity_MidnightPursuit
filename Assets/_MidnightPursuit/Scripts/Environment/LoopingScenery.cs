
using UnityEngine;

namespace MidnightPursuit.Environment
{
    public class LoopingScenery : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField]
        private WorldMovementController movementController;

        [SerializeField, Min(0f)]
        private float movementMultiplier = 1f;

        [Header("Loop Settings")]
        [SerializeField]
        private float leftBoundary = -12f;

        [SerializeField, Min(0.01f)]
        private float loopDistance = 24f;

        public WorldMovementController MovementController =>
            movementController;

        public float MovementMultiplier =>
            movementMultiplier;

        public float LeftBoundary => leftBoundary;

        public float LoopDistance => loopDistance;

        private void Update()
        {
            if (movementController == null ||
                loopDistance <= 0f)
            {
                return;
            }

            Vector3 position = transform.position;

            position.x -=
                movementController.CurrentSpeed *
                movementMultiplier *
                Time.deltaTime;

            if (position.x <= leftBoundary)
            {
                float overshoot =
                    leftBoundary - position.x;

                position.x =
                    leftBoundary +
                    loopDistance -
                    Mathf.Repeat(overshoot, loopDistance);
            }

            transform.position = position;
        }
    }
}
