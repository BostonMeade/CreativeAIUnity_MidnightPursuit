
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using MidnightPursuit.Core;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Editor
{
    public static class QTEArchitectureValidator
    {
        private static int passed;
        private static int failed;

        [MenuItem("Midnight Pursuit/Validation/Milestone 2.1")]
        public static void Validate()
        {
            passed = 0;
            failed = 0;

            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Exit Play Mode first.");
                return;
            }

            if (SceneManager.GetActiveScene().name != "Gameplay")
            {
                Debug.LogError("Open the Gameplay scene.");
                return;
            }

            Debug.Log(
                "=== MIDNIGHT PURSUIT: MILESTONE 2.1 ==="
            );

            ValidateConfiguration();
            ValidateDefinitions();
            ValidateTiming();
            ValidateDirectionalInputs();
            ValidateFailureConditions();
            ValidateResolutionProtection();

            Debug.Log(
                $"=== RESULTS: {passed}/{passed + failed} passed. " +
                $"{failed} failed. ==="
            );

            if (failed == 0)
                Debug.Log("Milestone 2.1 automated validation PASSED.");
            else
                Debug.LogError("Milestone 2.1 automated validation FAILED.");
        }

        private static void ValidateConfiguration()
        {
            InputManager input =
                FindComponent<InputManager>();

            QTEManager qte =
                FindComponent<QTEManager>();

            GameManager game =
                FindComponent<GameManager>();

            Check(input != null,
                "InputManager exists");

            Check(input != null &&
                  input.isActiveAndEnabled,
                "InputManager is active");

            Check(qte != null,
                "QTEManager exists");

            Check(qte != null &&
                  qte.isActiveAndEnabled,
                "QTEManager is active");

            Check(game != null,
                "GameManager exists");

            Check(input != null &&
                  game != null &&
                  input.GameManager == game,
                "InputManager references GameManager");

            Check(qte != null &&
                  game != null &&
                  qte.GameManager == game,
                "QTEManager references GameManager");

            Check(qte != null &&
                  input != null &&
                  qte.InputManager == input,
                "QTEManager references InputManager");

            Check(qte != null &&
                  Mathf.Approximately(
                      qte.EarlyTolerance, 0.2f),
                "Early tolerance is 0.2 seconds");

            Check(qte != null &&
                  Mathf.Approximately(
                      qte.LateTolerance, 0.2f),
                "Late tolerance is 0.2 seconds");

            InputActionAsset asset =
                input != null ? input.InputActions : null;

            Check(asset != null,
                "Input Actions asset is assigned");

            InputActionMap map =
                asset?.FindActionMap("Gameplay");

            Check(map != null,
                "Gameplay action map exists");

            string[] actions =
            {
                "QTEUp",
                "QTEDown",
                "QTELeft",
                "QTERight",
                "Apprehend",
                "Pause"
            };

            string[] bindings =
            {
                "<Keyboard>/upArrow",
                "<Keyboard>/downArrow",
                "<Keyboard>/leftArrow",
                "<Keyboard>/rightArrow",
                "<Keyboard>/space",
                "<Keyboard>/escape"
            };

            for (int i = 0; i < actions.Length; i++)
            {
                InputAction action =
                    map?.FindAction(actions[i]);

                bool valid = false;

                if (action != null &&
                    action.type == InputActionType.Button)
                {
                    foreach (InputBinding binding in action.bindings)
                    {
                        if (string.Equals(
                            binding.effectivePath,
                            bindings[i],
                            StringComparison.OrdinalIgnoreCase))
                        {
                            valid = true;
                            break;
                        }
                    }
                }

                Check(valid,
                    $"{actions[i]} has correct button binding");
            }
        }

        private static void ValidateDefinitions()
        {
            Check(
                Enum.GetValues(
                    typeof(QTEDirection)).Length == 4,
                "Four directional inputs defined"
            );

            Check(
                Enum.GetValues(
                    typeof(QTEResult)).Length == 5,
                "Five QTE results defined"
            );
        }

        private static QTEChallenge CreateChallenge(
            QTEDirection direction = QTEDirection.Up)
        {
            return new QTEChallenge(
                direction,
                10f,
                0.2f,
                0.2f
            );
        }

        private static void ValidateTiming()
        {
            QTEChallenge qte = CreateChallenge();

            Check(qte.Result == QTEResult.Pending,
                "New challenge is Pending");

            Check(!qte.IsResolved,
                "New challenge is unresolved");

            Check(
                Mathf.Approximately(qte.WindowStart, 9.8f),
                "Window start is correct"
            );

            Check(
                Mathf.Approximately(qte.WindowEnd, 10.2f),
                "Window end is correct"
            );

            Check(!qte.IsWithinWindow(9.7f),
                "Input before window is outside");

            Check(qte.IsWithinWindow(qte.WindowStart),
                "Early boundary is inclusive");

            Check(qte.IsWithinWindow(10f),
                "Target time is valid");

            Check(qte.IsWithinWindow(qte.WindowEnd),
                "Late boundary is inclusive");

            Check(!qte.IsWithinWindow(10.3f),
                "Input after window is outside");

            qte.Tick(9f);

            Check(!qte.IsResolved,
                "Challenge does not expire early");

            QTEChallenge custom = new QTEChallenge(
                QTEDirection.Left, 5f, 0.1f, 0.4f
            );

            Check(
                Mathf.Approximately(custom.WindowStart, 4.9f) &&
                Mathf.Approximately(custom.WindowEnd, 5.4f),
                "Custom asymmetric timing works"
            );

            QTEChallenge clamped = new QTEChallenge(
                QTEDirection.Up, 5f, -1f, -1f
            );

            Check(
                clamped.EarlyTolerance == 0f &&
                clamped.LateTolerance == 0f,
                "Negative tolerances are clamped"
            );
        }

        private static void ValidateDirectionalInputs()
        {
            foreach (QTEDirection direction in
                     Enum.GetValues(typeof(QTEDirection)))
            {
                QTEChallenge qte =
                    CreateChallenge(direction);

                bool accepted =
                    qte.SubmitInput(direction, 10f);

                Check(
                    accepted &&
                    qte.Result == QTEResult.Success,
                    $"Correct {direction} input succeeds"
                );
            }
        }

        private static void ValidateFailureConditions()
        {
            QTEChallenge early = CreateChallenge();

            bool accepted =
                early.SubmitInput(QTEDirection.Up, 9f);

            Check(!accepted,
                "Early input is rejected");

            Check(early.Result == QTEResult.Pending,
                "Early input leaves challenge pending");

            early.SubmitInput(QTEDirection.Up, 10f);

            Check(early.Result == QTEResult.Success,
                "Correct input succeeds after early attempt");

            QTEChallenge wrong = CreateChallenge();

            wrong.SubmitInput(QTEDirection.Down, 10f);

            Check(wrong.Result == QTEResult.WrongInput,
                "Incorrect direction fails");

            QTEChallenge missed = CreateChallenge();

            missed.Tick(10.3f);

            Check(missed.Result == QTEResult.Missed,
                "Expired challenge becomes Missed");

            QTEChallenge late = CreateChallenge();

            late.SubmitInput(QTEDirection.Up, 10.3f);

            Check(late.Result == QTEResult.Missed,
                "Late correct input becomes Missed");

            QTEChallenge cancelled = CreateChallenge();

            cancelled.Cancel();

            Check(cancelled.Result == QTEResult.Cancelled,
                "Cancellation produces Cancelled result");

            QTEChallenge firstBoundary = CreateChallenge();

            firstBoundary.SubmitInput(
                QTEDirection.Up,
                firstBoundary.WindowStart
            );

            Check(firstBoundary.Result == QTEResult.Success,
                "Input at early boundary succeeds");

            QTEChallenge lastBoundary = CreateChallenge();

            lastBoundary.SubmitInput(
                QTEDirection.Up,
                lastBoundary.WindowEnd
            );

            Check(lastBoundary.Result == QTEResult.Success,
                "Input at late boundary succeeds");
        }

        private static void ValidateResolutionProtection()
        {
            QTEChallenge qte = CreateChallenge();

            int resolutionCount = 0;

            qte.OnResolved +=
                (challenge, result) => resolutionCount++;

            qte.SubmitInput(QTEDirection.Up, 10f);

            Check(qte.IsResolved,
                "Successful challenge is resolved");

            Check(resolutionCount == 1,
                "Resolution event fires once");

            bool duplicate =
                qte.SubmitInput(QTEDirection.Down, 10f);

            Check(!duplicate,
                "Duplicate input is rejected");

            qte.Tick(20f);
            qte.Cancel();

            Check(qte.Result == QTEResult.Success,
                "Resolved result cannot be overwritten");

            Check(resolutionCount == 1,
                "Duplicate resolution event prevented");

            QTEChallenge cancelled = CreateChallenge();

            cancelled.Cancel();
            cancelled.SubmitInput(QTEDirection.Up, 10f);

            Check(cancelled.Result == QTEResult.Cancelled,
                "Cancelled challenge cannot succeed");

            QTEChallenge missed = CreateChallenge();

            missed.Tick(20f);
            missed.SubmitInput(QTEDirection.Up, 10f);

            Check(missed.Result == QTEResult.Missed,
                "Missed challenge cannot succeed");
        }

        private static T FindComponent<T>()
            where T : Component
        {
            foreach (GameObject root in
                     SceneManager.GetActiveScene().GetRootGameObjects())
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
