using UnityEngine;

namespace MidnightPursuit.Environment
{
    [DisallowMultipleComponent]
    public class RoadCinematicAnchors : MonoBehaviour
    {
        [Header("Vehicle-relative anchors")]
        [SerializeField] private Transform approachPoint;
        [SerializeField] private Transform slidePoint;
        [SerializeField] private Transform landingPoint;

        [Header("Road-relative anchor")]
        [SerializeField] private Transform exitPoint;

        public Transform ApproachPoint => approachPoint;
        public Transform SlidePoint => slidePoint;
        public Transform LandingPoint => landingPoint;
        public Transform ExitPoint => exitPoint;

        public bool IsConfigured(RoadSection road)
        {
            if (road == null || road.TrafficParent == null ||
                approachPoint == null || slidePoint == null ||
                landingPoint == null || exitPoint == null)
                return false;

            return approachPoint.IsChildOf(road.TrafficParent) &&
                   slidePoint.IsChildOf(road.TrafficParent) &&
                   landingPoint.IsChildOf(road.TrafficParent) &&
                   exitPoint.IsChildOf(road.transform) &&
                   !exitPoint.IsChildOf(road.TrafficParent);
        }

        private void OnDrawGizmosSelected()
        {
            DrawPoint(approachPoint, Color.yellow);
            DrawPoint(slidePoint, Color.cyan);
            DrawPoint(landingPoint, Color.green);
            DrawPoint(exitPoint, Color.white);

            Gizmos.color = Color.green;
            DrawConnection(approachPoint, slidePoint);
            DrawConnection(slidePoint, landingPoint);
            DrawConnection(landingPoint, exitPoint);
        }

        private static void DrawPoint(Transform point, Color color)
        {
            if (point == null) return;
            Gizmos.color = color;
            Gizmos.DrawWireSphere(point.position, 0.2f);
        }

        private static void DrawConnection(Transform a, Transform b)
        {
            if (a != null && b != null)
                Gizmos.DrawLine(a.position, b.position);
        }
    }
}
