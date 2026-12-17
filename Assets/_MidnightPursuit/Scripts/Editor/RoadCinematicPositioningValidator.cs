using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using MidnightPursuit.Environment;

namespace MidnightPursuit.Editor
{
    public static class RoadCinematicPositioningValidator
    {
        private static int passed;
        private static int failed;

        [MenuItem("Midnight Pursuit/Validation/Milestone 3.3.2 Positioning")]
        public static void Validate()
        {
            passed = 0;
            failed = 0;

            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Exit Play Mode first.");
                return;
            }

            if (SceneManager.GetActiveScene().name != "Gameplay")
            {
                Debug.LogError("Open Gameplay first.");
                return;
            }

            Debug.Log("=== MILESTONE 3.3.2 POSITIONING ===");

            RoadCinematicController cinematic = FindComponent<RoadCinematicController>();
            RoadCrossingController roadController =
                cinematic != null ? cinematic.RoadController : null;
            RoadSection road =
                roadController != null ? roadController.RoadPrefab : null;
            RoadCinematicAnchors anchors =
                road != null ? road.GetComponent<RoadCinematicAnchors>() : null;

            Check(cinematic != null, "Cinematic controller exists");
            Check(cinematic != null && cinematic.isActiveAndEnabled,
                "Cinematic controller enabled");
            Check(road != null, "Road prefab assigned");
            Check(anchors != null, "Road cinematic anchors component exists");
            Check(anchors != null && anchors.IsConfigured(road),
                "All anchors correctly configured");
            Check(cinematic != null && cinematic.GameplayCamera != null &&
                  cinematic.GameplayCamera.orthographic, "Orthographic camera retained");
            Check(cinematic != null && cinematic.ActivationZone != null,
                "Activation zone reference assigned");
            Check(cinematic != null && cinematic.ActivationZone != null &&
                  cinematic.ActivationZone.ActivationLine != null,
                "Activation line reference assigned");
            Check(cinematic != null && cinematic.ActivationZone != null &&
                  cinematic.ActivationZone.WindowVisual != null,
                "Activation window reference assigned");
            Check(road != null && PrefabUtility.IsPartOfPrefabAsset(road.gameObject),
                "Road reference is a prefab asset");

            ValidateAnchorPositions(road, anchors);
            ValidateMovementLogic();

            Check(roadController != null && roadController.CinematicController == cinematic,
                "Existing road transition integration retained");

            Debug.Log($"=== RESULTS: {passed}/{passed + failed} passed. {failed} failed. ===");
            if (failed == 0) Debug.Log("Cinematic positioning PASSED.");
            else Debug.LogError("Cinematic positioning FAILED.");
        }

        private static void ValidateAnchorPositions(RoadSection road, RoadCinematicAnchors anchors)
        {
            SpriteRenderer car = road != null && road.TrafficParent != null
                ? road.TrafficParent.GetComponentInChildren<SpriteRenderer>(true) : null;
            bool valid = road != null && road.CrossingPoint != null &&
                         anchors != null && anchors.IsConfigured(road) &&
                         car != null && car.sprite != null;

            Check(valid && anchors.ApproachPoint.position.x < car.bounds.min.x,
                "Approach point is before vehicle");
            Check(valid && anchors.SlidePoint.position.x >= car.bounds.min.x &&
                  anchors.SlidePoint.position.x <= car.bounds.max.x,
                "Slide point is horizontally on vehicle");
            Check(valid && anchors.LandingPoint.position.x > car.bounds.max.x,
                "Landing point is beyond vehicle");
            Check(valid && anchors.ExitPoint.position.x > anchors.LandingPoint.position.x &&
                  anchors.ExitPoint.position.x <= road.RightEdge - 0.5f,
                "Exit point is safely within road");
            Check(valid &&
                  Mathf.Abs(anchors.ApproachPoint.position.y -
                            road.CrossingPoint.position.y) < 0.05f &&
                  Mathf.Abs(anchors.LandingPoint.position.y -
                            road.CrossingPoint.position.y) < 0.05f,
                "Approach and landing align with ground");
            Check(valid && Mathf.Abs(anchors.SlidePoint.position.y -
                                     car.bounds.max.y) < 0.05f,
                "Slide point aligns with top of vehicle");
            Check(valid && Mathf.Abs(anchors.ExitPoint.position.y -
                                     road.CrossingPoint.position.y) < 0.05f,
                "Exit point aligns with ground");
        }

        private static void ValidateMovementLogic()
        {
            Check(Mathf.Approximately(RoadCinematicController.EvaluateActionProgress(
                1f, 0.75f, 2f, false), 0f), "Pending QTE prevents action movement");
            Check(Mathf.Approximately(RoadCinematicController.EvaluateActionProgress(
                0.75f, 0.75f, 2f, true), 0f), "Movement starts at QTE resolution");
            Check(Mathf.Approximately(RoadCinematicController.EvaluateActionProgress(
                1.375f, 0.75f, 2f, true), 0.5f), "Action progress advances correctly");
            Check(Mathf.Approximately(RoadCinematicController.EvaluateActionProgress(
                2f, 0.75f, 2f, true), 1f), "Resolved action reaches endpoint");
            Check(Mathf.Approximately(RoadCinematicController.ClampCameraX(
                17f, 0f, -6f, 12f, 8f), 4f), "Camera is restricted by road right edge");
            Check(Mathf.Approximately(RoadCinematicController.ClampCameraX(
                0f, 0f, -6f, 12f, 8f), 0f), "Initial camera position is preserved");
        }

        private static T FindComponent<T>() where T : Component
        {
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                T component = root.GetComponentInChildren<T>(true);
                if (component != null) return component;
            }
            return null;
        }

        private static void Check(bool condition, string message)
        {
            if (condition) { passed++; Debug.Log($"[PASS] {message}"); }
            else { failed++; Debug.LogError($"[FAIL] {message}"); }
        }
    }
}
