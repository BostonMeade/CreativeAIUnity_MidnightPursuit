
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using MidnightPursuit.Core;
using MidnightPursuit.Pursuit;
using MidnightPursuit.Environment;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Editor
{
    public static class CriminalVisibilityValidator
    {
        private static int passed;
        private static int failed;

        [MenuItem(
            "Midnight Pursuit/Validation/Milestone 4.2")]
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
                "=== MIDNIGHT PURSUIT: MILESTONE 4.2 ==="
            );

            CriminalController criminal =
                FindComponent<CriminalController>();

            PursuitDistanceController pursuit =
                FindComponent<PursuitDistanceController>();

            GameManager game =
                FindComponent<GameManager>();

            ValidateReferences(criminal, pursuit, game);
            ValidateHierarchy(criminal);
            ValidateSettings(criminal, pursuit);
            ValidatePositioning(criminal);
            ValidateAttackPreparation(criminal);
            ValidateRegression();

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} " +
                $"passed. {failed} failed. ==="
            );

            if (failed == 0)
            {
                Debug.Log(
                    "Milestone 4.2 validation PASSED."
                );
            }
            else
            {
                Debug.LogError(
                    "Milestone 4.2 validation FAILED."
                );
            }
        }

        private static void ValidateReferences(
            CriminalController criminal,
            PursuitDistanceController pursuit,
            GameManager game)
        {
            Check(criminal != null,
                "Criminal controller exists");

            Check(criminal != null &&
                  criminal.isActiveAndEnabled,
                "Criminal controller enabled");

            Check(pursuit != null,
                "Pursuit controller retained");

            Check(criminal != null &&
                  pursuit != null &&
                  criminal.Pursuit == pursuit,
                "Correct pursuit reference");

            Check(game != null,
                "Game manager retained");

            Check(criminal != null &&
                  game != null &&
                  criminal.GameManager == game,
                "Correct game manager reference");

            Check(criminal != null &&
                  criminal.Player != null,
                "Player assigned");

            Check(criminal != null &&
                  criminal.CriminalVisual != null,
                "Criminal visual assigned");

            Check(criminal != null &&
                  criminal.AttackOrigin != null,
                "Attack origin assigned");

            Check(criminal != null &&
                  criminal.GameplayCamera != null,
                "Gameplay camera assigned");
        }

        private static void ValidateHierarchy(
            CriminalController criminal)
        {
            Check(criminal != null &&
                  criminal.gameObject.activeInHierarchy,
                "Criminal root active");

            Check(criminal != null &&
                  criminal.CriminalVisual != null &&
                  criminal.CriminalVisual !=
                      criminal.transform &&
                  criminal.CriminalVisual.IsChildOf(
                      criminal.transform),
                "Visual is a child of criminal root");

            Check(criminal != null &&
                  criminal.CriminalVisual != null &&
                  !criminal.CriminalVisual.gameObject
                      .activeSelf,
                "Criminal visual initially disabled");

            Check(criminal != null &&
                  criminal.AttackOrigin != null &&
                  criminal.AttackOrigin.IsChildOf(
                      criminal.transform),
                "Attack origin belongs to criminal");

            Check(criminal != null &&
                  criminal.AttackOrigin != null &&
                  criminal.AttackOrigin.gameObject
                      .activeInHierarchy,
                "Attack origin remains active");

            Check(criminal != null &&
                  criminal.CriminalVisual != null &&
                  criminal.CriminalVisual
                      .GetComponentInChildren
                          <SpriteRenderer>(true) != null,
                "Criminal visual has sprite renderer");
        }

        private static void ValidateSettings(
            CriminalController criminal,
            PursuitDistanceController pursuit)
        {
            Check(pursuit != null &&
                  Mathf.Approximately(
                      pursuit.VisibilityThreshold, 20f),
                "Visibility threshold is 20");

            Check(pursuit != null &&
                  pursuit.StartingDistance >
                      pursuit.VisibilityThreshold,
                "Criminal starts outside visibility range");

            Check(criminal != null &&
                  Mathf.Approximately(
                      criminal.MinimumSeparation, 1.75f),
                "Minimum separation configured");

            Check(criminal != null &&
                  Mathf.Approximately(
                      criminal.RightEdgePadding, 1f),
                "Camera edge padding configured");

            Check(criminal != null &&
                  Mathf.Approximately(
                      criminal.PositionSmoothTime, 0.25f),
                "Position smoothing configured");

            Check(criminal != null &&
                  criminal.GameplayCamera != null &&
                  criminal.GameplayCamera.orthographic,
                "Camera is orthographic");
        }

        private static void ValidatePositioning(
            CriminalController criminal)
        {
            bool valid =
                criminal != null &&
                criminal.Pursuit != null &&
                criminal.Player != null &&
                criminal.GameplayCamera != null;

            float minimum = valid
                ? criminal.GetMinimumPositionX()
                : 0f;

            float maximum = valid
                ? criminal.GetMaximumPositionX()
                : 0f;

            float lowDistance = valid
                ? criminal.Pursuit.MinimumDistance
                : 0f;

            float highDistance = valid
                ? criminal.Pursuit.VisibilityThreshold
                : 20f;

            float midpoint =
                (lowDistance + highDistance) * 0.5f;

            Check(valid &&
                  maximum > minimum,
                "Valid horizontal movement range");

            Check(valid &&
                  Mathf.Approximately(
                      minimum,
                      criminal.Player.position.x +
                      criminal.MinimumSeparation),
                "Minimum position preserves separation");

            Check(valid &&
                  Mathf.Approximately(
                      criminal.CalculateTargetPositionX(
                          lowDistance),
                      minimum),
                "Minimum distance maps to near position");

            Check(valid &&
                  Mathf.Approximately(
                      criminal.CalculateTargetPositionX(
                          highDistance),
                      maximum),
                "Visibility threshold maps to far position");

            Check(valid &&
                  Mathf.Approximately(
                      criminal.CalculateTargetPositionX(
                          midpoint),
                      (minimum + maximum) * 0.5f),
                "Midpoint maps correctly");

            Check(valid &&
                  Mathf.Approximately(
                      criminal.CalculateTargetPositionX(
                          lowDistance - 10f),
                      minimum),
                "Below-minimum distance is clamped");

            Check(valid &&
                  Mathf.Approximately(
                      criminal.CalculateTargetPositionX(
                          highDistance + 10f),
                      maximum),
                "Above-threshold position is clamped");

            Check(valid &&
                  maximum <=
                      criminal.GameplayCamera.transform
                          .position.x +
                      criminal.GameplayCamera
                          .orthographicSize *
                      criminal.GameplayCamera.aspect -
                      criminal.RightEdgePadding + 0.001f,
                "Maximum position respects camera boundary");
        }

        private static void ValidateAttackPreparation(
            CriminalController criminal)
        {
            Check(criminal != null &&
                  !criminal.IsVisible,
                "Criminal initially reports hidden");

            Check(criminal != null &&
                  !criminal.CanThrowObjects,
                "Attacks initially unavailable");

            Check(criminal != null &&
                  criminal.AttackOrigin != null &&
                  Vector3.Distance(
                      criminal.AttackWorldPosition,
                      criminal.AttackOrigin.position)
                      < 0.001f,
                "Attack world position available");

            Check(criminal != null &&
                  criminal.AttackOrigin != null &&
                  criminal.AttackOrigin.localPosition.x
                      < 0f,
                "Attack origin behind criminal");

            Check(criminal != null &&
                  criminal.AttackOrigin != null &&
                  criminal.AttackOrigin.localPosition.y
                      > 0f,
                "Attack origin above ground");

            Check(typeof(CriminalController)
                      .GetEvent("OnVisibilityChanged")
                      != null,
                "Visibility event available");
        }

        private static void ValidateRegression()
        {
            Check(FindComponent<AlleywayGenerator>()
                      != null,
                "Normal obstacle generation retained");

            Check(FindComponent<QTEManager>() != null,
                "QTE manager retained");

            Check(FindComponent<RoadChoiceController>()
                      != null,
                "Road choice controller retained");

            Check(FindComponent<RoadCinematicController>()
                      != null,
                "Cinematic controller retained");

            Check(GameManager.CanTransition(
                      GameState.Running,
                      GameState.RoadCrossing),
                "Road entry transition retained");

            Check(GameManager.CanTransition(
                      GameState.RoadCrossing,
                      GameState.Running),
                "Road exit transition retained");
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
