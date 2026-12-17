
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using MidnightPursuit.Core;
using MidnightPursuit.Environment;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Editor
{
    public static class RoadChoiceValidator
    {
        private static int passed;
        private static int failed;

        [MenuItem(
            "Midnight Pursuit/Validation/Milestone 3.3.3")]
        public static void Validate()
        {
            passed = 0;
            failed = 0;

            if (EditorApplication
                .isPlayingOrWillChangePlaymode)
            {
                Debug.LogError(
                    "Exit Play Mode first."
                );

                return;
            }

            if (SceneManager.GetActiveScene().name !=
                "Gameplay")
            {
                Debug.LogError(
                    "Open Gameplay first."
                );

                return;
            }

            Debug.Log(
                "=== MIDNIGHT PURSUIT: MILESTONE 3.3.3 ==="
            );

            RoadChoiceController choice =
                FindComponent<RoadChoiceController>();

            RoadCrossingController road =
                FindComponent<RoadCrossingController>();

            RoadCinematicController cinematic =
                FindComponent<RoadCinematicController>();

            ValidateReferences(choice, road, cinematic);
            ValidateSettings(choice);
            ValidateOutcomes(choice);
            ValidateOutcomeData();
            ValidateInitialState(choice, road);
            ValidateRegression(cinematic);

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} " +
                $"passed. {failed} failed. ==="
            );

            if (failed == 0)
            {
                Debug.Log(
                    "Milestone 3.3.3 validation PASSED."
                );
            }
            else
            {
                Debug.LogError(
                    "Milestone 3.3.3 validation FAILED."
                );
            }
        }

        private static void ValidateReferences(
            RoadChoiceController choice,
            RoadCrossingController road,
            RoadCinematicController cinematic)
        {
            Check(choice != null,
                "Choice controller exists");

            Check(choice != null &&
                  choice.isActiveAndEnabled,
                "Choice controller enabled");

            Check(choice != null &&
                  choice.GameManager != null,
                "Game manager assigned");

            Check(choice != null &&
                  choice.InputManager != null,
                "Input manager assigned");

            Check(choice != null &&
                  choice.ActivationZone != null,
                "Activation zone assigned");

            Check(road != null,
                "Road controller retained");

            Check(road != null &&
                  choice != null &&
                  road.ChoiceController == choice,
                "Road controller references choice controller");

            Check(cinematic != null,
                "Cinematic controller retained");

            Check(road != null &&
                  cinematic != null &&
                  road.CinematicController == cinematic,
                "Cinematic reference retained");

            Check(choice != null &&
                  road != null &&
                  choice.GameManager == road.GameManager,
                "Controllers share game manager");

            Check(choice != null &&
                  choice.InputManager != null &&
                  choice.InputManager.GameManager ==
                      choice.GameManager,
                "Input manager references correct game manager");

            Check(choice != null &&
                  choice.ActivationZone != null &&
                  choice.ActivationZone.ActivationLine != null,
                "Activation line retained");

            Check(choice != null &&
                  choice.ActivationZone != null &&
                  choice.ActivationZone.WindowVisual != null,
                "Activation window retained");
        }

        private static void ValidateSettings(
            RoadChoiceController choice)
        {
            Check(choice != null &&
                  Mathf.Approximately(
                      choice.ChoiceDuration, 3f),
                "Three-second choice timer");

            Check(choice != null &&
                  Mathf.Approximately(
                      choice.TrafficWaitDuration, 2f),
                "Two-second traffic wait");

            Check(choice != null &&
                  Mathf.Approximately(
                      choice.SafeMovementDuration, 2f),
                "Two-second safe movement");

            Check(choice != null &&
                  Mathf.Approximately(
                      choice.TrafficClearDistance, 20f),
                "Traffic clearing distance configured");

            Check(choice != null &&
                  choice.ShowChoiceOverlay,
                "Choice overlay enabled");
        }

        private static void ValidateOutcomes(
            RoadChoiceController choice)
        {
            CheckModifier(
                choice, RoadCrossingChoice.Safe,
                0, 5f, "Safe crossing outcome"
            );

            CheckModifier(
                choice, RoadCrossingChoice.Risky,
                3, -10f, "Three successful QTEs"
            );

            CheckModifier(
                choice, RoadCrossingChoice.Risky,
                2, -5f, "Two successful QTEs"
            );

            CheckModifier(
                choice, RoadCrossingChoice.Risky,
                1, 5f, "One successful QTE"
            );

            CheckModifier(
                choice, RoadCrossingChoice.Risky,
                0, 15f, "Zero successful QTEs"
            );

            CheckModifier(
                choice, RoadCrossingChoice.None,
                0, 0f, "No choice has no modifier"
            );

            CheckModifier(
                choice, RoadCrossingChoice.Risky,
                -1, 15f, "Negative score clamped"
            );

            CheckModifier(
                choice, RoadCrossingChoice.Risky,
                4, -10f, "Excessive score clamped"
            );

            CheckModifier(
                choice, RoadCrossingChoice.Safe,
                3, 5f, "Safe modifier independent of score"
            );
        }

        private static void CheckModifier(
            RoadChoiceController choice,
            RoadCrossingChoice crossing,
            int score,
            float expected,
            string message)
        {
            Check(
                choice != null &&
                Mathf.Approximately(
                    choice.CalculateDistanceModifier(
                        crossing, score
                    ),
                    expected
                ),
                message
            );
        }

        private static void ValidateOutcomeData()
        {
            RoadCrossingOutcome outcome =
                new RoadCrossingOutcome(
                    RoadCrossingChoice.Risky,
                    2,
                    1,
                    -5f,
                    false
                );

            Check(outcome.Choice ==
                  RoadCrossingChoice.Risky,
                "Outcome stores crossing choice");

            Check(outcome.SuccessfulQTEs == 2,
                "Outcome stores successful QTEs");

            Check(outcome.FailedQTEs == 1,
                "Outcome stores failed QTEs");

            Check(Mathf.Approximately(
                      outcome.DistanceModifier, -5f),
                "Outcome stores distance modifier");

            Check(!outcome.WasAutomaticChoice,
                "Manual choice stored correctly");

            RoadCrossingOutcome automatic =
                new RoadCrossingOutcome(
                    RoadCrossingChoice.Safe,
                    0,
                    0,
                    5f,
                    true
                );

            Check(automatic.WasAutomaticChoice,
                "Automatic choice stored correctly");
        }

        private static void ValidateInitialState(
            RoadChoiceController choice,
            RoadCrossingController road)
        {
            Check(choice != null &&
                  !choice.IsChoosing,
                "Choice initially inactive");

            Check(choice != null &&
                  !choice.IsSafeCrossing,
                "Safe crossing initially inactive");

            Check(choice != null &&
                  choice.SelectedChoice ==
                      RoadCrossingChoice.None,
                "No initial choice");

            Check(choice != null &&
                  choice.LastOutcome == null,
                "No initial outcome");

            Check(road != null &&
                  road.CurrentPhase ==
                      RoadCrossingPhase.Inactive,
                "Road initially inactive");

            Check(choice != null &&
                  !choice.SelectChoice(
                      RoadCrossingChoice.Safe),
                "Choice rejected outside encounter");

            Check(choice != null &&
                  !choice.RecordOutcome(3, 0),
                "Outcome rejected outside encounter");
        }

        private static void ValidateRegression(
            RoadCinematicController cinematic)
        {
            Check(cinematic != null &&
                  cinematic.TotalStages == 3,
                "Three cinematic stages retained");

            Check(cinematic != null &&
                  !cinematic.IsSequenceActive,
                "Cinematic initially inactive");

            Check(FindComponent<AlleywayGenerator>()
                      != null,
                "Alleyway generator retained");

            Check(FindComponent<QTEManager>() != null,
                "QTE manager retained");

            Check(GameManager.CanTransition(
                      GameState.Running,
                      GameState.RoadCrossing),
                "Running to road transition retained");

            Check(GameManager.CanTransition(
                      GameState.RoadCrossing,
                      GameState.Running),
                "Road to running transition retained");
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
