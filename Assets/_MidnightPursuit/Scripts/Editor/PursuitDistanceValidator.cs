
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using MidnightPursuit.Core;
using MidnightPursuit.Environment;
using MidnightPursuit.Pursuit;
using MidnightPursuit.QTE;
using MidnightPursuit.UI;

namespace MidnightPursuit.Editor
{
    public static class PursuitDistanceValidator
    {
        private static int passed;
        private static int failed;

        [MenuItem(
            "Midnight Pursuit/Validation/Milestone 4.1")]
        public static void Validate()
        {
            passed = 0;
            failed = 0;

            if (EditorApplication
                .isPlayingOrWillChangePlaymode)
            {
                Debug.LogError(
                    "Exit Play Mode before validation."
                );

                return;
            }

            if (SceneManager.GetActiveScene().name
                != "Gameplay")
            {
                Debug.LogError(
                    "Open the Gameplay scene first."
                );

                return;
            }

            Debug.Log(
                "=== MIDNIGHT PURSUIT: MILESTONE 4.1 ==="
            );

            PursuitDistanceController pursuit =
                FindComponent<PursuitDistanceController>();

            PursuitDistanceHUD hud =
                FindComponent<PursuitDistanceHUD>();

            GameManager game =
                FindComponent<GameManager>();

            RoadChoiceController roadChoice =
                FindComponent<RoadChoiceController>();

            ValidateReferences(
                pursuit,
                hud,
                game,
                roadChoice
            );

            ValidateSettings(pursuit);
            ValidateObstacleOutcomes(pursuit);
            ValidateRoadOutcomes(roadChoice);
            ValidateIntegration(pursuit);

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} " +
                $"passed. {failed} failed. ==="
            );

