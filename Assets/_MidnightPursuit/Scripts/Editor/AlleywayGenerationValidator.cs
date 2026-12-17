
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using MidnightPursuit.Core;
using MidnightPursuit.Environment;
using MidnightPursuit.Player;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Editor
{
    public static class AlleywayGenerationValidator
    {
        private static int passed;
        private static int failed;

        [MenuItem(
            "Midnight Pursuit/Validation/Milestone 3.1")]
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

            Debug.Log(
                "=== MIDNIGHT PURSUIT: MILESTONE 3.1 ==="
            );

            AlleywayGenerator generator =
                FindComponent<AlleywayGenerator>();

            ValidateGenerator(generator);
            ValidateSection(generator);
            ValidateObstacle(generator);
            ValidateRegression();

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} " +
                $"passed. {failed} failed. ==="
            );

            if (failed == 0)
                Debug.Log("Milestone 3.1 validation PASSED.");
            else
                Debug.LogError("Milestone 3.1 validation FAILED.");
        }

        private static void ValidateGenerator(
            AlleywayGenerator generator)
        {
            Check(generator != null,
                "Alleyway generator exists");

            Check(generator != null &&
                  generator.isActiveAndEnabled,
                "Generator is enabled");

            Check(generator != null &&
                  generator.SectionPrefab != null,
                "Section prefab assigned");

            Check(generator != null &&
                  generator.SectionParent != null &&
                  generator.SectionParent.name ==
                      "AlleywaySections",
                "Section parent assigned");

            Check(generator != null &&
                  generator.ObstaclePrefab != null,
                "Obstacle prefab assigned");

            Check(generator != null &&
                  generator.ObstacleParent != null &&
                  generator.ObstacleParent.name ==
                      "Obstacles",
                "Obstacle parent assigned");

            Check(generator != null &&
                  generator.QTEManager != null &&
                  generator.QTEManager ==
                      FindComponent<QTEManager>(),
                "QTE manager reference correct");

            Check(generator != null &&
                  generator.ActivationZone != null &&
                  generator.ActivationZone ==
                      FindComponent<QTEActivationZone>(),
                "Activation zone reference correct");

            Check(generator != null &&
                  generator.PlayerActions != null &&
                  generator.PlayerActions ==
                      FindComponent<PlayerActionController>(),
                "Player actions reference correct");

            Check(generator != null &&
                  generator.WorldMovement != null &&
                  generator.WorldMovement ==
                      FindComponent<WorldMovementController>(),
                "World movement reference correct");

            Check(generator != null &&
                  generator.GameManager != null &&
                  generator.GameManager ==
                      FindComponent<GameManager>(),
                "Game manager reference correct");

            Check(generator != null &&
                  generator.SectionCount == 3,
                "Three active sections configured");

            Check(generator != null &&
                  Mathf.Approximately(
                      generator.InitialCentreX, 0f),
                "Initial centre is zero");

            Check(generator != null &&
                  Mathf.Approximately(
                      generator.RecycleBoundary, -12f),
                "Recycling boundary is -12");

            Check(generator != null &&
                  generator.RandomDirections,
                "Random directions enabled");
        }

        private static void ValidateSection(
            AlleywayGenerator generator)
        {
            AlleywaySection section =
                generator != null
                    ? generator.SectionPrefab
                    : null;

            Check(section != null &&
                  PrefabUtility.IsPartOfPrefabAsset(
                      section.gameObject),
                "Section reference is a prefab asset");

            Check(section != null &&
                  Mathf.Approximately(section.Width, 18f),
                "Section width is 18");

            Check(section != null &&
                  section.GetComponentsInChildren<WorldScroller>(
                      true).Length == 0,
                "Section has no independent WorldScroller");

            Check(section != null &&
                  section.GetComponentsInChildren<LoopingScenery>(
                      true).Length == 0,
                "Section has no independent LoopingScenery");

            Transform[] points =
                section != null
                    ? section.ObstacleSpawnPoints
                    : null;

            bool validPoints =
                points != null &&
                points.Length == 2 &&
                points[0] != null &&
                points[1] != null;

            Check(points != null && points.Length == 2,
                "Two spawn points configured");

            Check(validPoints,
                "Both spawn point references assigned");

            Check(validPoints &&
                  points[0].IsChildOf(section.transform) &&
                  points[1].IsChildOf(section.transform),
                "Spawn points belong to section");

            float firstX = validPoints
                ? section.transform.InverseTransformPoint(
                    points[0].position).x
                : 0f;

            float secondX = validPoints
                ? section.transform.InverseTransformPoint(
                    points[1].position).x
                : 0f;

            Check(validPoints &&
                  Mathf.Approximately(firstX, -4.5f),
                "First spawn point X is -4.5");

            Check(validPoints &&
                  Mathf.Approximately(secondX, 4.5f),
                "Second spawn point X is 4.5");

            Check(validPoints &&
                  Mathf.Approximately(
                      secondX - firstX, 9f),
                "Internal obstacle spacing is 9");

            Check(validPoints &&
                  Mathf.Approximately(
                      section.Width -
                      (secondX - firstX), 9f),
                "Cross-section obstacle spacing is 9");

            Check(section != null &&
                  section.GetComponentsInChildren<SpriteRenderer>(
                      true).Length >= 4,
                "Section has placeholder visuals");
        }

        private static void ValidateObstacle(
            AlleywayGenerator generator)
        {
            QTEObstacle obstacle =
                generator != null
                    ? generator.ObstaclePrefab
                    : null;

            Check(obstacle != null &&
                  PrefabUtility.IsPartOfPrefabAsset(
                      obstacle.gameObject),
                "Obstacle reference is a prefab asset");

            Check(obstacle != null &&
                  obstacle.GetComponent<WorldScroller>() != null,
                "Obstacle has movement component");

            Check(obstacle != null &&
                  obstacle.ObstacleRenderer != null,
                "Obstacle visual reference retained");

            Check(obstacle != null &&
                  obstacle.PromptBackground != null,
                "Prompt background reference retained");

            Check(obstacle != null &&
                  obstacle.PromptText != null,
                "Prompt text reference retained");

            Check(generator != null &&
                  generator.ActivationZone != null &&
                  generator.ActivationZone.EarlyDistance +
                  generator.ActivationZone.LateDistance < 9f,
                "Obstacle spacing exceeds QTE window");
        }

        private static void ValidateRegression()
        {
            QTETestSpawner testSpawner =
                FindComponent<QTETestSpawner>();

            Check(testSpawner != null,
                "Temporary test spawner retained");

            Check(testSpawner != null &&
                  !testSpawner.isActiveAndEnabled,
                "Temporary test spawner disabled");

            GameObject ground = FindObject("Ground");

            Check(ground != null &&
                  !ground.activeInHierarchy,
                "Original ground disabled");

            GameObject markings =
                FindObject("GroundScenery");

            Check(markings != null &&
                  !markings.activeInHierarchy,
                "Original ground markings disabled");

            GameObject background =
                FindObject("BackgroundScenery");

            Check(background != null &&
                  background.activeInHierarchy,
                "Background parallax retained");

            WorldMovementController movement =
                FindComponent<WorldMovementController>();

            Check(movement != null &&
                  Mathf.Approximately(
                      movement.BaseSpeed, 6f),
                "Default world speed restored");

            Check(FindComponent<PlayerActionController>() != null,
                "Player action controller retained");

            Check(FindComponent<QTEActivationZone>() != null,
                "QTE activation zone retained");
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

        private static GameObject FindObject(string name)
        {
            foreach (GameObject root in
                     SceneManager.GetActiveScene()
                         .GetRootGameObjects())
            {
                foreach (Transform child in
                         root.GetComponentsInChildren<Transform>(
                             true))
                {
                    if (child.name == name)
                        return child.gameObject;
                }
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
