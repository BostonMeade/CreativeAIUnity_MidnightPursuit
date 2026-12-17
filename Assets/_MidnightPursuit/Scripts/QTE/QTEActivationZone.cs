
using UnityEngine;

namespace MidnightPursuit.QTE
{
    public class QTEActivationZone : MonoBehaviour
    {
        [Header("Timing Distances")]
        [SerializeField, Min(0f)]
        private float earlyDistance = 1.2f;

        [SerializeField, Min(0f)]
        private float lateDistance = 1.2f;

        [Header("Visual References")]
        [SerializeField]
        private Transform activationLine;

        [SerializeField]
        private Transform windowVisual;

        public float EarlyDistance => earlyDistance;
        public float LateDistance => lateDistance;

        public Transform ActivationLine =>
            activationLine;

        public Transform WindowVisual =>
            windowVisual;

        public float GetProgress(float promptX)
        {
            return transform.position.x - promptX;
        }

        public bool IsWithinWindow(float promptX)
        {
            float progress = GetProgress(promptX);

            return progress >= -earlyDistance &&
                   progress <= lateDistance;
        }

        public bool HasPassedWindow(float promptX)
        {
            return GetProgress(promptX) > lateDistance;
        }

        private void Awake()
        {
            RefreshVisuals();
        }

        private void OnValidate()
        {
            RefreshVisuals();
        }

        public void RefreshVisuals()
        {
            if (windowVisual == null)
                return;

            Vector3 scale = windowVisual.localScale;

            scale.x = earlyDistance + lateDistance;

            windowVisual.localScale = scale;

            Vector3 position =
                windowVisual.localPosition;

            position.x =
                (earlyDistance - lateDistance) * 0.5f;

            windowVisual.localPosition = position;
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 centre = transform.position;

            centre.x +=
                (earlyDistance - lateDistance) * 0.5f;

            centre.y += 3f;

            Gizmos.color = Color.green;

            Gizmos.DrawWireCube(
                centre,
                new Vector3(
                    earlyDistance + lateDistance,
                    6f,
                    0.1f
                )
            );
        }
    }
}
