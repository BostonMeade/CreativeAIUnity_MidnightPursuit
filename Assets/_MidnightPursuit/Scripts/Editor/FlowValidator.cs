
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using MidnightPursuit.Core;
using MidnightPursuit.Difficulty;
using MidnightPursuit.Pursuit;
using MidnightPursuit.Combat;
using MidnightPursuit.Environment;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Editor
{
    public static class FlowValidator
    {
        private static int passed;
        private static int failed;

        [MenuItem(
            "Midnight Pursuit/Validation/Milestone 6.2")]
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

            if (SceneManager.GetActiveScene().name !=
                "Gameplay")
            {
                Debug.LogError(
                    "Open Gameplay before validation."
                );

                return;
            }

            Debug.Log(
                "=== MIDNIGHT PURSUIT: MILESTONE 6.2 ==="
            );

            ValidateReferences();
            ValidateSettings();
            ValidateStreaks();
            ValidateTransitions();
            ValidateSpeedComposition();
            ValidateIntegration();

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} " +
                $"passed. {failed} failed. ==="
            );

            if (failed == 0)
            {
                Debug.Log(
                    "Milestone 6.2 validation PASSED."
                );
            }
            else
            {
                Debug.LogError(
                    "Milestone 6.2 validation FAILED."
                );
            }
        }

        private static void ValidateReferences()
        {
            FlowController flow =
                FindComponent<FlowController>();

            Check(flow != null,
                "Flow controller exists");

            Check(flow != null &&
                  flow.isActiveAndEnabled,
                "Flow controller enabled");

            Check(flow != null &&
                  flow.GameManager != null,
                "Game manager assigned");

            Check(flow != null &&
                  flow.WorldMovement != null,
                "World movement assigned");

            Check(flow != null &&
                  flow.Exhaustion != null,
                "Exhaustion assigned");

            Check(flow != null &&
                  flow.CriminalAttacks != null,
                "Criminal attacks assigned");

            Check(flow != null &&
                  flow.Recovery != null,
                "Encounter recovery assigned");

            Check(flow != null &&
                  flow.GameManager != null &&
                  flow.GameManager.WorldMovement ==
                      flow.WorldMovement,
                "Shared world movement");

            Check(flow != null &&
                  flow.Exhaustion != null &&
                  flow.Exhaustion.WorldMovement ==
                      flow.WorldMovement,
                "Exhaustion shares movement");

            Check(flow != null &&
                  flow.CriminalAttacks != null &&
                  flow.CriminalAttacks.WorldMovement ==
                      flow.WorldMovement,
                "Criminal attacks share movement");

            Check(flow != null &&
                  flow.Recovery != null &&
                  flow.Recovery.GameManager ==
                      flow.GameManager,
                "Recovery shares game manager");

            Check(flow != null &&
                  flow.Exhaustion != null &&
                  flow.Exhaustion.GameManager ==
                      flow.GameManager,
                "Exhaustion shares game manager");

            Check(flow != null &&
                  flow.CriminalAttacks != null &&
                  flow.CriminalAttacks.GameManager ==
                      flow.GameManager,
                "Criminal attacks share game manager");
        }

        private static void ValidateSettings()
        {
            FlowController flow =
                FindComponent<FlowController>();

            PursuitDistanceController pursuit =
                FindComponent<PursuitDistanceController>();

            CriminalExhaustionController exhaustion =
                FindComponent<CriminalExhaustionController>();

            Check(flow != null &&
                  Equal(flow.BonusPerSuccess, 0.05f),
                "Five percent bonus per success");

            Check(flow != null &&
                  Equal(flow.MaximumBonus, 0.5f),
                "Maximum bonus fifty percent");

            Check(flow != null &&
                  Equal(flow.TransitionDuration, 0.3f),
                "Transition duration 0.3 seconds");

            Check(flow != null &&
                  flow.ShowDebugOverlay,
                "Development overlay enabled");

            Check(pursuit != null &&
                  Equal(pursuit.StartingDistance, 60f),
                "Updated starting distance retained");

            Check(pursuit != null &&
                  Equal(pursuit.WrongInputModifier, 10f),
                "Updated incorrect input penalty retained");

            Check(pursuit != null &&
                  Equal(pursuit.MissedObstacleModifier, 5f),
                "Missed obstacle penalty retained");

            Check(pursuit != null &&
                  Equal(pursuit.EncounterThreshold, 5f),
                "Updated encounter threshold retained");

            Check(pursuit != null &&
                  Equal(pursuit.VisibilityThreshold, 40f),
                "Visibility threshold retained");

            Check(exhaustion != null &&
                  Equal(exhaustion.ExhaustionDuration, 120f),
                "Exhaustion duration retained");

            Check(exhaustion != null &&
                  Equal(exhaustion.FinalMovementSpeed, 4.5f),
                "Final movement speed retained");

            Check(exhaustion != null &&
                  Equal(exhaustion.FinalWrongInputModifier, 3f),
                "Final incorrect input penalty retained");
        }

        private static void ValidateStreaks()
        {
            FlowRules rules = NewRules();

            Check(rules.CurrentStreak == 0,
                "Initial streak zero");

            Check(rules.HighestStreak == 0,
                "Initial highest streak zero");

            Check(Equal(rules.TargetMultiplier, 1f),
                "Initial target multiplier neutral");

            Check(Equal(rules.CurrentMultiplier, 1f),
                "Initial applied multiplier neutral");

            rules.RegisterResult(QTEResult.Success);

            Check(rules.CurrentStreak == 1,
                "Success increases streak");

            Check(Equal(rules.TargetBonus, 0.05f),
                "First success adds five percent");

            for (int i = 0; i < 4; i++)
                rules.RegisterResult(QTEResult.Success);

            Check(rules.CurrentStreak == 5,
                "Five successes produce streak five");

            Check(Equal(rules.TargetBonus, 0.25f),
                "Five successes add twenty-five percent");

            for (int i = 0; i < 5; i++)
                rules.RegisterResult(QTEResult.Success);

            Check(rules.IsAtMaximumFlow,
                "Ten successes reach maximum Flow");

            Check(Equal(rules.TargetMultiplier, 1.5f),
                "Maximum multiplier equals 1.5");

            for (int i = 0; i < 5; i++)
                rules.RegisterResult(QTEResult.Success);

            Check(rules.CurrentStreak == 15,
                "Streak continues beyond speed cap");

            Check(Equal(rules.TargetBonus, 0.5f),
                "Bonus remains capped");

            Check(rules.HighestStreak == 15,
                "Highest streak recorded");

            rules.RegisterResult(QTEResult.Cancelled);

            Check(rules.CurrentStreak == 15,
                "Cancellation preserves streak");

            rules.RegisterResult(QTEResult.Pending);

            Check(rules.CurrentStreak == 15,
                "Pending result preserves streak");

            rules.RegisterResult(QTEResult.WrongInput);

            Check(rules.CurrentStreak == 0,
                "Incorrect input resets streak");

            Check(Equal(rules.TargetBonus, 0f),
                "Incorrect input removes target bonus");

            Check(rules.HighestStreak == 15,
                "Failure preserves highest streak");

            Check(rules.TotalFlowBreaks == 1,
                "Flow break counted");

            rules.RegisterResult(QTEResult.WrongInput);

            Check(rules.TotalFlowBreaks == 1,
                "Failure at zero does not count break");

            rules.RegisterResult(QTEResult.Success);
            rules.RegisterResult(QTEResult.Missed);

            Check(rules.CurrentStreak == 0,
                "Missed input resets streak");

            Check(rules.TotalFlowBreaks == 2,
                "Missed input counts Flow break");

            rules.RegisterResult(QTEResult.Success);
            rules.BreakFlow();

            Check(rules.CurrentStreak == 0,
                "Explicit encounter failure resets streak");

            Check(rules.TotalSuccesses == 17,
                "Total successes retained");

            rules.Reset();

            Check(rules.CurrentStreak == 0,
                "Reset clears current streak");

            Check(rules.HighestStreak == 0,
                "Reset clears highest streak");

            Check(rules.TotalSuccesses == 0,
                "Reset clears total successes");

            Check(rules.TotalFlowBreaks == 0,
                "Reset clears Flow breaks");
        }

        private static void ValidateTransitions()
        {
            FlowRules rules = NewRules();

            for (int i = 0; i < 10; i++)
                rules.RegisterResult(QTEResult.Success);

            Check(Equal(rules.CurrentMultiplier, 1f),
                "Target change does not snap speed");

            rules.Tick(0.15f, true, false);

            Check(Equal(rules.CurrentMultiplier, 1.25f),
                "Half transition produces half bonus");

            rules.Tick(0.15f, true, true);

            Check(Equal(rules.CurrentMultiplier, 1.25f),
                "Pause freezes transition");

            rules.Tick(0.15f, false, false);

            Check(Equal(rules.CurrentMultiplier, 1.25f),
                "Non-running state freezes transition");

            rules.Tick(0.15f, true, false);

            Check(Equal(rules.CurrentMultiplier, 1.5f),
                "Full transition reaches maximum");

            rules.BreakFlow();

            Check(Equal(rules.TargetMultiplier, 1f),
                "Flow break sets neutral target");

            Check(Equal(rules.CurrentMultiplier, 1.5f),
                "Flow break does not snap applied speed");

            rules.Tick(0.15f, true, false);

            Check(Equal(rules.CurrentMultiplier, 1.25f),
                "Flow loss transitions smoothly");

            rules.Tick(0.15f, true, false);

            Check(Equal(rules.CurrentMultiplier, 1f),
                "Flow loss reaches neutral multiplier");

            rules.RegisterResult(QTEResult.Success);

            rules.Tick(-1f, true, false);

            Check(Equal(rules.CurrentMultiplier, 1f),
                "Negative delta ignored");

            rules.Tick(float.NaN, true, false);

            Check(Equal(rules.CurrentMultiplier, 1f),
                "Invalid delta ignored");

            rules.Tick(10f, true, false);

            Check(Equal(rules.CurrentMultiplier, 1.05f),
                "Transition cannot overshoot target");

            FlowRules immediate =
                new FlowRules(0.05f, 0.5f, 0f);

            immediate.RegisterResult(QTEResult.Success);
            immediate.Tick(0.01f, true, false);

            Check(Equal(immediate.CurrentMultiplier, 1.05f),
                "Zero-duration transition supported");
        }

        private static void ValidateSpeedComposition()
        {
            Check(Equal(
                    ExhaustionRules.CombineSpeed(
                        6f, 1f, 1f),
                    6f),
                "Initial movement speed six");

            Check(Equal(
                    ExhaustionRules.CombineSpeed(
                        6f, 1f, 1.05f),
                    6.3f),
                "Single success speed 6.3");

            Check(Equal(
                    ExhaustionRules.CombineSpeed(
                        6f, 1f, 1.25f),
                    7.5f),
                "Five successes speed 7.5");

            Check(Equal(
                    ExhaustionRules.CombineSpeed(
                        6f, 1f, 1.5f),
                    9f),
                "Maximum early Flow speed nine");

            Check(Equal(
                    ExhaustionRules.CombineSpeed(
                        6f, 0.875f, 1.5f),
                    7.875f),
                "Maximum Flow at half exhaustion");

            Check(Equal(
                    ExhaustionRules.CombineSpeed(
                        6f, 0.75f, 1.5f),
                    6.75f),
                "Maximum late Flow speed 6.75");

            Check(Equal(
                    ExhaustionRules.CombineSpeed(
                        6f, 0.75f, 1f),
                    4.5f),
                "Flow reset preserves maximum exhaustion");

            Check(Equal(2.4f / 9f, 0.2666667f),
                "Maximum early Flow input window");
        }

        private static void ValidateIntegration()
        {
            FlowController flow =
                FindComponent<FlowController>();

            WorldMovementController movement =
                FindComponent<WorldMovementController>();

            EncounterRecoveryController recovery =
                FindComponent<EncounterRecoveryController>();

            Check(flow != null &&
                  flow.CurrentStreak == 0,
                "Initial scene streak zero");

            Check(flow != null &&
                  flow.HighestStreak == 0,
                "Initial scene highest streak zero");

            Check(movement != null &&
                  Equal(movement.FlowMultiplier, 1f),
                "Initial movement Flow neutral");

            Check(movement != null &&
                  Equal(movement.ExhaustionMultiplier, 1f),
                "Initial exhaustion multiplier neutral");

            Check(typeof(QTEObstacle)
                    .GetEvent("OnObstacleResolved") != null,
                "Environmental resolution event available");

            Check(typeof(ThrownObjectQTE)
                    .GetEvent("OnResolved") != null,
                "Thrown-object resolution event available");

            Check(typeof(CriminalAttackController)
                    .GetEvent("OnAttackThrown") != null,
                "Criminal attack event available");

            Check(typeof(EncounterRecoveryController)
                    .GetEvent("OnRecoveryCompleted") != null,
                "Encounter recovery event available");

            Check(recovery != null &&
                  Equal(recovery.CombatFailurePenalty, 25f),
                "Combat failure penalty retained");

            Check(recovery != null &&
                  Equal(
                      recovery.ApprehensionFailurePenalty,
                      20f),
                "Apprehension failure penalty retained");

            Check(recovery != null &&
                  Equal(recovery.CooldownDuration, 6f),
                "Encounter cooldown retained");

            Check(FindComponent<CombatQTEController>() != null,
                "Combat QTE controller retained");

            Check(FindComponent<ApprehensionController>() != null,
                "Apprehension controller retained");

            Check(FindComponent<RoadChoiceController>() != null,
                "Road choices retained");

            Check(FindComponent<RoadCinematicController>() != null,
                "Road cinematics retained");

            Check(FindComponent<AlleywayGenerator>() != null,
                "Alleyway generation retained");
        }

        private static FlowRules NewRules()
        {
            return new FlowRules(
                0.05f,
                0.5f,
                0.3f
            );
        }

        private static bool Equal(float a, float b)
        {
            return Mathf.Abs(a - b) < 0.0001f;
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
