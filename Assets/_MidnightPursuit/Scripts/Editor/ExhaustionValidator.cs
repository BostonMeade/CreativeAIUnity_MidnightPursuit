
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using MidnightPursuit.Core;
using MidnightPursuit.Pursuit;
using MidnightPursuit.Combat;
using MidnightPursuit.Difficulty;
using MidnightPursuit.QTE;
using MidnightPursuit.Environment;

namespace MidnightPursuit.Editor
{
    public static class ExhaustionValidator
    {
        private static int passed;
        private static int failed;

        [MenuItem(
            "Midnight Pursuit/Validation/Milestone 6.1")]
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
                "=== MIDNIGHT PURSUIT: MILESTONE 6.1 ==="
            );

            CriminalExhaustionController exhaustion =
                FindComponent<CriminalExhaustionController>();

            WorldMovementController movement =
                FindComponent<WorldMovementController>();

            PursuitDistanceController pursuit =
                FindComponent<PursuitDistanceController>();

            CriminalAttackController attacks =
                FindComponent<CriminalAttackController>();

            ValidateReferences(
                exhaustion,
                movement,
                pursuit,
                attacks
            );

            ValidateSettings(
                exhaustion,
                movement,
                pursuit,
                attacks
            );

            ValidateTimeRules();
            ValidateInterpolation();
            ValidateSpeedComposition();
            ValidateIntegration(
                exhaustion,
                movement,
                pursuit,
                attacks
            );

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} " +
                $"passed. {failed} failed. ==="
            );

            if (failed == 0)
            {
                Debug.Log(
                    "Milestone 6.1 validation PASSED."
                );
            }
            else
            {
                Debug.LogError(
                    "Milestone 6.1 validation FAILED."
                );
            }
        }

        private static void ValidateReferences(
            CriminalExhaustionController exhaustion,
            WorldMovementController movement,
            PursuitDistanceController pursuit,
            CriminalAttackController attacks)
        {
            Check(exhaustion != null,
                "Exhaustion controller exists");

            Check(exhaustion != null &&
                  exhaustion.isActiveAndEnabled,
                "Exhaustion controller enabled");

            Check(exhaustion != null &&
                  exhaustion.GameManager != null,
                "Game manager assigned");

            Check(movement != null &&
                  exhaustion != null &&
                  exhaustion.WorldMovement == movement,
                "World movement assigned");

            Check(pursuit != null &&
                  exhaustion != null &&
                  exhaustion.Pursuit == pursuit,
                "Pursuit controller assigned");

            Check(attacks != null &&
                  exhaustion != null &&
                  exhaustion.CriminalAttacks == attacks,
                "Criminal attacks assigned");

            Check(exhaustion != null &&
                  exhaustion.GameManager != null &&
                  exhaustion.GameManager.WorldMovement ==
                      movement,
                "Shared world movement controller");

            Check(exhaustion != null &&
                  pursuit != null &&
                  pursuit.GameManager ==
                      exhaustion.GameManager,
                "Shared pursuit game manager");

            Check(exhaustion != null &&
                  attacks != null &&
                  attacks.GameManager ==
                      exhaustion.GameManager,
                "Shared criminal attack game manager");

            Check(attacks != null &&
                  attacks.WorldMovement == movement,
                "Shared attack movement controller");

            Check(attacks != null &&
                  attacks.Pursuit == pursuit,
                "Shared attack pursuit controller");
        }

        private static void ValidateSettings(
            CriminalExhaustionController exhaustion,
            WorldMovementController movement,
            PursuitDistanceController pursuit,
            CriminalAttackController attacks)
        {
            Check(exhaustion != null &&
                  Equal(exhaustion.ExhaustionDuration, 120f),
                "Exhaustion duration is 120 seconds");

            Check(exhaustion != null &&
                  Equal(exhaustion.FinalMovementSpeed, 4.5f),
                "Final movement speed is 4.5");

            Check(exhaustion != null &&
                  Equal(exhaustion.FinalSuccessModifier, -4f),
                "Final success modifier is -4");

            Check(exhaustion != null &&
                  Equal(exhaustion.FinalWrongInputModifier, 3f),
                "Final wrong input modifier is 3");

            Check(exhaustion != null &&
                  Equal(exhaustion.FinalMissedModifier, 3f),
                "Final missed modifier is 3");

            Check(exhaustion != null &&
                  Equal(exhaustion.FinalPreparationDuration, 0.6f),
                "Final preparation duration is 0.6");

            Check(exhaustion != null &&
                  !exhaustion.ShowDebugOverlay,
                "Development overlay disabled");

            Check(movement != null &&
                  Equal(movement.BaseSpeed, 6f),
                "Original base speed retained");

            Check(movement != null &&
                  Equal(movement.SpeedMultiplier, 1f),
                "Original speed multiplier retained");

            Check(pursuit != null &&
                  Equal(pursuit.SuccessfulObstacleModifier, -3f),
                "Original success modifier retained");

            Check(pursuit != null &&
                  Equal(pursuit.WrongInputModifier, 5f),
                "Original wrong input modifier retained");

            Check(pursuit != null &&
                  Equal(pursuit.MissedObstacleModifier, 5f),
                "Original missed modifier retained");

            Check(attacks != null &&
                  Equal(attacks.PreparationDuration, 0.3f),
                "Original preparation duration retained");

            Check(pursuit != null &&
                  Equal(pursuit.VisibilityThreshold, 40f),
                "Visibility threshold retained");

            Check(pursuit != null &&
                  Equal(pursuit.EncounterThreshold, 10f),
                "Encounter threshold retained");
        }

        private static void ValidateTimeRules()
        {
            ExhaustionRules rules =
                new ExhaustionRules(120f);

            Check(Equal(rules.ElapsedTime, 0f),
                "Initial exhaustion time zero");

            Check(Equal(rules.NormalisedExhaustion, 0f),
                "Initial exhaustion zero");

            Check(!rules.IsFullyExhausted,
                "Not initially exhausted");

            rules.Tick(30f, true, false);

            Check(Equal(rules.ElapsedTime, 30f),
                "Running time accumulates");

            Check(Equal(rules.NormalisedExhaustion, 0.25f),
                "30 seconds produces 25 percent");

            rules.Tick(30f, true, true);

            Check(Equal(rules.ElapsedTime, 30f),
                "Pause freezes exhaustion");

            rules.Tick(30f, false, false);

            Check(Equal(rules.ElapsedTime, 30f),
                "Non-running states freeze exhaustion");

            rules.Tick(-5f, true, false);

            Check(Equal(rules.ElapsedTime, 30f),
                "Negative delta ignored");

            rules.Tick(0f, true, false);

            Check(Equal(rules.ElapsedTime, 30f),
                "Zero delta ignored");

            rules.Tick(float.NaN, true, false);

            Check(Equal(rules.ElapsedTime, 30f),
                "Invalid delta ignored");

            rules.Tick(30f, true, false);

            Check(Equal(rules.NormalisedExhaustion, 0.5f),
                "60 seconds produces 50 percent");

            rules.Tick(60f, true, false);

            Check(rules.IsFullyExhausted,
                "Maximum exhaustion reached");

            Check(Equal(rules.NormalisedExhaustion, 1f),
                "Maximum exhaustion equals one");

            rules.Tick(500f, true, false);

            Check(Equal(rules.ElapsedTime, 120f),
                "Exhaustion time clamps at duration");

            rules.SetElapsedTime(-10f);

            Check(Equal(rules.ElapsedTime, 0f),
                "Negative testing time clamped");

            rules.SetElapsedTime(500f);

            Check(Equal(rules.ElapsedTime, 120f),
                "Excessive testing time clamped");

            rules.Reset();

            Check(Equal(rules.ElapsedTime, 0f),
                "Reset clears exhaustion");

            Check(!rules.IsFullyExhausted,
                "Reset clears maximum exhaustion");
        }

        private static void ValidateInterpolation()
        {
            ExhaustionRules rules =
                new ExhaustionRules(120f);

            float[] times =
            {
                0f, 30f, 60f, 90f, 120f
            };

            float[] speeds =
            {
                6f, 5.625f, 5.25f, 4.875f, 4.5f
            };

            float[] successes =
            {
                -3f, -3.25f, -3.5f, -3.75f, -4f
            };

            float[] failures =
            {
                5f, 4.5f, 4f, 3.5f, 3f
            };

            float[] preparation =
            {
                0.3f, 0.375f, 0.45f, 0.525f, 0.6f
            };

            for (int i = 0; i < times.Length; i++)
            {
                rules.SetElapsedTime(times[i]);

                Check(
                    Equal(
                        rules.Evaluate(6f, 4.5f),
                        speeds[i]),
                    $"Speed at {times[i]} seconds"
                );

                Check(
                    Equal(
                        rules.Evaluate(-3f, -4f),
                        successes[i]),
                    $"Success at {times[i]} seconds"
                );

                Check(
                    Equal(
                        rules.Evaluate(5f, 3f),
                        failures[i]),
                    $"Failure at {times[i]} seconds"
                );

                Check(
                    Equal(
                        rules.Evaluate(0.3f, 0.6f),
                        preparation[i]),
                    $"Preparation at {times[i]} seconds"
                );
            }
        }

        private static void ValidateSpeedComposition()
        {
            Check(
                Equal(
                    ExhaustionRules.CombineSpeed(
                        6f, 1f, 1f),
                    6f),
                "Neutral multipliers preserve speed"
            );

            Check(
                Equal(
                    ExhaustionRules.CombineSpeed(
                        6f, 0.75f, 1f),
                    4.5f),
                "Exhaustion independently reduces speed"
            );

            Check(
                Equal(
                    ExhaustionRules.CombineSpeed(
                        6f, 1f, 1.05f),
                    6.3f),
                "Future single Flow increment"
            );

            Check(
                Equal(
                    ExhaustionRules.CombineSpeed(
                        6f, 1f, 1.5f),
                    9f),
                "Future maximum Flow speed"
            );

            Check(
                Equal(
                    ExhaustionRules.CombineSpeed(
                        6f, 0.75f, 1.5f),
                    6.75f),
                "Exhaustion and Flow combine correctly"
            );

            Check(
                Equal(
                    ExhaustionRules.CombineSpeed(
                        6f, 0.875f, 1.2f),
                    6.3f),
                "Intermediate multipliers combine"
            );

            Check(
                Equal(
                    ExhaustionRules.CombineSpeed(
                        6f, 0.75f, 1f),
                    4.5f),
                "Flow reset preserves exhaustion"
            );

            Check(
                Equal(
                    ExhaustionRules.CombineSpeed(
                        6f, -1f, 1f),
                    0f),
                "Negative exhaustion multiplier prevented"
            );
        }

        private static void ValidateIntegration(
            CriminalExhaustionController exhaustion,
            WorldMovementController movement,
            PursuitDistanceController pursuit,
            CriminalAttackController attacks)
        {
            Check(movement != null &&
                  Equal(movement.ExhaustionMultiplier, 1f),
                "Initial exhaustion multiplier neutral");

            Check(movement != null &&
                  Equal(movement.FlowMultiplier, 1f),
                "Flow inactive in M6.1");

            Check(pursuit != null &&
                  !pursuit.HasDynamicObstacleModifiers,
                "No dynamic modifiers before Play Mode");

            Check(pursuit != null &&
                  Equal(
                      pursuit.EffectiveSuccessfulObstacleModifier,
                      -3f),
                "Initial effective success modifier");

            Check(pursuit != null &&
                  Equal(
                      pursuit.EffectiveWrongInputModifier,
                      5f),
                "Initial effective wrong input modifier");

            Check(pursuit != null &&
                  Equal(
                      pursuit.EffectiveMissedObstacleModifier,
                      5f),
                "Initial effective missed modifier");

            Check(attacks != null &&
                  Equal(
                      attacks.EffectivePreparationDuration,
                      0.3f),
                "Initial effective attack preparation");

            Check(exhaustion != null &&
                  Equal(exhaustion.ActivePursuitTime, 0f),
                "Initial active pursuit time zero");

            Check(exhaustion != null &&
                  Equal(exhaustion.NormalisedExhaustion, 0f),
                "Initial exhaustion level zero");

            Check(typeof(WorldMovementController)
                    .GetMethod("SetFlowMultiplier") != null,
                "Future Flow setter available");

            Check(typeof(WorldMovementController)
                    .GetMethod("SetExhaustionMultiplier") != null,
                "Independent exhaustion setter available");

            Check(FindComponent<QTEManager>() != null,
                "QTE manager retained");

            Check(FindComponent<AlleywayGenerator>() != null,
                "Alleyway generation retained");

            Check(FindComponent<RoadChoiceController>() != null,
                "Road choice controller retained");

            Check(FindComponent<RoadCinematicController>() != null,
                "Road cinematic controller retained");

            Check(FindComponent<CombatQTEController>() != null,
                "Combat controller retained");

            Check(FindComponent<ApprehensionController>() != null,
                "Apprehension controller retained");

            EncounterRecoveryController recovery =
                FindComponent<EncounterRecoveryController>();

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
                {
                    return component;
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
