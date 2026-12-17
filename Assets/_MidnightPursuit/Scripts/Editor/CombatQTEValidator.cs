
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using MidnightPursuit.Core;
using MidnightPursuit.Combat;
using MidnightPursuit.QTE;
using MidnightPursuit.Pursuit;
using MidnightPursuit.Environment;

namespace MidnightPursuit.Editor
{
    public static class CombatQTEValidator
    {
        private static int passed;
        private static int failed;

        [MenuItem(
            "Midnight Pursuit/Validation/Milestone 5.2")]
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
                "=== MIDNIGHT PURSUIT: MILESTONE 5.2 ==="
            );

            CombatQTEController combat =
                FindComponent<CombatQTEController>();

            CombatReactionController reactions =
                FindComponent<CombatReactionController>();

            ValidateReferences(combat, reactions);
            ValidateSettings(combat);
            ValidateTiming(combat);
            ValidateGeneration();
            ValidateScoring();
            ValidateIntegration(combat);
            ValidateInitialState(combat, reactions);

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} " +
                $"passed. {failed} failed. ==="
            );

            if (failed == 0)
            {
                Debug.Log(
                    "Milestone 5.2 validation PASSED."
                );
            }
            else
            {
                Debug.LogError(
                    "Milestone 5.2 validation FAILED."
                );
            }
        }

        private static void ValidateReferences(
            CombatQTEController combat,
            CombatReactionController reactions)
        {
            Check(combat != null,
                "Combat QTE controller exists");

            Check(combat != null &&
                  combat.isActiveAndEnabled,
                "Combat QTE controller enabled");

            Check(reactions != null,
                "Reaction controller exists");

            Check(reactions != null &&
                  reactions.isActiveAndEnabled,
                "Reaction controller enabled");

            Check(combat != null &&
                  combat.GameManager != null,
                "Game manager assigned");

            Check(combat != null &&
                  combat.Encounter != null,
                "Encounter controller assigned");

            Check(combat != null &&
                  combat.QTEManager != null,
                "QTE manager assigned");

            Check(combat != null &&
                  combat.Reactions == reactions &&
                  reactions != null,
                "Correct reaction controller assigned");

            Check(reactions != null &&
                  reactions.GameManager != null,
                "Reaction game manager assigned");

            Check(reactions != null &&
                  reactions.PlayerVisual != null,
                "Player visual assigned");

            Check(reactions != null &&
                  reactions.CriminalVisual != null,
                "Criminal visual assigned");

            Check(reactions != null &&
                  reactions.PlayerVisual != null &&
                  reactions.PlayerVisual
                      .GetComponentInChildren
                          <SpriteRenderer>(true) != null,
                "Player SpriteRenderer available");

            Check(reactions != null &&
                  reactions.CriminalVisual != null &&
                  reactions.CriminalVisual
                      .GetComponentInChildren
                          <SpriteRenderer>(true) != null,
                "Criminal SpriteRenderer available");
        }

        private static void ValidateSettings(
            CombatQTEController combat)
        {
            Check(combat != null &&
                  Mathf.Approximately(
                      combat.CombatDuration, 10f),
                "Combat duration is ten seconds");

            Check(combat != null &&
                  combat.ChallengeCount == 10,
                "Ten combat challenges");

            Check(combat != null &&
                  combat.RequiredSuccesses == 7,
                "Seven successes required");

            Check(combat != null &&
                  combat.MaximumConsecutiveDirections == 2,
                "Consecutive direction limit is two");

            Check(combat != null &&
                  Mathf.Approximately(
                      combat.EarlyTolerance, 0.3f),
                "Early tolerance is 0.3");

            Check(combat != null &&
                  Mathf.Approximately(
                      combat.LateTolerance, 0.3f),
                "Late tolerance is 0.3");

            Check(combat != null &&
                  combat.Reactions != null &&
                  Mathf.Approximately(
                      combat.Reactions.ReactionDuration,
                      0.25f),
                "Reaction duration is 0.25");
        }

        private static void ValidateTiming(
            CombatQTEController combat)
        {
            Check(combat != null &&
                  combat.HasValidTiming(),
                "Timing configuration valid");

            Check(combat != null &&
                  Mathf.Approximately(
                      combat.ChallengeInterval, 1f),
                "Challenge interval is one second");

            Check(combat != null &&
                  Mathf.Approximately(
                      combat.GetChallengeStartTime(0),
                      0f),
                "First challenge starts at zero");

            Check(combat != null &&
                  Mathf.Approximately(
                      combat.GetChallengeTargetTime(0),
                      0.5f),
                "First target is 0.5 seconds");

            Check(combat != null &&
                  Mathf.Approximately(
                      combat.GetChallengeStartTime(9),
                      9f),
                "Last challenge starts at nine seconds");

            Check(combat != null &&
                  Mathf.Approximately(
                      combat.GetChallengeTargetTime(9),
                      9.5f),
                "Last target is 9.5 seconds");

            Check(combat != null &&
                  combat.GetChallengeTargetTime(0) -
                  combat.EarlyTolerance >= 0f,
                "First window inside sequence");

            Check(combat != null &&
                  combat.GetChallengeTargetTime(9) +
                  combat.LateTolerance <
                  combat.CombatDuration,
                "Last window inside sequence");

            bool noOverlap = combat != null;
            bool allWindowsInsideSlots = combat != null;

            if (combat != null)
            {
                for (int i = 0;
                     i < combat.ChallengeCount;
                     i++)
                {
                    float start =
                        combat.GetChallengeStartTime(i);

                    float target =
                        combat.GetChallengeTargetTime(i);

                    float windowStart =
                        target - combat.EarlyTolerance;

                    float windowEnd =
                        target + combat.LateTolerance;

                    if (windowStart < start ||
                        windowEnd >
                            start + combat.ChallengeInterval)
                    {
                        allWindowsInsideSlots = false;
                    }

                    if (i > 0)
                    {
                        float previousEnd =
                            combat.GetChallengeTargetTime(i - 1) +
                            combat.LateTolerance;

                        if (previousEnd >= windowStart)
                        {
                            noOverlap = false;
                        }
                    }
                }
            }

            Check(noOverlap,
                "Combat activation windows never overlap");

            Check(allWindowsInsideSlots,
                "Every window remains inside its slot");
        }

        private static void ValidateGeneration()
        {
            bool correctLength = true;
            bool validDirections = true;
            bool repeatLimit = true;
            bool allDirectionsPresent = true;
            bool balancedDistribution = true;
            bool differentSequences = false;

            QTEDirection[] first =
                CombatSequenceGenerator.Generate(
                    10, 2, 0
                );

            for (int seed = 0; seed < 200; seed++)
            {
                QTEDirection[] sequence =
                    CombatSequenceGenerator.Generate(
                        10, 2, seed
                    );

                if (sequence.Length != 10)
                    correctLength = false;

                int up = 0;
                int down = 0;
                int left = 0;
                int right = 0;

                int consecutive = 0;

                for (int i = 0;
                     i < sequence.Length;
                     i++)
                {
                    switch (sequence[i])
                    {
                        case QTEDirection.Up:
                            up++;
                            break;

                        case QTEDirection.Down:
                            down++;
                            break;

                        case QTEDirection.Left:
                            left++;
                            break;

                        case QTEDirection.Right:
                            right++;
                            break;

                        default:
                            validDirections = false;
                            break;
                    }

                    if (i > 0 &&
                        sequence[i] == sequence[i - 1])
                    {
                        consecutive++;
                    }
                    else
                    {
                        consecutive = 1;
                    }

                    if (consecutive > 2)
                        repeatLimit = false;

                    if (i < first.Length &&
                        sequence[i] != first[i])
                    {
                        differentSequences = true;
                    }
                }

                if (up == 0 ||
                    down == 0 ||
                    left == 0 ||
                    right == 0)
                {
                    allDirectionsPresent = false;
                }

                if (up < 2 || up > 3 ||
                    down < 2 || down > 3 ||
                    left < 2 || left > 3 ||
                    right < 2 || right > 3)
                {
                    balancedDistribution = false;
                }
            }

            Check(correctLength,
                "200 sequences contain ten challenges");

            Check(validDirections,
                "Only valid directions generated");

            Check(repeatLimit,
                "Maximum repetition limit respected");

            Check(allDirectionsPresent,
                "All four directions appear");

            Check(balancedDistribution,
                "Every direction appears two or three times");

            Check(differentSequences,
                "Different seeds produce variation");

            QTEDirection[] a =
                CombatSequenceGenerator.Generate(
                    10, 2, 123
                );

            QTEDirection[] b =
                CombatSequenceGenerator.Generate(
                    10, 2, 123
                );

            bool deterministic =
                a.Length == b.Length;

            for (int i = 0;
                 i < Mathf.Min(a.Length, b.Length);
                 i++)
            {
                if (a[i] != b[i])
                    deterministic = false;
            }

            Check(deterministic,
                "Seeded generation is reproducible");

            Check(
                CombatSequenceGenerator.Generate(
                    1, 2, 1
                ).Length == 1,
                "Single challenge generation works"
            );
        }

        private static void ValidateScoring()
        {
            CombatOutcome perfect =
                new CombatOutcome(
                    10, 10, 0, 0, 7, 10f
                );

            CombatOutcome threshold =
                new CombatOutcome(
                    10, 7, 1, 2, 7, 10f
                );

            CombatOutcome below =
                new CombatOutcome(
                    10, 6, 2, 2, 7, 10f
                );

            CombatOutcome zero =
                new CombatOutcome(
                    10, 0, 0, 10, 7, 10f
                );

            Check(perfect.WasSuccessful,
                "Ten successes wins combat");

            Check(threshold.WasSuccessful,
                "Seven successes wins combat");

            Check(!below.WasSuccessful,
                "Six successes fails combat");

            Check(!zero.WasSuccessful,
                "Zero successes fails combat");

            Check(threshold.FailedChallenges == 3,
                "Wrong and missed results combined");

            Check(Mathf.Approximately(
                      threshold.SuccessRate, 0.7f),
                "Success rate calculated correctly");

            Check(
                threshold.SuccessfulChallenges +
                threshold.FailedChallenges ==
                threshold.TotalChallenges,
                "Outcome counts account for all challenges"
            );

            Check(Mathf.Approximately(
                      threshold.Duration, 10f),
                "Outcome retains combat duration");
        }

        private static void ValidateIntegration(
            CombatQTEController combat)
        {
            Check(combat != null &&
                  combat.Encounter != null &&
                  combat.GameManager ==
                      combat.Encounter.GameManager,
                "Shared encounter game manager");

            Check(combat != null &&
                  combat.Encounter != null &&
                  combat.QTEManager ==
                      combat.Encounter.QTEManager,
                "Shared encounter QTE manager");

            Check(combat != null &&
                  combat.Reactions != null &&
                  combat.GameManager ==
                      combat.Reactions.GameManager,
                "Shared reaction game manager");

            Check(combat != null &&
                  combat.Encounter != null &&
                  combat.Reactions != null &&
                  combat.Reactions.PlayerVisual ==
                      combat.Encounter.PlayerVisual,
                "Correct player visual shared");

            Check(combat != null &&
                  combat.Encounter != null &&
                  combat.Reactions != null &&
                  combat.Reactions.CriminalVisual ==
                      combat.Encounter.CriminalVisual,
                "Correct criminal visual shared");

            Check(combat != null &&
                  combat.Encounter != null &&
                  combat.Reactions != null &&
                  combat.Reactions.PlayerVisual !=
                      combat.Encounter.Player,
                "Player reaction does not modify root");

            Check(combat != null &&
                  combat.Encounter != null &&
                  combat.Encounter.Criminal != null &&
                  combat.Reactions != null &&
                  combat.Reactions.CriminalVisual !=
                      combat.Encounter.Criminal.transform,
                "Criminal reaction does not modify root");

            Check(GameManager.CanTransition(
                      GameState.Combat,
                      GameState.Apprehension),
                "Successful combat transition supported");

            Check(GameManager.CanTransition(
                      GameState.Combat,
                      GameState.Running),
                "Failed combat transition supported");

            Check(typeof(CombatEncounterController)
                      .GetMethod(
                          "DebugReturnToPursuit"
                      ) != null,
                "Temporary return method is public");

            Check(FindComponent
                      <CriminalAttackController>() != null,
                "Criminal attack controller retained");

            Check(FindComponent
                      <AlleywayGenerator>() != null,
                "Alleyway generator retained");

            Check(FindComponent
                      <RoadChoiceController>() != null,
                "Road choice controller retained");

            Check(FindComponent
                      <RoadCinematicController>() != null,
                "Road cinematic controller retained");
        }

        private static void ValidateInitialState(
            CombatQTEController combat,
            CombatReactionController reactions)
        {
            Check(combat != null &&
                  !combat.IsSequenceActive,
                "Sequence initially inactive");

            Check(combat != null &&
                  combat.SuccessfulChallenges == 0,
                "Initial successes zero");

            Check(combat != null &&
                  combat.WrongInputs == 0,
                "Initial wrong inputs zero");

            Check(combat != null &&
                  combat.MissedChallenges == 0,
                "Initial missed challenges zero");

            Check(combat != null &&
                  combat.LastOutcome == null,
                "No initial combat outcome");

            Check(reactions != null &&
                  !reactions.IsReacting,
                "No initial character reaction");

            Check(typeof(CombatQTEController)
                      .GetEvent(
                          "OnSequenceCompleted"
                      ) != null,
                "Combat outcome event available");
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
