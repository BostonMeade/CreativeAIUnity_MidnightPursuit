
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using MidnightPursuit.Core;
using MidnightPursuit.Environment;

namespace MidnightPursuit.Editor
{
    public static class GameStateValidator
    {
        private static int passed;
        private static int failed;

        [MenuItem("Midnight Pursuit/Validation/Milestone 1.3")]
        public static void Validate()
        {
            passed = 0;
            failed = 0;

            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError(
                    "Exit Play Mode before validation."
                );
                return;
            }

            if (SceneManager.GetActiveScene().name != "Gameplay")
            {
                Debug.LogError(
                    "Open the Gameplay scene before validation."
                );
                return;
            }

            Debug.Log(
                "=== MIDNIGHT PURSUIT: MILESTONE 1.3 ==="
            );

            ValidateConfiguration();
            ValidateStateDefinitions();
            ValidateTransitions();

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} passed. " +
                $"{failed} failed. ==="
            );

            if (failed == 0)
            {
                Debug.Log(
                    "Milestone 1.3 automated validation PASSED."
                );
            }
            else
            {
                Debug.LogError(
                    "Milestone 1.3 automated validation FAILED."
                );
            }
        }

        private static void ValidateConfiguration()
        {
            GameObject managerObject =
                FindSceneObject("GameManager");

            GameManager manager = managerObject != null
                ? managerObject.GetComponent<GameManager>()
                : null;

            GameObject movementObject =
                FindSceneObject("WorldMovementController");

            WorldMovementController movement =
                movementObject != null
                ? movementObject.GetComponent<WorldMovementController>()
                : null;

            Check(
                managerObject != null,
                "GameManager object exists"
            );

            Check(
                manager != null,
                "GameManager component exists"
            );

            Check(
                manager != null && manager.isActiveAndEnabled,
                "GameManager is active and enabled"
            );

            Check(
                movement != null,
                "WorldMovementController exists"
            );

            Check(
                movement != null && movement.isActiveAndEnabled,
                "WorldMovementController is active and enabled"
            );

            Check(
                manager != null &&
                movement != null &&
                manager.WorldMovement == movement,
                "World movement reference is assigned correctly"
            );

            Check(
                manager != null &&
                manager.CurrentState == GameState.Running,
                "Initial state is Running"
            );

            Check(
                manager != null && !manager.IsPaused,
                "Game is not paused initially"
            );

            Check(
                manager != null &&
                Mathf.Approximately(
                    manager.ElapsedPursuitTime, 0f),
                "Initial pursuit timer is zero"
            );

            int managerCount = 0;

            foreach (GameObject root in
                     SceneManager.GetActiveScene().GetRootGameObjects())
            {
                managerCount +=
                    root.GetComponentsInChildren<GameManager>(
                        true
                    ).Length;
            }

            Check(
                managerCount == 1,
                "Exactly one GameManager exists"
            );
        }

        private static void ValidateStateDefinitions()
        {
            Check(
                Enum.GetValues(typeof(GameState)).Length == 6,
                "Exactly six gameplay states are defined"
            );
        }

        private static void ValidateTransitions()
        {
            GameState[] states =
            {
                GameState.Running,
                GameState.RoadCrossing,
                GameState.Combat,
                GameState.Apprehension,
                GameState.Victory,
                GameState.Defeat
            };

            // Rows represent the current state.
            // Columns represent the requested next state.
            bool[,] expected =
            {
                { false, true,  true,  false, false, true  },
                { true,  false, false, false, false, true  },
                { true,  false, false, true,  false, false },
                { true,  false, false, false, true,  false },
                { false, false, false, false, false, false },
                { false, false, false, false, false, false }
            };

            for (int from = 0; from < states.Length; from++)
            {
                for (int to = 0; to < states.Length; to++)
                {
                    bool actual = GameManager.CanTransition(
                        states[from],
                        states[to]
                    );

                    bool shouldAllow = expected[from, to];

                    Check(
                        actual == shouldAllow,
                        $"{states[from]} -> {states[to]}: " +
                        $"{(shouldAllow ? "Allowed" : "Rejected")}"
                    );
                }
            }
        }

        private static GameObject FindSceneObject(
            string objectName)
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
