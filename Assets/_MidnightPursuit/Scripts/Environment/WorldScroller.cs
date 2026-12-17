
using UnityEngine;

namespace MidnightPursuit.Environment
{
    public class WorldScroller : MonoBehaviour
    {
        [SerializeField]
        private WorldMovementController movementController;

        [SerializeField, Min(0f)]
        private float movementMultiplier = 1f;

        public WorldMovementController MovementController =>
            movementController;

        public float MovementMultiplier =>
            movementMultiplier;

        private void Update()
        {
            if (movementController == null)
                return;

            float movement =
                movementController.CurrentSpeed *
                movementMultiplier *
                Time.deltaTime;

            transform.position += Vector3.left * movement;
        }

        public void Initialise(
            WorldMovementController controller)
        {
            movementController = controller;
        }

        public void SetMovementMultiplier(float multiplier)
        {
            movementMultiplier = Mathf.Max(0f, multiplier);
        }
    }
}
