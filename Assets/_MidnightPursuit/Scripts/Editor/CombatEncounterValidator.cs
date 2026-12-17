
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using MidnightPursuit.Core;
using MidnightPursuit.Combat;
using MidnightPursuit.Pursuit;
using MidnightPursuit.QTE;
using MidnightPursuit.Environment;

namespace MidnightPursuit.Editor
{
    public static class CombatEncounterValidator
    {
        private static int passed;
        private static int failed;

        [MenuItem(
            "Midnight Pursuit/Validation/Milestone 5.1")]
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
                "=== MIDNIGHT PURSUIT: MILESTONE 5.1 ==="
            );

            CombatEncounterController combat =
                FindComponent<CombatEncounterController>();

            ValidateReferences(combat);
            ValidateSettings(combat);
            ValidatePositioning(combat);
            ValidateIntegration(combat);
            ValidateFutureCombatAPI(combat);

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} " +
                $"passed. {failed} failed. ==="
            );

            if (failed == 0)
            {
                Debug.Log(
                    "Milestone 5.1 validation PASSED."
                );
            }
            else
            {
                Debug.LogError(
                    "Milestone 5.1 validation FAILED."
                );
            }
        }

        private static void ValidateReferences(
            CombatEncounterController combat)
        {
            Check(combat != null,
                "Combat controller exists");

            Check(combat != null &&
                  combat.isActiveAndEnabled,
                "Combat controller enabled");

            Check(combat != null &&
                  combat.GameManager != null,
                "Game manager assigned");

            Check(combat != null &&
                  combat.Pursuit != null,
                "Pursuit assigned");

            Check(combat != null &&
                  combat.Criminal != null,
                "Criminal assigned");

            Check(combat != null &&
                  combat.CriminalAttacks != null,
                "Criminal attacks assigned");

            Check(combat != null &&
                  combat.QTEManager != null,
                "QTE manager assigned");

            Check(combat != null &&
                  combat.ActivationZone != null,
                "Activation zone assigned");

            Check(combat != null &&
                  combat.PlayerActions != null,
                "Player actions assigned");

            Check(combat != null &&
                  combat.Player != null,
                "Player assigned");

            Check(combat != null &&
                  combat.PlayerVisual != null,
                "Player visual assigned");

            Check(combat != null &&
                  combat.CriminalVisual != null,
                "Criminal visual assigned");

            Check(combat != null &&
                  combat.GameplayCamera != null,
                "Gameplay camera assigned");
        }

        private static void ValidateSettings(
            CombatEncounterController combat)
        {
            //Check(combat != null &&
            //      combat.Pursuit != null &&
            //      Mathf.Approximately(
            //          combat.Pursuit.EncounterThreshold,
            //          10f),
            //    "Encounter threshold is 10");

            //Check(combat != null &&
            //      combat.Pursuit != null &&
            //      Mathf.Approximately(
            //          combat.Pursuit.VisibilityThreshold,
            //          20f),
            //    "Visibility threshold remains 20");

            //Check(combat != null &&
            //      Mathf.Approximately(
            //          combat.PositioningDuration,
            //          1f),
            //    "Positioning duration configured");

            //Check(combat != null &&
            //      Mathf.Approximately(
            //          combat.CombatSeparation,
            //          2.5f),
            //    "Combat separation configured");

            //Check(combat != null &&
            //      Mathf.Approximately(
            //          combat.CombatCentreOffset,
            //          0f),
            //    "Combat centre configured");

            //Check(combat != null &&
            //      Mathf.Approximately(
            //          combat.DebugReturnDistance,
            //          25f),
            //    "Debug return distance configured");

            //Check(combat != null &&
            //      combat.Pursuit != null &&
            //      combat.DebugReturnDistance >
            //          combat.Pursuit.EncounterThreshold &&
            //      combat.DebugReturnDistance <
            //          combat.Pursuit.MaximumDistance,
            //    "Debug return avoids immediate combat or defeat");
        }

        private static void ValidatePositioning(
            CombatEncounterController combat)
        {
            bool valid =
                combat != null &&
                combat.Player != null &&
                combat.Criminal != null &&
                combat.GameplayCamera != null;

            Vector3 playerTarget = Vector3.zero;
            Vector3 criminalTarget = Vector3.zero;

            if (valid)
            {
                combat.CalculateCombatTargets(
                    out playerTarget,
                    out criminalTarget
                );
            }

            Check(valid &&
                  playerTarget.x < criminalTarget.x,
                "Player positioned left of criminal");

            Check(valid &&
                  Mathf.Approximately(
                      criminalTarget.x - playerTarget.x,
                      combat.CombatSeparation),
                "Correct combat separation");

            Check(valid &&
                  Mathf.Approximately(
                      (playerTarget.x +
                       criminalTarget.x) * 0.5f,
                      combat.GameplayCamera.transform
                          .position.x +
                      combat.CombatCentreOffset),
                "Combat centred correctly");

            Check(valid &&
                  Mathf.Approximately(
                      playerTarget.y,
                      combat.Player.position.y),
                "Player ground height preserved");

            Check(valid &&
                  Mathf.Approximately(
                      criminalTarget.y,
                      combat.Criminal.transform.position.y),
                "Criminal ground height preserved");

            Check(valid &&
                  Mathf.Approximately(
                      playerTarget.z,
                      combat.Player.position.z),
                "Player depth preserved");

            Check(valid &&
                  Mathf.Approximately(
                      criminalTarget.z,
                      combat.Criminal.transform.position.z),
                "Criminal depth preserved");

            Check(valid &&
                  combat.GameplayCamera.orthographic,
                "Orthographic camera retained");

            Check(valid &&
                  IsWithinCamera(
                      combat.GameplayCamera,
                      playerTarget),
                "Player target inside camera");

            Check(valid &&
                  IsWithinCamera(
                      combat.GameplayCamera,
                      criminalTarget),
                "Criminal target inside camera");
        }

        private static bool IsWithinCamera(
            Camera camera,
            Vector3 position)
        {
            Vector3 viewport =
                camera.WorldToViewportPoint(
                    position
                );

            return viewport.x >= 0f &&
                   viewport.x <= 1f &&
                   viewport.y >= 0f &&
                   viewport.y <= 1f &&
                   viewport.z > 0f;
        }

        private static void ValidateIntegration(
            CombatEncounterController combat)
        {
            Check(combat != null &&
                  combat.Criminal != null &&
                  combat.Player ==
                      combat.Criminal.Player,
                "Shared player reference");

            Check(combat != null &&
                  combat.Criminal != null &&
                  combat.CriminalVisual ==
                      combat.Criminal.CriminalVisual,
                "Shared criminal visual");

            Check(combat != null &&
                  combat.Criminal != null &&
                  combat.Pursuit ==
                      combat.Criminal.Pursuit,
                "Shared pursuit controller");

            Check(combat != null &&
                  combat.CriminalAttacks != null &&
                  combat.Criminal ==
                      combat.CriminalAttacks.Criminal,
                "Shared criminal attack reference");

            Check(combat != null &&
                  combat.CriminalAttacks != null &&
                  combat.QTEManager ==
                      combat.CriminalAttacks.QTEManager,
                "Shared QTE manager");

            Check(combat != null &&
                  combat.CriminalAttacks != null &&
                  combat.GameManager ==
                      combat.CriminalAttacks.GameManager,
                "Shared game manager");

            Check(combat != null &&
                  combat.CriminalAttacks != null &&
                  combat.ActivationZone ==
                      combat.CriminalAttacks.ActivationZone,
                "Shared activation zone");

            Check(combat != null &&
                  combat.ActivationZone != null &&
                  combat.ActivationZone.ActivationLine
                      != null,
                "Activation line available");

            Check(combat != null &&
                  combat.ActivationZone != null &&
                  combat.ActivationZone.WindowVisual
                      != null,
                "Activation window available");

            Check(GameManager.CanTransition(
                      GameState.Running,
                      GameState.Combat),
                "Running to Combat supported");

            Check(GameManager.CanTransition(
                      GameState.Combat,
                      GameState.Running),
                "Combat to Running supported");

            Check(GameManager.CanTransition(
                      GameState.Combat,
                      GameState.Apprehension),
                "Combat to Apprehension supported");

            Check(!GameManager.CanTransition(
                      GameState.RoadCrossing,
                      GameState.Combat),
                "Direct road-to-combat transition blocked");

            Check(FindComponent<AlleywayGenerator>()
                      != null,
                "Alleyway generation retained");

            Check(FindComponent<RoadChoiceController>()
                      != null,
                "Road choices retained");

            Check(FindComponent<RoadCinematicController>()
                      != null,
                "Road cinematics retained");
        }

        private static void ValidateFutureCombatAPI(
            CombatEncounterController combat)
        {
            Check(combat != null &&
                  combat.CurrentPhase ==
                      CombatEncounterPhase.Inactive,
                "Encounter initially inactive");

            Check(combat != null &&
                  !combat.IsCombatReady,
                "Combat not ready in Edit Mode");

            Check(combat != null &&
                  !combat.IsEncounterActive,
                "No initial active encounter");

            Check(combat != null &&
                  combat.TotalEncounters == 0,
                "Encounter counter initially zero");

            Check(typeof(CombatEncounterController)
                      .GetEvent("OnCombatReady") != null,
                "Combat ready event available");

            Check(typeof(CombatEncounterController)
                      .GetEvent("OnEncounterStarted") != null,
                "Encounter started event available");

            Check(typeof(CombatEncounterController)
                      .GetEvent("OnEncounterEnded") != null,
                "Encounter ended event available");

            Check(typeof(CombatEncounterController)
                      .GetEvent("OnPhaseChanged") != null,
                "Phase change event available");

            Check(typeof(CriminalController)
                      .GetMethod("SnapToPursuitPosition")
                      != null,
                "Criminal positioning reset available");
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
