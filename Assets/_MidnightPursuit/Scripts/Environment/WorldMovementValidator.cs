
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using MidnightPursuit.Environment;

namespace MidnightPursuit.Editor
{
    public static class WorldMovementValidator
    {
        private static int passed;
        private static int failed;

        [MenuItem("Midnight Pursuit/Validation/Milestone 1.2")]
        public static void Validate()
        {
            passed = 0;
            failed = 0;

            if (EditorApplication.isPlaying)
            {
                Debug.LogError("Exit Play Mode before validation.");
                return;
            }

            if (SceneManager.GetActiveScene().name != "Gameplay")
            {
                Debug.LogError("Open the Gameplay scene.");
                return;
            }

            Debug.Log("=== MIDNIGHT PURSUIT: MILESTONE 1.2 ===");

            GameObject controllerObject =
                FindSceneObject("WorldMovementController");

            WorldMovementController controller =
                controllerObject != null
                ? controllerObject.GetComponent<WorldMovementController>()
                : null;

            Check(controllerObject != null,
                "WorldMovementController object exists");

            Check(controller != null,
                "WorldMovementController component exists");

            Check(controllerObject != null &&
                  controllerObject.activeInHierarchy,
                "Movement controller is active");

            Check(controller != null &&
                  Mathf.Approximately(controller.BaseSpeed, 6f),
                "Base speed is 6");

            Check(controller != null &&
                  Mathf.Approximately(controller.SpeedMultiplier, 1f),
                "Speed multiplier is 1");

            SerializedObject settings = controller != null
                ? new SerializedObject(controller)
                : null;

            SerializedProperty startMoving =
                settings?.FindProperty("startMoving");

            Check(startMoving != null && startMoving.boolValue,
                "Movement starts automatically");

            ValidateScenery(
                "BackgroundScenery", "Building_", 4,
                0.35f, controller);

            ValidateScenery(
                "GroundScenery", "Marking_", 6,
                1f, controller);

            ValidateTestObject(controller);
            ValidateStationaryObject("Player");
            ValidateStationaryObject("Main Camera");
            ValidateStationaryObject("QTEActivationPoint");
            ValidateStationaryObject("Ground");

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} passed. " +
                $"{failed} failed. ==="
            );

            if (failed == 0)
                Debug.Log("Milestone 1.2 automated validation PASSED.");
            else
                Debug.LogError("Milestone 1.2 automated validation FAILED.");
        }

        private static void ValidateScenery(
            string groupName,
            string objectPrefix,
            int expectedCount,
            float expectedMultiplier,
            WorldMovementController controller)
        {
            GameObject group = FindSceneObject(groupName);

            Check(group != null, $"{groupName} exists");

            Check(group != null &&
                  group.transform.childCount == expectedCount,
                $"{groupName} contains {expectedCount} objects");

            for (int i = 1; i <= expectedCount; i++)
            {
                string objectName = $"{objectPrefix}{i:00}";

                Transform child = group != null
                    ? group.transform.Find(objectName)
                    : null;

                LoopingScenery scenery = child != null
                    ? child.GetComponent<LoopingScenery>()
                    : null;

                Check(scenery != null,
                    $"{objectName} has LoopingScenery");

                Check(scenery != null &&
                      controller != null &&
                      scenery.MovementController == controller,
                    $"{objectName} references movement controller");

                Check(scenery != null &&
                      Mathf.Approximately(
                          scenery.MovementMultiplier,
                          expectedMultiplier),
                    $"{objectName} movement multiplier is correct");

                Check(scenery != null &&
                      Mathf.Approximately(scenery.LeftBoundary, -12f) &&
                      Mathf.Approximately(scenery.LoopDistance, 24f),
                    $"{objectName} loop settings are correct");

                Check(child != null &&
                      child.GetComponent<WorldScroller>() == null,
                    $"{objectName} has no duplicate movement component");
            }
        }

        private static void ValidateTestObject(
            WorldMovementController controller)
        {
            GameObject testObject =
                FindSceneObject("MovementTestObject");

            WorldScroller scroller = testObject != null
                ? testObject.GetComponent<WorldScroller>()
                : null;

            Check(testObject != null,
                "MovementTestObject exists");

            Check(scroller != null,
                "Test object has WorldScroller");

            Check(scroller != null &&
                  controller != null &&
                  scroller.MovementController == controller,
                "Test object references movement controller");

            Check(scroller != null &&
                  Mathf.Approximately(scroller.MovementMultiplier, 1f),
                "Test object movement multiplier is correct");

            Check(testObject != null &&
                  testObject.GetComponent<LoopingScenery>() == null,
                "Test object does not use looping movement");

            Check(testObject != null && !testObject.activeSelf,
                "Test object is disabled after testing");
        }

        private static void ValidateStationaryObject(string objectName)
        {
            GameObject target = FindSceneObject(objectName);

            Check(target != null &&
                  target.GetComponent<WorldScroller>() == null &&
                  target.GetComponent<LoopingScenery>() == null,
                $"{objectName} has no scrolling component");
        }

        private static GameObject FindSceneObject(string objectName)
        {
            foreach (GameObject root in
                     SceneManager.GetActiveScene().GetRootGameObjects())
            {
                foreach (Transform child in
                         root.GetComponentsInChildren<Transform>(true))
                {
                    if (child.name == objectName)
                        return child.gameObject;
                }
            }

            return null;
        }

        private static void Check(bool condition, string message)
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
