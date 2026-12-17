
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace MidnightPursuit.Editor
{
    public static class PlayerCameraValidator
    {
        private static int passed;
        private static int failed;

        private const float Tolerance = 0.01f;

        [MenuItem("Midnight Pursuit/Validation/Milestone 1.1")]
        public static void Validate()
        {
            passed = 0;
            failed = 0;

            Debug.Log(
                "=== MIDNIGHT PURSUIT: MILESTONE 1.1 ==="
            );

            Scene scene = SceneManager.GetActiveScene();

            if (scene.name != "Gameplay")
            {
                Debug.LogError(
                    "Open the Gameplay scene before validation."
                );
                return;
            }

            ValidateCamera();
            ValidateSortingLayers();
            ValidatePlayer();
            ValidateGround();
            ValidateCriminal();
            ValidateQTEPoint();

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} passed. " +
                $"{failed} failed. ==="
            );

            if (failed == 0)
            {
                Debug.Log(
                    "Milestone 1.1 automated validation PASSED."
                );
            }
            else
            {
                Debug.LogError(
                    "Milestone 1.1 automated validation FAILED."
                );
            }
        }

        private static void ValidateCamera()
        {
            Camera camera = Camera.main;

            Check(camera != null, "Main Camera exists");

            if (camera == null)
                return;

            Check(
                camera.orthographic,
                "Camera is orthographic"
            );

            Check(
                Mathf.Abs(camera.orthographicSize - 4.5f)
                    < Tolerance,
                "Camera size is 4.5"
            );

            Check(
                Approximately(
                    camera.transform.position,
                    new Vector3(0f, 0f, -10f)
                ),
                "Camera position is correct"
            );

            Check(
                Quaternion.Angle(
                    camera.transform.rotation,
                    Quaternion.identity
                ) < Tolerance,
                "Camera rotation is correct"
            );
        }

        private static void ValidateSortingLayers()
        {
            string[] requiredLayers =
            {
                "Background",
                "Environment",
                "Obstacles",
                "Characters",
                "Foreground",
                "QTE"
            };

            SortingLayer[] existingLayers = SortingLayer.layers;

            int previousIndex = -1;
            bool correctOrder = true;

            foreach (string requiredLayer in requiredLayers)
            {
                int index = System.Array.FindIndex(
                    existingLayers,
                    layer => layer.name == requiredLayer
                );

                Check(
                    index >= 0,
                    $"Sorting layer exists: {requiredLayer}"
                );

                if (index < 0 || index <= previousIndex)
                    correctOrder = false;

                previousIndex = index;
            }

            Check(
                correctOrder,
                "Sorting layers are in the correct order"
            );
        }

        private static void ValidatePlayer()
        {
            GameObject player = FindSceneObject("Player");

            Check(player != null, "Player root exists");

            if (player == null)
                return;

            Check(
                Approximately(
                    player.transform.position,
                    new Vector3(-5.5f, -2.5f, 0f)
                ),
                "Player root position is correct"
            );

            Check(
                player.activeInHierarchy,
                "Player is active"
            );

            Transform visual = player.transform.Find("PlayerVisual");

            Check(visual != null, "PlayerVisual exists");

            if (visual == null)
                return;

            Check(
                Approximately(
                    visual.localPosition,
                    new Vector3(0f, 1f, 0f)
                ),
                "PlayerVisual offset is correct"
            );

            Check(
                Approximately(
                    visual.localScale,
                    new Vector3(1f, 2f, 1f)
                ),
                "PlayerVisual scale is correct"
            );

            SpriteRenderer renderer =
                visual.GetComponent<SpriteRenderer>();

            Check(
                renderer != null && renderer.sprite != null,
                "PlayerVisual has a valid sprite"
            );

            Check(
                renderer != null &&
                renderer.sortingLayerName == "Characters",
                "Player uses Characters sorting layer"
            );
        }

        private static void ValidateGround()
        {
            GameObject ground = FindSceneObject("Ground");

            Check(ground != null, "Ground exists");

            if (ground == null)
                return;

            Check(
                Approximately(
                    ground.transform.position,
                    new Vector3(0f, -3.5f, 0f)
                ),
                "Ground position is correct"
            );

            Check(
                Approximately(
                    ground.transform.lossyScale,
                    new Vector3(20f, 2f, 1f)
                ),
                "Ground scale is correct"
            );

            SpriteRenderer renderer =
                ground.GetComponent<SpriteRenderer>();

            Check(
                renderer != null && renderer.sprite != null,
                "Ground has a valid sprite"
            );

            Check(
                renderer != null &&
                renderer.sortingLayerName == "Environment",
                "Ground uses Environment sorting layer"
            );

            Check(
                renderer != null &&
                Mathf.Abs(renderer.bounds.max.y + 2.5f)
                    < Tolerance,
                "Ground surface is at Y = -2.5"
            );
        }

        private static void ValidateCriminal()
        {
            GameObject criminal = FindSceneObject("Criminal");

            Check(criminal != null, "Criminal root exists");

            if (criminal == null)
                return;

            Check(
                Approximately(
                    criminal.transform.position,
                    new Vector3(5.5f, -2.5f, 0f)
                ),
                "Criminal position is correct"
            );

            Check(
                !criminal.activeSelf,
                "Criminal is disabled initially"
            );

            Transform visual =
                criminal.transform.Find("CriminalVisual");

            Check(
                visual != null,
                "CriminalVisual exists"
            );

            if (visual == null)
                return;

            SpriteRenderer renderer =
                visual.GetComponent<SpriteRenderer>();

            Check(
                renderer != null && renderer.sprite != null,
                "CriminalVisual has a valid sprite"
            );

            Check(
                renderer != null &&
                renderer.sortingLayerName == "Characters",
                "Criminal uses Characters sorting layer"
            );
        }

        private static void ValidateQTEPoint()
        {
            GameObject point =
                FindSceneObject("QTEActivationPoint");

            Check(
                point != null,
                "QTE activation point exists"
            );

            if (point == null)
                return;

            Check(
                Approximately(
                    point.transform.position,
                    new Vector3(-3.5f, -2.5f, 0f)
                ),
                "QTE activation point position is correct"
            );
        }

        private static GameObject FindSceneObject(string objectName)
        {
            Scene scene = SceneManager.GetActiveScene();

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                Transform[] children =
                    root.GetComponentsInChildren<Transform>(true);

                foreach (Transform child in children)
                {
                    if (child.name == objectName)
                        return child.gameObject;
                }
            }

            return null;
        }

        private static bool Approximately(Vector3 a, Vector3 b)
        {
            return Vector3.Distance(a, b) < Tolerance;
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
