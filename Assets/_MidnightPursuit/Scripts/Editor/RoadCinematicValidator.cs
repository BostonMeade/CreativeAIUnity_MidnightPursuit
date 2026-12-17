
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using MidnightPursuit.Core;
using MidnightPursuit.Environment;
using MidnightPursuit.Player;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Editor
{
    public static class RoadCinematicValidator
    {
        private static int passed;
        private static int failed;

        [MenuItem(
            "Midnight Pursuit/Validation/Milestone 3.3.2")]
        public static void Validate()
        {
            passed = 0;
            failed = 0;

            if (EditorApplication
                .isPlayingOrWillChangePlaymode)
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
                "=== MIDNIGHT PURSUIT: MILESTONE 3.3.2 ==="
            );

            RoadCinematicController cinematic =
                FindComponent<RoadCinematicController>();

            ValidateReferences(cinematic);
            ValidateTiming(cinematic);
            ValidateMovement(cinematic);
            ValidateIntegration(cinematic);
            ValidateQTEBehaviour();

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} " +
                $"passed. {failed} failed. ==="
            );

            if (failed == 0)
            {
                Debug.Log(
                    "Milestone 3.3.2 validation PASSED."
                );
            }
            else
            {
                Debug.LogError(
                    "Milestone 3.3.2 validation FAILED."
                );
            }
        }

        private static void ValidateReferences(
            RoadCinematicController cinematic)
        {
            Check(cinematic != null,
                "Cinematic controller exists");

            Check(cinematic != null &&
                  cinematic.isActiveAndEnabled,
                "Cinematic controller enabled");

            Check(cinematic != null &&
                  cinematic.RoadController != null,
                "Road controller assigned");

            Check(cinematic != null &&
                  cinematic.GameManager != null,
                "Game manager assigned");

            Check(cinematic != null &&
                  cinematic.QTEManager != null,
                "QTE manager assigned");

            Check(cinematic != null &&
                  cinematic.PlayerActions != null,
                "Player actions assigned");

            Check(cinematic != null &&
                  cinematic.Player != null,
                "Player root assigned");

            Check(cinematic != null &&
                  cinematic.PlayerVisual != null,
                "Player visual assigned");

            Check(cinematic != null &&
                  cinematic.GameplayCamera != null,
                "Gameplay camera assigned");

            Check(cinematic != null &&
                  cinematic.PlayerVisual != null &&
                  cinematic.Player != null &&
                  cinematic.PlayerVisual.IsChildOf(
                      cinematic.Player),
                "Player visual belongs to player");

            Check(cinematic != null &&
                  cinematic.PlayerVisual != null &&
                  cinematic.PlayerVisual
                      .GetComponent<SpriteRenderer>() != null,
                "Player visual renderer retained");
        }

        private static void ValidateTiming(
            RoadCinematicController cinematic)
        {
            Check(cinematic != null &&
                  Mathf.Approximately(
                      cinematic.StageDuration, 2f),
                "Stage duration is two seconds");

            Check(cinematic != null &&
                  Mathf.Approximately(
                      cinematic.QTELeadTime, 0.75f),
                "QTE lead time is 0.75 seconds");

            Check(cinematic != null &&
                  Mathf.Approximately(
                      cinematic.EarlyTolerance, 0.25f),
                "Early tolerance is 0.25 seconds");

            Check(cinematic != null &&
                  Mathf.Approximately(
                      cinematic.LateTolerance, 0.25f),
                "Late tolerance is 0.25 seconds");

            Check(cinematic != null &&
                  cinematic.QTELeadTime >=
                      cinematic.EarlyTolerance,
                "Timing window starts within stage");

            Check(cinematic != null &&
                  cinematic.StageDuration >
                      cinematic.QTELeadTime +
                      cinematic.LateTolerance,
                "Timing window ends before stage completion");

            Check(cinematic != null &&
                  cinematic.TotalStages == 3,
                "Three cinematic stages configured");

            Check(cinematic != null &&
                  Mathf.Approximately(
                      cinematic.TotalStages *
                      cinematic.StageDuration,
                      6f),
                "Total sequence duration is six seconds");
        }

        private static void ValidateMovement(
            RoadCinematicController cinematic)
        {
            Check(cinematic != null &&
                  Mathf.Approximately(
                      cinematic.DodgeHeight, 0.25f),
                "Dodge height configured");

            Check(cinematic != null &&
                  Mathf.Approximately(
                      cinematic.SlideHeight, 1.5f),
                "Slide height configured");

            Check(cinematic != null &&
                  Mathf.Approximately(
                      cinematic.LandingHeight, 0.5f),
                "Landing height configured");

            Check(cinematic != null &&
                  Mathf.Approximately(
                      cinematic.TrafficTravelDistance, 2f),
                "Traffic movement configured");

            Check(cinematic != null &&
                  cinematic.GameplayCamera != null &&
                  cinematic.GameplayCamera.orthographic,
                "Orthographic camera retained");

            Check(cinematic != null &&
                  cinematic.ShowCinematicOverlay,
                "Cinematic overlay enabled");
        }

        private static void ValidateIntegration(
            RoadCinematicController cinematic)
        {
            RoadCrossingController road =
                cinematic != null
                    ? cinematic.RoadController
                    : null;

            Check(road != null &&
                  road.CinematicController == cinematic,
                "Road controller links to cinematic controller");

            Check(road != null &&
                  road.RoadPrefab != null &&
                  road.RoadPrefab.TrafficParent != null,
                "Road traffic parent retained");

            Check(road != null &&
                  road.Player == cinematic.Player,
                "Both controllers share player reference");

            Check(road != null &&
                  road.QTEManager == cinematic.QTEManager,
                "Both controllers share QTE manager");

            Check(road != null &&
                  road.GameManager == cinematic.GameManager,
                "Both controllers share game manager");

            Check(cinematic != null &&
                  cinematic.PlayerActions != null &&
                  cinematic.PlayerActions.PlayerVisual ==
                      cinematic.PlayerVisual,
                "Player visual reference matches action controller");

            Check(cinematic != null &&
                  cinematic.PlayerActions != null &&
                  cinematic.PlayerActions.transform ==
                      cinematic.Player,
                "Player action controller belongs to player");

            Check(cinematic != null &&
                  !cinematic.IsSequenceActive,
                "Sequence initially inactive");

            Check(cinematic != null &&
                  cinematic.CurrentStage ==
                      RoadQTEStage.Inactive,
                "Initial cinematic stage is Inactive");

            Check(road != null &&
                  road.CurrentPhase ==
                      RoadCrossingPhase.Inactive,
                "Initial road phase is Inactive");

            Check(FindComponent<AlleywayGenerator>() != null,
                "Alleyway generator retained");

            Check(GameManager.CanTransition(
                      GameState.Running,
                      GameState.RoadCrossing),
                "Running can enter RoadCrossing");

            Check(GameManager.CanTransition(
                      GameState.RoadCrossing,
                      GameState.Running),
                "RoadCrossing can return to Running");
        }

        private static void ValidateQTEBehaviour()
        {
            QTEChallenge correct = new QTEChallenge(
                QTEDirection.Left,
                1f,
                0.25f,
                0.25f
            );

            correct.SubmitInput(
                QTEDirection.Left,
                1f
            );

            Check(correct.Result == QTEResult.Success,
                "Correct timed input succeeds");

            QTEChallenge wrong = new QTEChallenge(
                QTEDirection.Up,
                1f,
                0.25f,
                0.25f
            );

            wrong.SubmitInput(
                QTEDirection.Down,
                1f
            );

            Check(wrong.Result == QTEResult.WrongInput,
                "Incorrect timed input fails");

            QTEChallenge missed = new QTEChallenge(
                QTEDirection.Down,
                1f,
                0.25f,
                0.25f
            );

            missed.Tick(1.5f);

            Check(missed.Result == QTEResult.Missed,
                "Expired timed QTE is missed");

            QTEChallenge early = new QTEChallenge(
                QTEDirection.Left,
                1f,
                0.25f,
                0.25f
            );

            early.SubmitInput(
                QTEDirection.Left,
                0.5f
            );

            Check(early.Result == QTEResult.Pending,
                "Early input remains ignored as intended");

            QTEChallenge cancelled = new QTEChallenge(
                QTEDirection.Up,
                1f,
                0.25f,
                0.25f
            );

            cancelled.Cancel();

            Check(cancelled.Result == QTEResult.Cancelled,
                "Timed challenge can be cancelled");

            QTEChallenge singleResolution =
                new QTEChallenge(
                    QTEDirection.Down,
                    1f,
                    0.25f,
                    0.25f
                );

            int resolutionCount = 0;

            singleResolution.OnResolved +=
                (challenge, result) =>
                    resolutionCount++;

            singleResolution.SubmitInput(
                QTEDirection.Down,
                1f
            );

            singleResolution.SubmitInput(
                QTEDirection.Up,
                1.1f
            );

            singleResolution.Tick(2f);

            Check(resolutionCount == 1,
                "Challenge resolves exactly once");

            Check(singleResolution.Result ==
                  QTEResult.Success,
                "Resolved challenge cannot change result");

            QTEChallenge boundary = new QTEChallenge(
                QTEDirection.Left,
                1f,
                0.25f,
                0.25f
            );

            Check(boundary.IsWithinWindow(0.75f),
                "Early timing boundary is inclusive");

            Check(boundary.IsWithinWindow(1.25f),
                "Late timing boundary is inclusive");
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
