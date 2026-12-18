
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using MidnightPursuit.Core;
using MidnightPursuit.Combat;
using MidnightPursuit.Difficulty;
using MidnightPursuit.Pursuit;

namespace MidnightPursuit.Editor
{
    public static class CombatDifficultyValidator
    {
        private static int passed;
        private static int failed;

        [MenuItem(
            "Midnight Pursuit/Validation/Milestone 6.3")]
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
                "=== MIDNIGHT PURSUIT: MILESTONE 6.3 ==="
            );

            ValidateReferences();
            ValidateSettings();
            ValidateInterpolation();
            ValidateBoundaries();
            ValidateCombatOutcomes();
            ValidateApprehension();
            ValidateIntegration();

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} " +
                $"passed. {failed} failed. ==="
            );

            if (failed == 0)
            {
                Debug.Log(
                    "Milestone 6.3 validation PASSED."
                );
            }
            else
            {
                Debug.LogError(
                    "Milestone 6.3 validation FAILED."
                );
            }
        }

        private static void ValidateReferences()
        {
            CombatDifficultyController difficulty =
                FindComponent<CombatDifficultyController>();

            Check(difficulty != null,
                "Difficulty controller exists");

            Check(difficulty != null &&
                  difficulty.isActiveAndEnabled,
                "Difficulty controller enabled");

            Check(difficulty != null &&
                  difficulty.GameManager != null,
                "Game manager assigned");

            Check(difficulty != null &&
                  difficulty.Exhaustion != null,
                "Exhaustion assigned");

            Check(difficulty != null &&
                  difficulty.Combat != null,
                "Combat assigned");

            Check(difficulty != null &&
                  difficulty.Apprehension != null,
                "Apprehension assigned");

            Check(difficulty != null &&
                  difficulty.Exhaustion != null &&
                  difficulty.Exhaustion.GameManager ==
                      difficulty.GameManager,
                "Exhaustion shares game manager");

            Check(difficulty != null &&
                  difficulty.Combat != null &&
                  difficulty.Combat.GameManager ==
                      difficulty.GameManager,
                "Combat shares game manager");

            Check(difficulty != null &&
                  difficulty.Apprehension != null &&
                  difficulty.Apprehension.GameManager ==
                      difficulty.GameManager,
                "Apprehension shares game manager");

            Check(difficulty != null &&
                  difficulty.Combat != null &&
                  difficulty.Combat.DifficultyController ==
                      difficulty,
                "Combat references difficulty controller");

            Check(difficulty != null &&
                  difficulty.Apprehension != null &&
                  difficulty.Apprehension
                      .DifficultyController == difficulty,
                "Apprehension references difficulty controller");
        }

        private static void ValidateSettings()
        {
            CombatDifficultyController difficulty =
                FindComponent<CombatDifficultyController>();

            CombatQTEController combat =
                FindComponent<CombatQTEController>();

            ApprehensionController apprehension =
                FindComponent<ApprehensionController>();

            Check(difficulty != null &&
                  difficulty.FinalRequiredSuccesses == 5,
                "Final required successes five");

            Check(difficulty != null &&
                  Equal(difficulty.FinalEarlyTolerance, 0.45f),
                "Final early tolerance 0.45");

            Check(difficulty != null &&
                  Equal(difficulty.FinalLateTolerance, 0.45f),
                "Final late tolerance 0.45");

            Check(difficulty != null &&
                  Equal(difficulty.FinalProgressPerPress, 10f),
                "Final progress per press ten");

            Check(difficulty != null &&
                  Equal(difficulty.FinalDecayPerSecond, 2f),
                "Final decay two");

            Check(difficulty != null &&
                  difficulty.ShowDebugOverlay,
                "Development overlay enabled");

            Check(combat != null &&
                  Equal(combat.CombatDuration, 10f),
                "Combat duration unchanged");

            Check(combat != null &&
                  combat.ChallengeCount == 10,
                "Challenge count unchanged");

            Check(combat != null &&
                  combat.RequiredSuccesses == 7,
                "Initial success requirement seven");

            Check(combat != null &&
                  Equal(combat.EarlyTolerance, 0.3f),
                "Initial early tolerance 0.3");

            Check(combat != null &&
                  Equal(combat.LateTolerance, 0.3f),
                "Initial late tolerance 0.3");

            Check(apprehension != null &&
                  Equal(apprehension.ApprehensionDuration, 6f),
                "Apprehension duration unchanged");

            Check(apprehension != null &&
                  Equal(apprehension.ProgressPerPress, 6f),
                "Initial progress per press six");

            Check(apprehension != null &&
                  Equal(apprehension.DecayPerSecond, 5f),
                "Initial decay five");
        }

        private static void ValidateInterpolation()
        {
            CombatDifficultySnapshot early =
                Calculate(0f);

            CombatDifficultySnapshot middle =
                Calculate(0.5f);

            CombatDifficultySnapshot late =
                Calculate(1f);

            Check(Equal(early.Exhaustion, 0f),
                "Early exhaustion recorded");

            Check(early.RequiredSuccesses == 7,
                "Early required successes seven");

            Check(Equal(early.EarlyTolerance, 0.3f),
                "Early early-tolerance correct");

            Check(Equal(early.LateTolerance, 0.3f),
                "Early late-tolerance correct");

            Check(Equal(early.ProgressPerPress, 6f),
                "Early progress gain correct");

            Check(Equal(early.DecayPerSecond, 5f),
                "Early decay correct");

            Check(Equal(middle.Exhaustion, 0.5f),
                "Middle exhaustion recorded");

            Check(middle.RequiredSuccesses == 6,
                "Middle required successes six");

            Check(Equal(middle.EarlyTolerance, 0.375f),
                "Middle early-tolerance correct");

            Check(Equal(middle.LateTolerance, 0.375f),
                "Middle late-tolerance correct");

            Check(Equal(middle.ProgressPerPress, 8f),
                "Middle progress gain correct");

            Check(Equal(middle.DecayPerSecond, 3.5f),
                "Middle decay correct");

            Check(Equal(late.Exhaustion, 1f),
                "Late exhaustion recorded");

            Check(late.RequiredSuccesses == 5,
                "Late required successes five");

            Check(Equal(late.EarlyTolerance, 0.45f),
                "Late early-tolerance correct");

            Check(Equal(late.LateTolerance, 0.45f),
                "Late late-tolerance correct");

            Check(Equal(late.ProgressPerPress, 10f),
                "Late progress gain correct");

            Check(Equal(late.DecayPerSecond, 2f),
                "Late decay correct");

            Check(Equal(early.TotalInputWindow, 0.6f),
                "Early total input window");

            Check(Equal(middle.TotalInputWindow, 0.75f),
                "Middle total input window");

            Check(Equal(late.TotalInputWindow, 0.9f),
                "Late total input window");

            Check(Calculate(0.24f).RequiredSuccesses == 7,
                "Requirement remains seven below 25%");

            Check(Calculate(0.25f).RequiredSuccesses == 6,
                "Requirement becomes six at 25%");

            Check(Calculate(0.75f).RequiredSuccesses == 6,
                "Requirement remains six at 75%");

            Check(Calculate(0.76f).RequiredSuccesses == 5,
                "Requirement becomes five above 75%");
        }

        private static void ValidateBoundaries()
        {
            Check(Equal(Calculate(-1f).Exhaustion, 0f),
                "Negative exhaustion clamped");

            Check(Equal(Calculate(2f).Exhaustion, 1f),
                "Excess exhaustion clamped");

            Check(Equal(
                    Calculate(float.NaN).Exhaustion,
                    0f),
                "NaN exhaustion handled");

            CombatDifficultySnapshot invalid =
                CombatDifficultyRules.Calculate(
                    1f,
                    10,
                    1f,
                    7,
                    100,
                    0.3f,
                    5f,
                    0.3f,
                    5f,
                    6f,
                    200f,
                    5f,
                    -10f
                );

            Check(invalid.RequiredSuccesses == 10,
                "Requirement capped at challenge count");

            Check(Equal(invalid.EarlyTolerance, 0.49f),
                "Early tolerance safely capped");

            Check(Equal(invalid.LateTolerance, 0.49f),
                "Late tolerance safely capped");

            Check(invalid.TotalInputWindow < 1f,
                "Adjacent challenge windows cannot overlap");

            Check(Equal(invalid.ProgressPerPress, 100f),
                "Progress gain capped at 100");

            Check(Equal(invalid.DecayPerSecond, 0f),
                "Negative decay prevented");

            CombatDifficultySnapshot minimum =
                CombatDifficultyRules.Calculate(
                    1f,
                    10,
                    1f,
                    7,
                    -5,
                    0.3f,
                    -1f,
                    0.3f,
                    -1f,
                    6f,
                    -5f,
                    5f,
                    0f
                );

            Check(minimum.RequiredSuccesses == 1,
                "Minimum success requirement one");

            Check(minimum.EarlyTolerance > 0f,
                "Early tolerance remains positive");

            Check(minimum.LateTolerance > 0f,
                "Late tolerance remains positive");

            Check(minimum.ProgressPerPress > 0f,
                "Progress gain remains positive");

            bool monotonic = true;

            CombatDifficultySnapshot previous =
                Calculate(0f);

            for (int i = 1; i <= 100; i++)
            {
                CombatDifficultySnapshot current =
                    Calculate(i / 100f);

                if (current.RequiredSuccesses >
                        previous.RequiredSuccesses ||
                    current.EarlyTolerance <
                        previous.EarlyTolerance ||
                    current.LateTolerance <
                        previous.LateTolerance ||
                    current.ProgressPerPress <
                        previous.ProgressPerPress ||
                    current.DecayPerSecond >
                        previous.DecayPerSecond)
                {
                    monotonic = false;
                }

                previous = current;
            }

            Check(monotonic,
                "Difficulty never increases with exhaustion");

            CombatDifficultySnapshot first =
                Calculate(0.25f);

            CombatDifficultySnapshot second =
                Calculate(1f);

            Check(!ReferenceEquals(first, second),
                "Calculations create independent snapshots");

            Check(Equal(first.Exhaustion, 0.25f),
                "Later calculation preserves earlier snapshot");

            Check(first.RequiredSuccesses == 6,
                "Earlier success requirement preserved");
        }

        private static void ValidateCombatOutcomes()
        {
            Check(Outcome(7, 0f).WasSuccessful,
                "Seven successes win early combat");

            Check(!Outcome(6, 0f).WasSuccessful,
                "Six successes fail early combat");

            Check(Outcome(6, 0.5f).WasSuccessful,
                "Six successes win middle combat");

            Check(!Outcome(5, 0.5f).WasSuccessful,
                "Five successes fail middle combat");

            Check(Outcome(5, 1f).WasSuccessful,
                "Five successes win late combat");

            Check(!Outcome(4, 1f).WasSuccessful,
                "Four successes fail late combat");

            Check(Outcome(10, 0f).WasSuccessful,
                "Perfect early combat succeeds");

            Check(!Outcome(0, 1f).WasSuccessful,
                "Zero successes still fail late combat");

            Check(Outcome(5, 1f).RequiredSuccesses == 5,
                "Outcome records captured requirement");
        }

        private static void ValidateApprehension()
        {
            ApprehensionProgress early =
                NewAttempt(0f);

            ApprehensionProgress middle =
                NewAttempt(0.5f);

            ApprehensionProgress late =
                NewAttempt(1f);

            early.RegisterPress();
            middle.RegisterPress();
            late.RegisterPress();

            Check(Equal(early.Progress, 6f),
                "Early press grants six progress");

            Check(Equal(middle.Progress, 8f),
                "Middle press grants eight progress");

            Check(Equal(late.Progress, 10f),
                "Late press grants ten progress");

            early.Tick(1f);
            middle.Tick(1f);
            late.Tick(1f);

            Check(Equal(early.Progress, 1f),
                "Early decay removes five progress");

            Check(Equal(middle.Progress, 4.5f),
                "Middle decay removes 3.5 progress");

            Check(Equal(late.Progress, 8f),
                "Late decay removes two progress");

            Check(PressesWithoutDecay(0f) == 17,
                "Early minimum presses seventeen");

            Check(PressesWithoutDecay(0.5f) == 13,
                "Middle minimum presses thirteen");

            Check(PressesWithoutDecay(1f) == 10,
                "Late minimum presses ten");

            ApprehensionProgress timeout =
                NewAttempt(1f);

            timeout.Tick(6f);

            Check(timeout.HasExpired,
                "Maximum exhaustion retains six-second limit");

            Check(!timeout.IsSuccessful,
                "No input still fails at maximum exhaustion");

            Check(SimulatePresses(0f, 4),
                "Four presses per second win early attempt");

            Check(!SimulatePresses(0f, 2),
                "Two presses per second fail early attempt");

            Check(SimulatePresses(1f, 2),
                "Two presses per second win late attempt");
        }

        private static void ValidateIntegration()
        {
            CombatDifficultyController difficulty =
                FindComponent<CombatDifficultyController>();

            PursuitDistanceController pursuit =
                FindComponent<PursuitDistanceController>();

            FlowController flow =
                FindComponent<FlowController>();

            EncounterRecoveryController recovery =
                FindComponent<EncounterRecoveryController>();

            CriminalExhaustionController exhaustion =
                FindComponent<CriminalExhaustionController>();

            Check(difficulty != null &&
                  !difficulty.HasActiveSnapshot,
                "Initial scene has no active snapshot");

            Check(difficulty != null &&
                  difficulty.TotalSnapshotsCaptured == 0,
                "Initial snapshot count zero");

            Check(pursuit != null &&
                  Equal(pursuit.StartingDistance, 60f),
                "Human starting distance retained");

            Check(pursuit != null &&
                  Equal(pursuit.WrongInputModifier, 10f),
                "Human incorrect input penalty retained");

            Check(pursuit != null &&
                  Equal(pursuit.EncounterThreshold, 5f),
                "Human encounter threshold retained");

            Check(pursuit != null &&
                  Equal(pursuit.VisibilityThreshold, 40f),
                "Visibility threshold retained");

            Check(flow != null &&
                  Equal(flow.BonusPerSuccess, 0.05f),
                "Flow bonus retained");

            Check(flow != null &&
                  Equal(flow.MaximumBonus, 0.5f),
                "Flow cap retained");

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

            Check(exhaustion != null &&
                  Equal(exhaustion.ExhaustionDuration, 120f),
                "Exhaustion duration retained");

            Check(typeof(CombatDifficultyController)
                    .GetEvent("OnDifficultyCaptured") != null,
                "Snapshot capture event available");

            Check(typeof(CombatDifficultyController)
                    .GetEvent("OnDifficultyReleased") != null,
                "Snapshot release event available");

            bool canCalculate =
                difficulty != null &&
                difficulty.Combat != null &&
                difficulty.Apprehension != null;

            CombatDifficultySnapshot sceneSnapshot =
                canCalculate
                    ? difficulty.CalculateDifficulty(1f)
                    : null;

            Check(sceneSnapshot != null &&
                  sceneSnapshot.RequiredSuccesses == 5,
                "Scene settings produce late combat requirement");

            Check(sceneSnapshot != null &&
                  Equal(sceneSnapshot.ProgressPerPress, 10f),
                "Scene settings produce late apprehension gain");

            Check(sceneSnapshot != null &&
                  Equal(sceneSnapshot.TotalInputWindow, 0.9f),
                "Scene settings produce late input window");

            Check(sceneSnapshot != null &&
                  Equal(sceneSnapshot.DecayPerSecond, 2f),
                "Scene settings produce late decay");
        }

        private static CombatDifficultySnapshot Calculate(
            float exhaustion)
        {
            return CombatDifficultyRules.Calculate(
                exhaustion,
                10,
                1f,
                7,
                5,
                0.3f,
                0.45f,
                0.3f,
                0.45f,
                6f,
                10f,
                5f,
                2f
            );
        }

        private static CombatOutcome Outcome(
            int successes,
            float exhaustion)
        {
            return new CombatOutcome(
                10,
                successes,
                10 - successes,
                0,
                Calculate(exhaustion).RequiredSuccesses,
                10f
            );
        }

        private static ApprehensionProgress NewAttempt(
            float exhaustion)
        {
            CombatDifficultySnapshot snapshot =
                Calculate(exhaustion);

            return new ApprehensionProgress(
                6f,
                snapshot.ProgressPerPress,
                snapshot.DecayPerSecond
            );
        }

        private static int PressesWithoutDecay(
            float exhaustion)
        {
            ApprehensionProgress attempt =
                NewAttempt(exhaustion);

            int count = 0;

            while (!attempt.IsFinished && count < 100)
            {
                attempt.RegisterPress();
                count++;
            }

            return count;
        }

        private static bool SimulatePresses(
            float exhaustion,
            int pressesPerSecond)
        {
            ApprehensionProgress attempt =
                NewAttempt(exhaustion);

            float interval = 1f / pressesPerSecond;

            int maximumPresses = 6 * pressesPerSecond;

            for (int i = 0;
                 i < maximumPresses && !attempt.IsFinished;
                 i++)
            {
                attempt.RegisterPress();

                if (!attempt.IsFinished)
                    attempt.Tick(interval);
            }

            return attempt.IsSuccessful;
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
