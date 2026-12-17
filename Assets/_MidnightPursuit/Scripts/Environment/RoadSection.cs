
using UnityEngine;

namespace MidnightPursuit.Environment
{
    public class RoadSection : MonoBehaviour
    {
        [Header("Section Configuration")]
        [SerializeField, Min(1f)]
        private float width = 18f;

        [SerializeField]
        private Transform crossingPoint;

        [SerializeField]
        private SpriteRenderer roadSurface;

        [SerializeField]
        private Transform trafficParent;

        public float Width => width;

        public Transform CrossingPoint =>
            crossingPoint;

        public SpriteRenderer RoadSurface =>
            roadSurface;

        public Transform TrafficParent =>
            trafficParent;

        public float LeftEdge =>
            transform.position.x - width * 0.5f;

        public float RightEdge =>
            transform.position.x + width * 0.5f;

        public void SetCentreX(float x)
        {
            Vector3 position = transform.position;
            position.x = x;
            transform.position = position;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;

            Gizmos.DrawWireCube(
                transform.position,
                new Vector3(width, 8f, 0.1f)
            );

            if (crossingPoint != null)
            {
                Gizmos.color = Color.yellow;

                Gizmos.DrawSphere(
                    crossingPoint.position,
                    0.2f
                );
            }
        }
    }
}
