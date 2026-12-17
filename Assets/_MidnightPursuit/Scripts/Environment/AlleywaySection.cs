
using UnityEngine;

namespace MidnightPursuit.Environment
{
    public class AlleywaySection : MonoBehaviour
    {
        [Header("Section Configuration")]
        [SerializeField, Min(1f)]
        private float width = 18f;

        [Header("Obstacle Spawn Points")]
        [SerializeField]
        private Transform[] obstacleSpawnPoints;

        public float Width => width;

        public Transform[] ObstacleSpawnPoints =>
            obstacleSpawnPoints;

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
                transform.position +
                    Vector3.up * 2f,
                new Vector3(width, 4f, 0.1f)
            );

            if (obstacleSpawnPoints == null)
                return;

            Gizmos.color = Color.yellow;

            foreach (Transform point in obstacleSpawnPoints)
            {
                if (point != null)
                {
                    Gizmos.DrawWireSphere(
                        point.position,
                        0.25f
                    );
                }
            }
        }
    }
}
