
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using MidnightPursuit.Core;
using MidnightPursuit.Environment;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Editor
{
    public static class QTEPresentationValidator
    {
        private static int passed;
        private static int failed;

        [MenuItem("Midnight Pursuit/Validation/Milestone 2.2")]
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
                Debug.LogError("Open the Gameplay scene.");
                return;
            }

            Debug.Log(
                "=== MIDNIGHT PURSUIT: MILESTONE 2.2 ==="
            );

            ValidateActivationZone();
            ValidateSpawner();
            ValidatePrefab();
            ValidatePositionLogic();
            ValidateRegression();

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} passed. " +
                $"{failed} failed. ==="
            );

            if (failed == 0)
                Debug.Log("Milestone 2.2 automated validation PASSED.");
            else
                Debug.LogError("Milestone 2.2 automated validation FAILED.");
        }

        private static void ValidateActivationZone()
        {
            QTEActivationZone zone =
                FindComponent<QTEActivationZone>();

            Check(zone != null,
                "Activation zone exists");

            Check(zone != null &&
                  zone.isActiveAndEnabled,
                "Activation zone is active");

            Check(zone != null &&
                  zone.gameObject.name == "QTEActivationPoint",
                "Zone uses existing activation point");

            Check(zone != null &&
                  Mathf.Approximately(
                      zone.transform.position.x, -3.5f),
                "Activation line X is -3.5");

            Check(zone != null &&
                  Mathf.Approximately(
                      zone.EarlyDistance, 1.2f),
                "Early distance is 1.2");

            Check(zone != null &&
                  Mathf.Approximately(
                      zone.LateDistance, 1.2f),
                "Late distance is 1.2");

            Transform line =
                zone != null ? zone.ActivationLine : null;

            Transform window =
                zone != null ? zone.WindowVisual : null;

            Check(line != null,
                "Activation line reference assigned");

            Check(window != null,
                "Activation window reference assigned");

            Check(line != null &&
                  line.parent == zone.transform,
                "Line is a child of activation point");

            Check(window != null &&
                  window.parent == zone.transform,
                "Window is a child of activation point");

            Check(window != null &&
                  Mathf.Approximately(
                      window.localScale.x, 2.4f),
                "Window width is 2.4 units");

            SpriteRenderer lineRenderer =
                line != null
                    ? line.GetComponent<SpriteRenderer>()
                    : null;

            SpriteRenderer windowRenderer =
                window != null
                    ? window.GetComponent<SpriteRenderer>()
                    : null;

            Check(lineRenderer != null &&
                  lineRenderer.sortingLayerName == "QTE",
                "Line uses QTE sorting layer");

            Check(windowRenderer != null &&
                  windowRenderer.sortingLayerName == "QTE",
                "Window uses QTE sorting layer");

            Check(lineRenderer != null &&
                  windowRenderer != null &&
                  lineRenderer.sortingOrder >
                      windowRenderer.sortingOrder,
                "Line renders above window");
        }

        private static void ValidateSpawner()
        {
            QTETestSpawner spawner =
                FindComponent<QTETestSpawner>();

            Check(spawner != null,
                "Test spawner exists");

            Check(spawner != null &&
                  spawner.isActiveAndEnabled,
                "Test spawner is active");

            Check(spawner != null &&
                  spawner.ObstaclePrefab != null,
                "Obstacle prefab assigned");

            Check(spawner != null &&
                  spawner.ObstacleParent != null &&
                  spawner.ObstacleParent.name == "Obstacles",
                "Obstacle parent assigned correctly");

            Check(spawner != null &&
                  spawner.QTEManager != null &&
                  spawner.QTEManager ==
                      FindComponent<QTEManager>(),
                "Spawner references QTEManager");

            Check(spawner != null &&
                  spawner.ActivationZone != null &&
                  spawner.ActivationZone ==
                      FindComponent<QTEActivationZone>(),
                "Spawner references activation zone");

            Check(spawner != null &&
                  spawner.WorldMovement != null &&
                  spawner.WorldMovement ==
                      FindComponent<WorldMovementController>(),
                "Spawner references world movement");

            Check(spawner != null &&
                  spawner.GameManager != null &&
                  spawner.GameManager ==
                      FindComponent<GameManager>(),
                "Spawner references GameManager");

            Check(spawner != null &&
                  Mathf.Approximately(
                      spawner.SpawnSpacing, 9f),
                "Spawn spacing is 9 units");

            Check(spawner != null &&
                  spawner.SpawnPosition.x > 8f,
                "Obstacles spawn beyond camera right edge");

            Check(spawner != null &&
                  spawner.AutoSpawn,
                "Automatic spawning enabled");

            Check(spawner != null &&
                  spawner.ActivationZone != null &&
                  spawner.SpawnSpacing >
                      spawner.ActivationZone.EarlyDistance +
                      spawner.ActivationZone.LateDistance,
                "Spawn spacing prevents overlapping windows");
        }

        private static void ValidatePrefab()
        {
            const string path =
                "Assets/_MidnightPursuit/Prefabs/Obstacles/" +
                "Obstacle_QTE_Test.prefab";

            GameObject prefab =
                AssetDatabase.LoadAssetAtPath<GameObject>(
                    path
                );

            QTEObstacle obstacle =
                prefab != null
                    ? prefab.GetComponent<QTEObstacle>()
                    : null;

            Check(prefab != null,
                "Obstacle prefab exists");

            Check(obstacle != null,
                "Prefab has QTEObstacle");

            Check(prefab != null &&
                  prefab.GetComponent<WorldScroller>() != null,
                "Prefab has WorldScroller");

            Check(prefab != null &&
                  prefab.GetComponent<LoopingScenery>() == null,
                "Prefab has no looping movement component");

            Check(obstacle != null &&
                  obstacle.ObstacleRenderer != null,
                "Obstacle visual assigned");

            Check(obstacle != null &&
                  obstacle.PromptBackground != null,
                "Prompt background assigned");

            Check(obstacle != null &&
                  obstacle.PromptText != null,
                "Prompt text assigned");

            Check(obstacle != null &&
                  obstacle.PromptBackground != null &&
                  obstacle.PromptBackground.sortingLayerName ==
                      "QTE",
                "Prompt uses QTE sorting layer");

            Check(obstacle != null &&
                  obstacle.ObstacleRenderer != null &&
                  obstacle.ObstacleRenderer.sortingLayerName ==
                      "Obstacles",
                "Obstacle uses Obstacles sorting layer");

            Check(obstacle != null &&
                  obstacle.PromptBackground != null &&
                  obstacle.PromptBackground.transform.IsChildOf(
                      prefab.transform),
                "Prompt belongs to moving obstacle");

            Check(obstacle != null &&
                  obstacle.PromptText != null &&
                  obstacle.PromptText.transform.IsChildOf(
                      prefab.transform),
                "Prompt text belongs to moving obstacle");

            Check(obstacle != null &&
                  obstacle.PromptBackground != null &&
                  Mathf.Approximately(
                      obstacle.PromptBackground.transform.position.x,
                      prefab.transform.position.x),
                "Prompt is horizontally aligned with obstacle");

            QTETestSpawner spawner =
                FindComponent<QTETestSpawner>();

            Check(spawner != null &&
                  obstacle != null &&
                  spawner.ObstaclePrefab == obstacle,
                "Spawner uses correct prefab");
        }

        private static void ValidatePositionLogic()
        {
            QTEChallenge challenge =
                new QTEChallenge(
                    QTEDirection.Up, 0f, 1.2f, 1.2f
                );

            Check(!challenge.IsWithinWindow(-2f),
                "Position before window is invalid");

            Check(challenge.IsWithinWindow(-1.2f),
                "Early spatial boundary is valid");

            Check(challenge.IsWithinWindow(0f),
                "Activation line position is valid");

            Check(challenge.IsWithinWindow(1.2f),
                "Late spatial boundary is valid");

            Check(!challenge.IsWithinWindow(2f),
                "Position after window is invalid");

            challenge.SubmitInput(
                QTEDirection.Up, -2f
            );

            Check(challenge.Result == QTEResult.Pending,
                "Early spatial input is ignored");

            challenge.SubmitInput(
                QTEDirection.Up, 0f
            );

            Check(challenge.Result == QTEResult.Success,
                "Correct spatial input succeeds");

            challenge.Tick(3f);

            Check(challenge.Result == QTEResult.Success,
                "Success cannot be overwritten");

            QTEChallenge wrong =
                new QTEChallenge(
                    QTEDirection.Up, 0f, 1.2f, 1.2f
                );

            wrong.SubmitInput(
                QTEDirection.Down, 0f
            );

            Check(wrong.Result == QTEResult.WrongInput,
                "Incorrect spatial input fails");

            QTEChallenge missed =
                new QTEChallenge(
                    QTEDirection.Up, 0f, 1.2f, 1.2f
                );

            missed.Tick(1.3f);

            Check(missed.Result == QTEResult.Missed,
                "Passing spatial window causes Missed");

            QTEActivationZone zone =
                FindComponent<QTEActivationZone>();

            float x = zone != null
                ? zone.transform.position.x
                : 0f;

            Check(zone != null &&
                  Mathf.Approximately(
                      zone.GetProgress(x), 0f),
                "Zone calculates zero at activation line");

            Check(zone != null &&
                  zone.IsWithinWindow(x),
                "Zone accepts activation line position");

            Check(zone != null &&
                  !zone.IsWithinWindow(x + 2f),
                "Zone rejects early position");

            Check(zone != null &&
                  zone.HasPassedWindow(x - 2f),
                "Zone detects passed position");

            Check(QTEObstacle.GetArrow(
                      QTEDirection.Up) == "\u2191",
                "Up prompt is correct");

            Check(QTEObstacle.GetArrow(
                      QTEDirection.Down) == "\u2193",
                "Down prompt is correct");

            Check(QTEObstacle.GetArrow(
                      QTEDirection.Left) == "\u2190",
                "Left prompt is correct");

            Check(QTEObstacle.GetArrow(
                      QTEDirection.Right) == "\u2192",
                "Right prompt is correct");
        }

        private static void ValidateRegression()
        {
            QTEManager manager =
                FindComponent<QTEManager>();

            SerializedObject settings =
                manager != null
                    ? new SerializedObject(manager)
                    : null;

            SerializedProperty overlay =
                settings?.FindProperty("showDebugOverlay");

            Check(overlay != null &&
                  !overlay.boolValue,
                "Old debug overlay is disabled");

            Check(manager != null &&
                  manager.InputManager != null,
                "Existing input integration retained");

            Check(manager != null &&
                  manager.GameManager != null,
                "Existing game state integration retained");

            QTEChallenge timed =
                new QTEChallenge(
                    QTEDirection.Right,
                    10f, 0.2f, 0.2f
                );

            timed.SubmitInput(
                QTEDirection.Right, 10f
            );

            Check(timed.Result == QTEResult.Success,
                "Original timed QTE logic still works");

            WorldMovementController movement =
                FindComponent<WorldMovementController>();

            Check(movement != null &&
                  Mathf.Approximately(
                      movement.BaseSpeed, 6f),
                "Default world speed restored");

            QTEActivationZone zone =
                FindComponent<QTEActivationZone>();

            Check(zone != null &&
                  zone.GetComponent<WorldScroller>() == null &&
                  zone.GetComponent<LoopingScenery>() == null,
                "Activation point remains stationary");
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
