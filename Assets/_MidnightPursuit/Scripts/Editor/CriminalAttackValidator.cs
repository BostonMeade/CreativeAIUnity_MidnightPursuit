
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using MidnightPursuit.Core;
using MidnightPursuit.Environment;
using MidnightPursuit.Pursuit;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Editor
{
    public static class CriminalAttackValidator
    {
        private static int passed;
        private static int failed;

        [MenuItem(
            "Midnight Pursuit/Validation/Milestone 4.3")]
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
                    "Open Gameplay before validation."
                );
                return;
            }

            Debug.Log(
                "=== MIDNIGHT PURSUIT: MILESTONE 4.3 ==="
            );

            CriminalAttackController attack =
                FindComponent<CriminalAttackController>();

            ValidateReferences(attack);
            ValidateSettings(attack);
            ValidatePrefab(attack);
            ValidateScheduling(attack);
            ValidateIntegration(attack);

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} " +
                $"passed. {failed} failed. ==="
            );

            if (failed == 0)
            {
                Debug.Log(
                    "Milestone 4.3 validation PASSED."
                );
            }
            else
            {
                Debug.LogError(
                    "Milestone 4.3 validation FAILED."
                );
            }
        }

        private static void ValidateReferences(
            CriminalAttackController attack)
        {
            Check(attack != null,
                "Attack controller exists");

            Check(attack != null &&
                  attack.isActiveAndEnabled,
                "Attack controller enabled");

            Check(attack != null &&
                  attack.Criminal != null,
                "Criminal assigned");

            Check(attack != null &&
                  attack.Pursuit != null,
                "Pursuit controller assigned");

            Check(attack != null &&
                  attack.GameManager != null,
                "Game manager assigned");

            Check(attack != null &&
                  attack.WorldMovement != null,
                "World movement assigned");

            Check(attack != null &&
                  attack.QTEManager != null,
                "QTE manager assigned");

            Check(attack != null &&
                  attack.ActivationZone != null,
                "Activation zone assigned");

            Check(attack != null &&
                  attack.PlayerActions != null,
                "Player actions assigned");

            Check(attack != null &&
                  attack.EnvironmentalObstacleParent
                      != null,
                "Environmental parent assigned");

            Check(attack != null &&
                  attack.ThrownObjectParent != null,
                "Thrown-object parent assigned");

            Check(attack != null &&
                  attack.ThrownObjectPrefab != null,
                "Thrown-object prefab assigned");

            Check(attack != null &&
                  attack.EnvironmentalObstacleParent
                      != null &&
                  attack.ThrownObjectParent != null &&
                  attack.EnvironmentalObstacleParent !=
                      attack.ThrownObjectParent,
                "Separate obstacle containers");
        }

        private static void ValidateSettings(
            CriminalAttackController attack)
        {
            Check(attack != null &&
                  Mathf.Approximately(
                      attack.PreparationDuration, 0.3f),
                "Preparation duration configured");

            Check(attack != null &&
                  Mathf.Approximately(
                      attack.MinimumWarningTime, 0.5f),
                "Minimum warning time configured");

            Check(attack != null &&
                  Mathf.Approximately(
                      attack.WindowClearance, 0.35f),
                "Window clearance configured");

            Check(attack != null &&
                  Mathf.Approximately(
                      attack.ThrowArcHeight, 0.8f),
                "Throw arc configured");

            Check(attack != null &&
                  Mathf.Approximately(
                      attack.CleanupDistance, 2f),
                "Cleanup distance configured");

            Check(attack != null &&
                  Mathf.Approximately(
                      attack.SchedulingLookAhead, 12f),
                "Scheduling look-ahead configured");
        }

        private static void ValidatePrefab(
            CriminalAttackController attack)
        {
            ThrownObjectQTE prefab =
                attack != null
                    ? attack.ThrownObjectPrefab
                    : null;

            Check(prefab != null &&
                  PrefabUtility.IsPartOfPrefabAsset(
                      prefab.gameObject),
                "Thrown object is a prefab asset");

            Check(prefab != null &&
                  prefab.ObjectVisual != null,
                "Object visual assigned");

            Check(prefab != null &&
                  prefab.ActivationPrompt != null,
                "Activation prompt assigned");

            Check(prefab != null &&
                  prefab.PromptBackground != null,
                "Prompt background assigned");

            Check(prefab != null &&
                  prefab.PromptText != null,
                "Prompt text assigned");

            Check(prefab != null &&
                  prefab.ObjectVisual != null &&
                  prefab.ObjectVisual.IsChildOf(
                      prefab.transform),
                "Object visual belongs to prefab");

            Check(prefab != null &&
                  prefab.ActivationPrompt != null &&
                  prefab.ActivationPrompt.IsChildOf(
                      prefab.transform),
                "Activation prompt belongs to prefab");

            Check(prefab != null &&
                  prefab.PromptBackground != null &&
                  prefab.ActivationPrompt != null &&
                  prefab.PromptBackground.transform
                      .IsChildOf(prefab.ActivationPrompt),
                "Background follows activation prompt");

            Check(prefab != null &&
                  prefab.PromptText != null &&
                  prefab.ActivationPrompt != null &&
                  prefab.PromptText.transform
                      .IsChildOf(prefab.ActivationPrompt),
                "Text follows activation prompt");

            Check(prefab != null &&
                  prefab.GetComponentInChildren
                      <QTEObstacle>(true) == null,
                "No duplicate environmental QTE logic");

            Check(prefab != null &&
                  prefab.GetComponentInChildren
                      <WorldScroller>(true) == null,
                "No duplicate world movement");
        }

        private static void ValidateScheduling(
            CriminalAttackController attack)
        {
            bool valid =
                attack != null &&
                attack.ActivationZone != null;

            float spacing = valid
                ? attack.GetMinimumCentreSpacing()
                : 0f;

            Check(valid &&
                  Mathf.Approximately(
                      spacing, 2.75f),
                "Minimum centre spacing is 2.75");

            Check(valid &&
                  attack.CanFitAttackInGap(9f),
                "Normal nine-unit gap supports attack");

            Check(valid &&
                  attack.CanFitAttackInGap(
                      spacing * 2f),
                "Exact minimum gap supports attack");

            Check(valid &&
                  !attack.CanFitAttackInGap(
                      spacing * 2f - 0.01f),
                "Insufficient gap rejects attack");

            Check(valid &&
                  !attack.CanFitAttackInGap(0f),
                "Zero gap rejects attack");

            Check(valid &&
                  Mathf.Approximately(
                      attack.CalculateGapMidpoint(
                          0f, 9f),
                      4.5f),
                "Gap midpoint calculation correct");

            Check(valid &&
                  Mathf.Approximately(
                      attack.CalculateGapMidpoint(
                          -4f, 4f),
                      0f),
                "Negative position midpoint correct");

            Check(valid &&
                  attack.SchedulingLookAhead >=
                      spacing,
                "Sufficient scheduling look-ahead");
        }

        private static void ValidateIntegration(
            CriminalAttackController attack)
        {
            Check(attack != null &&
                  attack.Criminal != null &&
                  attack.Criminal.Pursuit ==
                      attack.Pursuit,
                "Shared pursuit controller");

            Check(attack != null &&
                  attack.Criminal != null &&
                  attack.Criminal.GameManager ==
                      attack.GameManager,
                "Shared game manager");

            Check(attack != null &&
                  attack.Criminal != null &&
                  attack.Criminal.AttackOrigin != null,
                "Criminal attack origin available");

            Check(attack != null &&
                  attack.Pursuit != null &&
                  Mathf.Approximately(
                      attack.Pursuit.VisibilityThreshold,
                      20f),
                "Visibility threshold remains 20");

            Check(attack != null &&
                  !attack.IsPreparing,
                "No attack preparation in Edit Mode");

            Check(attack != null &&
                  attack.ActiveObjectCount == 0,
                "No active thrown objects initially");

            Check(attack != null &&
                  attack.TotalAttacksThrown == 0,
                "Attack counter initially zero");

            Check(typeof(QTEObstacle).GetProperty(
                      "ActivationPrompt") != null,
                "Environmental prompt position exposed");

            Check(FindComponent<AlleywayGenerator>()
                      != null,
                "Alleyway generator retained");

            Check(FindComponent<RoadChoiceController>()
                      != null,
                "Road choice controller retained");

            Check(FindComponent<RoadCinematicController>()
                      != null,
                "Road cinematic controller retained");

            Check(attack != null &&
                  attack.ThrownObjectParent != null &&
                  attack.ThrownObjectParent
                      .GetComponent<WorldScroller>()
                      == null,
                "Thrown-object parent stationary");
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
