
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using MidnightPursuit.Core;
using MidnightPursuit.Environment;
using MidnightPursuit.Player;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Editor
{
    public static class RoadGenerationValidator
    {
        private static int passed;
        private static int failed;

        [MenuItem(
            "Midnight Pursuit/Validation/Milestone 3.3.1")]
        public static void Validate()
        {
            passed = 0;
            failed = 0;

            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Exit Play Mode first.");
                return;
            }

            if (SceneManager.GetActiveScene().name !=
                "Gameplay")
            {
                Debug.LogError("Open Gameplay first.");
                return;
            }

            Debug.Log(
                "=== MIDNIGHT PURSUIT: MILESTONE 3.3.1 ==="
            );

            RoadCrossingController controller =
                FindComponent<RoadCrossingController>();

            ValidateController(controller);
            ValidateSettings(controller);
            ValidatePrefab(controller);
            ValidateIntegration(controller);

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} " +
                $"passed. {failed} failed. ==="
            );

            if (failed == 0)
            {
                Debug.Log(
                    "Milestone 3.3.1 validation PASSED."
                );
            }
            else
            {
                Debug.LogError(
                    "Milestone 3.3.1 validation FAILED."
                );
            }
        }

        private static void ValidateController(
            RoadCrossingController controller)
        {
            Check(controller != null,
                "Road controller exists");

            Check(controller != null &&
                  controller.isActiveAndEnabled,
                "Road controller enabled");

            Check(controller != null &&
                  controller.RoadPrefab != null,
                "Road prefab assigned");

            Check(controller != null &&
                  controller.RoadParent != null,
                "Road parent assigned");

            Check(controller != null &&
                  controller.AlleywayGenerator != null,
                "Alleyway generator assigned");

            Check(controller != null &&
                  controller.WorldMovement != null,
                "World movement assigned");

            Check(controller != null &&
                  controller.GameManager != null,
                "Game manager assigned");

            Check(controller != null &&
                  controller.QTEManager != null,
                "QTE manager assigned");

            Check(controller != null &&
                  controller.Player != null,
                "Player root assigned");

            Check(controller != null &&
                  controller.Player != null &&
                  controller.Player.GetComponent<
                      PlayerActionController>() != null,
                "Player action controller retained");

            Check(controller != null &&
                  controller.RoadParent != null &&
                  controller.RoadParent.childCount == 0,
                "No permanent road scene instances");
        }

        private static void ValidateSettings(
            RoadCrossingController controller)
        {
            Check(controller != null &&
                  Mathf.Approximately(
                      controller.FirstRoadDelay, 20f),
                "First road delay is 20 seconds");

            Check(controller != null &&
                  Mathf.Approximately(
                      controller.MinimumRoadInterval, 20f),
                "Minimum interval is 20 seconds");

            Check(controller != null &&
                  Mathf.Approximately(
                      controller.MaximumRoadInterval, 35f),
                "Maximum interval is 35 seconds");

            Check(controller != null &&
                  controller.MaximumRoadInterval >=
                      controller.MinimumRoadInterval,
                "Road interval range is valid");

            Check(controller != null &&
                  Mathf.Approximately(
                      controller.PlaceholderCrossingDuration,
                      4f),
                "Placeholder duration is four seconds");

            Check(controller != null &&
                  controller.CurrentPhase ==
                      RoadCrossingPhase.Inactive,
                "Initial road phase is Inactive");
        }

        private static void ValidatePrefab(
            RoadCrossingController controller)
        {
            RoadSection road =
                controller != null
                    ? controller.RoadPrefab
                    : null;

            Check(road != null &&
                  PrefabUtility.IsPartOfPrefabAsset(
                      road.gameObject),
                "Road reference is a prefab asset");

            Check(road != null &&
                  Mathf.Approximately(road.Width, 18f),
                "Road width is 18 units");

            Check(road != null &&
                  road.CrossingPoint != null,
                "Crossing point assigned");

            Check(road != null &&
                  road.CrossingPoint != null &&
                  road.CrossingPoint.IsChildOf(
                      road.transform),
                "Crossing point belongs to road");

            Check(road != null &&
                  road.CrossingPoint != null &&
                  Mathf.Abs(
                      road.CrossingPoint.position.x -
                      road.transform.position.x +
                      road.Width * 0.5f -
                      0.5f) < 0.01f,
                "Crossing point near left kerb");

            Check(road != null &&
                  road.RoadSurface != null &&
                  road.RoadSurface.sprite != null,
                "Road surface sprite assigned");

            Check(road != null &&
                  road.TrafficParent != null,
                "Traffic parent assigned");

            Check(road != null &&
                  road.TrafficParent != null &&
                  road.TrafficParent
                      .GetComponentInChildren<
                          SpriteRenderer>(true) != null,
                "Traffic placeholder exists");

            Check(road != null &&
                  road.GetComponentsInChildren<
                      WorldScroller>(true).Length == 0,
                "Road has no duplicate world scrollers");

            Check(road != null &&
                  road.GetComponentsInChildren<
                      LoopingScenery>(true).Length == 0,
                "Road has no looping scenery scripts");

            Check(road != null &&
                  road.transform.localScale ==
                      Vector3.one,
                "Road root has unit scale");

            Check(road != null &&
                  road.RoadSurface != null &&
                  Mathf.Abs(
                      road.RoadSurface.bounds.size.x -
                      road.Width) < 0.01f,
                "Road surface matches section width");
        }

        private static void ValidateIntegration(
            RoadCrossingController controller)
        {
            AlleywayGenerator generator =
                controller != null
                    ? controller.AlleywayGenerator
                    : null;

            RoadSection road =
                controller != null
                    ? controller.RoadPrefab
                    : null;

            AlleywaySection section =
                generator != null
                    ? generator.SectionPrefab
                    : null;

            Transform floor =
                section != null
                    ? section.transform.Find(
                        "AlleywayFloor")
                    : null;

            SpriteRenderer floorRenderer =
                floor != null
                    ? floor.GetComponent<SpriteRenderer>()
                    : null;

            bool validSurfaces =
                road != null &&
                road.RoadSurface != null &&
                road.RoadSurface.sprite != null &&
                section != null &&
                floorRenderer != null &&
                floorRenderer.sprite != null;

            float alleywayTop = validSurfaces
                ? floorRenderer.bounds.max.y -
                    section.transform.position.y
                : 0f;

            float roadTop = validSurfaces
                ? road.RoadSurface.bounds.max.y -
                    road.transform.position.y
                : 0f;

            Check(validSurfaces,
                "Both environment surfaces exist");

            Check(validSurfaces &&
                  Mathf.Abs(alleywayTop - roadTop) < 0.01f,
                "Road and alleyway surfaces align");

            Check(validSurfaces &&
                  controller.Player != null &&
                  Mathf.Abs(
                      controller.Player.position.y -
                      roadTop) < 0.01f,
                "Player standing height preserved");

            Check(validSurfaces &&
                  road.CrossingPoint != null &&
                  Mathf.Abs(
                      road.CrossingPoint.position.y -
                      road.transform.position.y -
                      roadTop) < 0.01f,
                "Crossing point aligns with road surface");

            Check(generator != null &&
                  generator.SectionCount == 3,
                "Three alleyway sections retained");

            Check(generator != null &&
                  generator.ObstacleDefinitions != null &&
                  generator.ObstacleDefinitions.Length == 4,
                "Four obstacle definitions retained");

            Check(generator != null &&
                  !generator.IsRoadApproaching,
                "Alleyway generator initially unrestricted");

            Check(controller != null &&
                  controller.WorldMovement != null &&
                  Mathf.Approximately(
                      controller.WorldMovement.BaseSpeed,
                      6f),
                "Default world speed retained");

            Check(GameManager.CanTransition(
                      GameState.Running,
                      GameState.RoadCrossing),
                "Running can enter RoadCrossing");

            Check(GameManager.CanTransition(
                      GameState.RoadCrossing,
                      GameState.Running),
                "RoadCrossing can return to Running");

            Check(GameManager.CanTransition(
                      GameState.RoadCrossing,
                      GameState.Defeat),
                "RoadCrossing supports future defeat");

            QTETestSpawner testSpawner =
                FindComponent<QTETestSpawner>();

            Check(testSpawner != null &&
                  !testSpawner.isActiveAndEnabled,
                "Temporary QTE spawner remains disabled");
        }

        private static T FindComponent<T>()
            where T : Component
        {
            foreach (GameObject root in
                     SceneManager.GetActiveScene()
                         .GetRootGameObjects())
            {
                T component =
                    root.GetComponentInChildren<T>(true);

                if (component != null)
                    return component;
            }

            return null;
        }

        private static void Check(
            bool condition,
            string message)
        {
            if (condition)
            {
                passed++;
                Debug.Log($"[PASS] {message}");
            }
            else
            {
                failed++;
                Debug.LogError($"[FAIL] {message}");
            }
        }
    }
}
