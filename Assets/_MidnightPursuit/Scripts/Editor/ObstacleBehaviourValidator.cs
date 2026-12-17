
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using MidnightPursuit.Core;
using MidnightPursuit.Environment;
using MidnightPursuit.Player;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Editor
{
    public static class ObstacleBehaviourValidator
    {
        private static int passed;
        private static int failed;

        [MenuItem(
            "Midnight Pursuit/Validation/Milestone 3.2")]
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
                "=== MIDNIGHT PURSUIT: MILESTONE 3.2 ==="
            );

            AlleywayGenerator generator =
                FindComponent<AlleywayGenerator>();

            ValidateGenerator(generator);
            ValidateDefinitions(generator);
            ValidateGroundAlignment(generator);
            ValidatePrefab(generator);
            ValidateRegression();

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} " +
                $"passed. {failed} failed. ==="
            );

            if (failed == 0)
                Debug.Log("Milestone 3.2 validation PASSED.");
            else
                Debug.LogError(
                    "Milestone 3.2 validation FAILED."
                );
        }

        private static void ValidateGenerator(
            AlleywayGenerator generator)
        {
            Check(generator != null,
                "Alleyway generator exists");

            Check(generator != null &&
                  generator.isActiveAndEnabled,
                "Alleyway generator is enabled");

            Check(generator != null &&
                  generator.ObstaclePrefab != null,
                "Obstacle prefab assigned");

            Check(generator != null &&
                  generator.SectionPrefab != null,
                "Section prefab assigned");

            Check(generator != null &&
                  generator.ObstacleDefinitions != null &&
                  generator.ObstacleDefinitions.Length == 4,
                "Four obstacle definitions configured");

            Check(generator != null &&
                  generator.RandomDirections,
                "Random selection enabled");
        }

        private static void ValidateDefinitions(
            AlleywayGenerator generator)
        {
            ObstacleDefinition[] definitions =
                generator != null
                    ? generator.ObstacleDefinitions
                    : null;

            HashSet<QTEDirection> directions =
                new HashSet<QTEDirection>();

            HashSet<ObstacleDefinition> uniqueDefinitions =
                new HashSet<ObstacleDefinition>();

            for (int i = 0; i < 4; i++)
            {
                ObstacleDefinition definition =
                    definitions != null &&
                    i < definitions.Length
                        ? definitions[i]
                        : null;

                string prefix = $"Definition {i + 1}";

                Check(definition != null,
                    $"{prefix}: assigned");

                Check(definition != null &&
                      AssetDatabase.Contains(definition),
                    $"{prefix}: stored as an asset");

                Check(definition != null &&
                      !string.IsNullOrWhiteSpace(
                          definition.DisplayName),
                    $"{prefix}: display name assigned");

                Check(definition != null &&
                      definition.HasValidDimensions,
                    $"{prefix}: dimensions valid");

                Check(definition != null &&
                      definition.BottomHeight >= 0f,
                    $"{prefix}: non-negative elevation");

                Check(definition != null &&
                      definition.HasPromptClearance(0.425f),
                    $"{prefix}: prompt clears obstacle");

                Check(definition != null &&
                      definition.RequiredDirection ==
                          (QTEDirection)i,
                    $"{prefix}: expected direction");

                if (definition != null)
                {
                    directions.Add(
                        definition.RequiredDirection
                    );

                    uniqueDefinitions.Add(definition);
                }
            }

            Check(directions.Count == 4,
                "All four directions represented");

            Check(uniqueDefinitions.Count == 4,
                "Four distinct definition assets");

            ObstacleDefinition up =
                FindDefinition(
                    definitions, QTEDirection.Up
                );

            ObstacleDefinition down =
                FindDefinition(
                    definitions, QTEDirection.Down
                );

            ObstacleDefinition left =
                FindDefinition(
                    definitions, QTEDirection.Left
                );

            ObstacleDefinition right =
                FindDefinition(
                    definitions, QTEDirection.Right
                );

            Check(up != null &&
                  Mathf.Approximately(
                      up.BottomHeight, 0f),
                "Jump obstacle rests on ground");

            Check(up != null &&
                  up.TopHeight <= 1f,
                "Jump obstacle is sufficiently low");

            Check(down != null &&
                  down.BottomHeight > 0.9f &&
                  down.BottomHeight < 2f,
                "Overhead obstacle permits full duck");

            Check(left != null &&
                  Mathf.Approximately(
                      left.BottomHeight, 0f),
                "Left dodge obstacle rests on ground");

            Check(right != null &&
                  Mathf.Approximately(
                      right.BottomHeight, 0f),
                "Right dodge obstacle rests on ground");
        }

        private static void ValidateGroundAlignment(
            AlleywayGenerator generator)
        {
            AlleywaySection section =
                generator != null
                    ? generator.SectionPrefab
                    : null;

            Transform floor = section != null
                ? section.transform.Find("AlleywayFloor")
                : null;

            SpriteRenderer floorRenderer =
                floor != null
                    ? floor.GetComponent<SpriteRenderer>()
                    : null;

            Check(floorRenderer != null &&
                  floorRenderer.sprite != null,
                "Alleyway floor sprite exists");

            bool validFloor =
                floorRenderer != null &&
                floorRenderer.sprite != null;

            float groundY = validFloor
                ? floorRenderer.bounds.max.y -
                    section.transform.position.y
                : 0f;

            PlayerActionController player =
                FindComponent<PlayerActionController>();

            Check(validFloor &&
                  player != null &&
                  Mathf.Abs(
                      player.transform.position.y -
                      groundY) < 0.01f,
                "Player root aligns with floor");

            SpriteRenderer playerRenderer =
                player != null &&
                player.PlayerVisual != null
                    ? player.PlayerVisual
                        .GetComponent<SpriteRenderer>()
                    : null;

            Check(validFloor &&
                  playerRenderer != null &&
                  Mathf.Abs(
                      playerRenderer.bounds.min.y -
                      groundY) < 0.01f,
                "Player visual feet align with floor");

            GameObject criminal =
                FindObject("Criminal");

            Check(validFloor &&
                  criminal != null &&
                  Mathf.Abs(
                      criminal.transform.position.y -
                      groundY) < 0.01f,
                "Criminal root aligns with floor");

            QTEActivationZone zone =
                FindComponent<QTEActivationZone>();

            Check(validFloor &&
                  zone != null &&
                  Mathf.Abs(
                      zone.transform.position.y -
                      groundY) < 0.01f,
                "Activation point aligns with floor");

            Check(zone != null &&
                  Mathf.Approximately(
                      zone.transform.position.x, -3.5f),
                "Activation point X unchanged");

            Transform[] points =
                section != null
                    ? section.ObstacleSpawnPoints
                    : null;

            for (int i = 0; i < 2; i++)
            {
                Transform point =
                    points != null &&
                    i < points.Length
                        ? points[i]
                        : null;

                Check(validFloor &&
                      point != null &&
                      Mathf.Abs(
                          point.position.y -
                          section.transform.position.y -
                          groundY) < 0.01f,
                    $"Spawn point {i + 1} aligns with floor");
            }

            QTETestSpawner testSpawner =
                FindComponent<QTETestSpawner>();

            Check(validFloor &&
                  testSpawner != null &&
                  Mathf.Abs(
                      testSpawner.SpawnPosition.y -
                      groundY) < 0.01f,
                "Test spawner aligns with floor");
        }

        private static void ValidatePrefab(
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
                  obstacle.ObstacleRenderer != null,
                "Obstacle renderer assigned");

            Check(obstacle != null &&
                  obstacle.PromptBackground != null,
                "Prompt background assigned");

            Check(obstacle != null &&
                  obstacle.PromptText != null,
                "Prompt text assigned");

            Check(obstacle != null &&
                  obstacle.ObstacleRenderer != null &&
                  obstacle.ObstacleRenderer.transform.parent ==
                      obstacle.transform,
                "Obstacle visual is a direct child");

            Transform prompt =
                obstacle != null &&
                obstacle.PromptBackground != null
                    ? obstacle.PromptBackground.transform.parent
                    : null;

            Check(prompt != null &&
                  prompt.parent == obstacle.transform,
                "Prompt container is a direct child");

            Check(prompt != null &&
                  obstacle.PromptText != null &&
                  obstacle.PromptText.transform.parent == prompt,
                "Prompt text shares prompt container");

            Check(obstacle != null &&
                  obstacle.GetComponent<WorldScroller>() != null,
                "Obstacle movement retained");
        }

        private static void ValidateRegression()
        {
            QTETestSpawner testSpawner =
                FindComponent<QTETestSpawner>();

            Check(testSpawner != null &&
                  !testSpawner.isActiveAndEnabled,
                "Temporary spawner remains disabled");

            Check(FindComponent<QTEManager>() != null,
                "QTE manager retained");

            Check(FindComponent<PlayerActionController>() != null,
                "Player actions retained");

            WorldMovementController movement =
                FindComponent<WorldMovementController>();

            Check(movement != null &&
                  Mathf.Approximately(
                      movement.BaseSpeed, 6f),
                "Default world speed restored");

            AlleywayGenerator generator =
                FindComponent<AlleywayGenerator>();

            Check(generator != null &&
                  generator.SectionCount == 3,
                "Three alleyway sections configured");

            Check(generator != null &&
                  generator.ActivationZone != null &&
                  Mathf.Approximately(
                      generator.ActivationZone.EarlyDistance,
                      1.2f) &&
                  Mathf.Approximately(
                      generator.ActivationZone.LateDistance,
                      1.2f),
                "Spatial QTE tolerances unchanged");
        }

        private static ObstacleDefinition FindDefinition(
            ObstacleDefinition[] definitions,
            QTEDirection direction)
        {
            if (definitions == null)
                return null;

            foreach (ObstacleDefinition definition
                     in definitions)
            {
                if (definition != null &&
                    definition.RequiredDirection == direction)
                {
                    return definition;
                }
            }

            return null;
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