            if (failed == 0)
            {
                Debug.Log(
                    "Milestone 4.1 validation PASSED."
                );
            }
            else
            {
                Debug.LogError(
                    "Milestone 4.1 validation FAILED."
                );
            }
        }

        private static void ValidateReferences(
            PursuitDistanceController pursuit,
            PursuitDistanceHUD hud,
            GameManager game,
            RoadChoiceController roadChoice)
        {
            Check(
                pursuit != null,
                "Pursuit controller exists"
            );

            Check(
                pursuit != null &&
                pursuit.isActiveAndEnabled,
                "Pursuit controller enabled"
            );

            Check(
                game != null,
                "Game manager retained"
            );

            Check(
                pursuit != null &&
                game != null &&
                pursuit.GameManager == game,
                "Correct game manager assigned"
            );

            Check(
                roadChoice != null,
                "Road choice controller retained"
            );

            Check(
                pursuit != null &&
                roadChoice != null &&
                pursuit.RoadChoiceController ==
                    roadChoice,
                "Correct road choice controller assigned"
            );

            Check(
                hud != null,
                "Pursuit HUD exists"
            );

            Check(
                hud != null &&
                hud.isActiveAndEnabled,
                "Pursuit HUD enabled"
            );

            Check(
                hud != null &&
                pursuit != null &&
                hud.Pursuit == pursuit,
                "HUD references pursuit controller"
            );

            Check(
                hud != null &&
                game != null &&
                hud.GameManager == game,
                "HUD references game manager"
            );

            Check(
                hud != null &&
                hud.ShowHUD,
                "Temporary HUD enabled"
            );
        }

        private static void ValidateSettings(
            PursuitDistanceController pursuit)
        {
            Check(
                pursuit != null &&
                Mathf.Approximately(
                    pursuit.StartingDistance, 50f),
                "Starting distance is 50"
            );

            Check(
                pursuit != null &&
                Mathf.Approximately(
                    pursuit.MinimumDistance, 0f),
                "Minimum distance is zero"
            );

            Check(
                pursuit != null &&
                Mathf.Approximately(
                    pursuit.MaximumDistance, 100f),
                "Maximum distance is 100"
            );

            Check(
                pursuit != null &&
                Mathf.Approximately(
                    pursuit.VisibilityThreshold, 20f),
                "Criminal visibility threshold is 20"
            );

            Check(
                pursuit != null &&
                Mathf.Approximately(
                    pursuit.EncounterThreshold, 10f),
                "Encounter threshold is 10"
            );

            Check(
                pursuit != null &&
                pursuit.EncounterThreshold <=
                    pursuit.VisibilityThreshold,
                "Encounter range inside visibility range"
            );

            Check(
                pursuit != null &&
                pursuit.StartingDistance >
                    pursuit.VisibilityThreshold,
                "Criminal initially outside visibility range"
            );

            Check(
                pursuit != null &&
                pursuit.StartingDistance <
                    pursuit.MaximumDistance,
                "Pursuit begins below defeat threshold"
            );

            Check(
                pursuit != null &&
                pursuit.MinimumDistance <
                    pursuit.MaximumDistance,
                "Valid distance boundaries"
            );
        }

        private static void ValidateObstacleOutcomes(
            PursuitDistanceController pursuit)
        {
            CheckModifier(
                pursuit,
                QTEResult.Success,
                -3f,
                "Successful obstacle closes distance"
            );

            CheckModifier(
                pursuit,
                QTEResult.WrongInput,
                5f,
                "Wrong input increases distance"
            );

            CheckModifier(
                pursuit,
                QTEResult.Missed,
                5f,
                "Missed obstacle increases distance"
            );

            CheckModifier(
                pursuit,
                QTEResult.Cancelled,
                0f,
                "Cancelled obstacle has no penalty"
            );

            CheckModifier(
                pursuit,
                QTEResult.Pending,
                0f,
                "Pending obstacle has no modifier"
            );
        }

        private static void CheckModifier(
            PursuitDistanceController pursuit,
            QTEResult result,
            float expected,
            string message)
        {
            Check(
                pursuit != null &&
                Mathf.Approximately(
                    pursuit.CalculateObstacleModifier(
                        result
                    ),
                    expected
                ),
                message
            );
        }

        private static void ValidateRoadOutcomes(
            RoadChoiceController road)
        {
            CheckRoad(
                road,
                RoadCrossingChoice.Safe,
                0,
                5f,
                "Safe crossing modifier retained"
            );

            CheckRoad(
                road,
                RoadCrossingChoice.Risky,
                3,
                -10f,
                "Three-success modifier retained"
            );

            CheckRoad(
                road,
                RoadCrossingChoice.Risky,
                2,
                -5f,
                "Two-success modifier retained"
            );

            CheckRoad(
                road,
                RoadCrossingChoice.Risky,
                1,
                5f,
                "One-success modifier retained"
            );

            CheckRoad(
                road,
                RoadCrossingChoice.Risky,
                0,
                15f,
                "Zero-success modifier retained"
            );
        }

        private static void CheckRoad(
            RoadChoiceController road,
            RoadCrossingChoice choice,
            int successes,
            float expected,
            string message)
        {
            Check(
                road != null &&
                Mathf.Approximately(
                    road.CalculateDistanceModifier(
                        choice,
                        successes
                    ),
                    expected
                ),
                message
            );
        }

        private static void ValidateIntegration(
            PursuitDistanceController pursuit)
        {
            Check(
                typeof(QTEObstacle).GetEvent(
                    "OnObstacleResolved"
                ) != null,
                "Obstacle resolution event available"
            );

            Check(
                typeof(PursuitDistanceController)
                    .GetEvent("OnDistanceChanged")
                    != null,
                "Distance change event available"
            );

            Check(
                typeof(PursuitDistanceController)
                    .GetEvent("OnVisibilityRangeChanged")
                    != null,
                "Visibility event available"
            );

            Check(
                typeof(PursuitDistanceController)
                    .GetEvent("OnEncounterRangeChanged")
                    != null,
                "Encounter event available"
            );

            Check(
                typeof(PursuitDistanceController)
                    .GetEvent("OnCriminalEscaped")
                    != null,
                "Escape event available"
            );

            Check(
                FindComponent<QTEManager>() != null,
                "QTE manager retained"
            );

            Check(
                FindComponent<AlleywayGenerator>()
                    != null,
                "Alleyway generator retained"
            );

            Check(
                FindComponent<RoadCinematicController>()
                    != null,
                "Cinematic controller retained"
            );

            Check(
                GameManager.CanTransition(
                    GameState.Running,
                    GameState.Defeat
                ),
                "Running can transition to defeat"
            );

            Check(
                GameManager.CanTransition(
                    GameState.RoadCrossing,
                    GameState.Running
                ),
                "Road completion transition retained"
            );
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
