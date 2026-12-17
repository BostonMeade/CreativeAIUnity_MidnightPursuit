
using System;
using UnityEngine;
using MidnightPursuit.Core;

namespace MidnightPursuit.QTE
{
    public class QTEManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private InputManager inputManager;

        [SerializeField]
        private GameManager gameManager;

        [Header("Default Timing Settings")]
        [SerializeField, Min(0f)]
        private float earlyTolerance = 0.2f;

        [SerializeField, Min(0f)]
        private float lateTolerance = 0.2f;

        [Header("Development Testing")]
        [SerializeField, Min(0f)]
        private float testLeadTime = 2f;

        [SerializeField]
        private bool showDebugOverlay = true;

        public InputManager InputManager => inputManager;
        public GameManager GameManager => gameManager;

        public float EarlyTolerance => earlyTolerance;
        public float LateTolerance => lateTolerance;

        public QTEChallenge ActiveChallenge
        {
            get;
            private set;
        }

        public bool HasActiveChallenge =>
            ActiveChallenge != null &&
            !ActiveChallenge.IsResolved;

        public event Action<QTEChallenge>
            OnQTEStarted;

        public event Action<QTEChallenge, QTEResult>
            OnQTEResolved;

        private QTEResult lastResult = QTEResult.Pending;

        private Func<float> challengeProgress;

        public bool IsWithinActiveWindow =>
            HasActiveChallenge &&
            ActiveChallenge.IsWithinWindow(
                GetChallengeProgress()
            );

        private float GetChallengeProgress()
        {
            return challengeProgress != null
                ? challengeProgress.Invoke()
                : Time.time;
        }

        private bool CanProcessQTE()
        {
            if (gameManager == null ||
                gameManager.IsPaused ||
                gameManager.IsGameOver)
            {
                return false;
            }

            GameState state = gameManager.CurrentState;

            return state == GameState.Running ||
                   state == GameState.RoadCrossing ||
                   state == GameState.Combat;
        }

        private void OnEnable()
        {
            if (inputManager != null)
            {
                inputManager.OnDirectionPressed +=
                    HandleDirection;
            }

            if (gameManager != null)
            {
                gameManager.OnStateChanged +=
                    HandleStateChanged;
            }
        }

        private void OnDisable()
        {
            if (inputManager != null)
            {
                inputManager.OnDirectionPressed -=
                    HandleDirection;
            }

            if (gameManager != null)
            {
                gameManager.OnStateChanged -=
                    HandleStateChanged;
            }

            CancelActiveQTE();
        }

        private void Update()
        {
            if (!CanProcessQTE())
                return;

            if (HasActiveChallenge)
            {
                ActiveChallenge.Tick(GetChallengeProgress());
            }
        }

        public bool StartQTE(
            QTEDirection direction,
            float leadTime)
        {
            return StartQTE(
                direction,
                leadTime,
                earlyTolerance,
                lateTolerance
            );
        }


        public bool StartPositionQTE(
            QTEDirection direction,
            Transform prompt,
            Transform activationPoint,
            float earlyDistance,
            float lateDistance)
        {
            if (!isActiveAndEnabled ||
                !CanProcessQTE() ||
                HasActiveChallenge ||
                prompt == null ||
                activationPoint == null)
            {
                return false;
            }

            challengeProgress = () =>
                activationPoint.position.x -
                prompt.position.x;

            ActiveChallenge = new QTEChallenge(
                direction,
                0f,
                earlyDistance,
                lateDistance
            );

            ActiveChallenge.OnResolved +=
                HandleResolution;

            lastResult = QTEResult.Pending;

            Debug.Log(
                $"[QTE] Position challenge started: {direction}"
            );

            OnQTEStarted?.Invoke(ActiveChallenge);

            return true;
        }


        public bool StartQTE(
            QTEDirection direction,
            float leadTime,
            float earlyWindow,
            float lateWindow)
        {
            if (!CanProcessQTE() ||
                HasActiveChallenge)
            {
                return false;
            }
            challengeProgress = null;
            ActiveChallenge = new QTEChallenge(
                direction,
                Time.time + Mathf.Max(0f, leadTime),
                earlyWindow,
                lateWindow
            );

            ActiveChallenge.OnResolved +=
                HandleResolution;

            lastResult = QTEResult.Pending;

            Debug.Log(
                $"[QTE] Started: {direction}"
            );

            OnQTEStarted?.Invoke(ActiveChallenge);

            return true;
        }

        private void HandleDirection(
            QTEDirection direction)
        {
            if (!CanProcessQTE() ||
                !HasActiveChallenge)
            {
                return;
            }

            ActiveChallenge.SubmitInput(
    direction,
    GetChallengeProgress()
);
        }

        private void HandleResolution(
            QTEChallenge challenge,
            QTEResult result)
        {
            challenge.OnResolved -= HandleResolution;

            if (ActiveChallenge == challenge)
            {
                ActiveChallenge = null;
                challengeProgress = null;
            }

            lastResult = result;

            Debug.Log(
                $"[QTE] {challenge.RequiredDirection}: " +
                $"{result}"
            );

            OnQTEResolved?.Invoke(
                challenge,
                result
            );
        }

        private void HandleStateChanged(
            GameState previous,
            GameState current)
        {
            CancelActiveQTE();
        }

        public void CancelActiveQTE()
        {
            if (HasActiveChallenge)
                ActiveChallenge.Cancel();
        }

        // Temporary development controls.

        [ContextMenu("Testing/Start Up QTE")]
        private void TestUp()
        {
            StartTest(QTEDirection.Up);
        }

        [ContextMenu("Testing/Start Down QTE")]
        private void TestDown()
        {
            StartTest(QTEDirection.Down);
        }

        [ContextMenu("Testing/Start Left QTE")]
        private void TestLeft()
        {
            StartTest(QTEDirection.Left);
        }

        [ContextMenu("Testing/Start Right QTE")]
        private void TestRight()
        {
            StartTest(QTEDirection.Right);
        }

        [ContextMenu("Testing/Cancel QTE")]
        private void TestCancel()
        {
            if (Application.isPlaying)
                CancelActiveQTE();
        }

        private void StartTest(QTEDirection direction)
        {
            if (!Application.isPlaying)
                return;

            if (!StartQTE(direction, testLeadTime))
            {
                Debug.LogWarning(
                    "[QTE] Test challenge rejected."
                );
            }
        }

        private void OnGUI()
        {
            if (!Application.isPlaying ||
                !showDebugOverlay)
            {
                return;
            }

            GUILayout.BeginArea(
                new Rect(15, 15, 320, 270),
                GUI.skin.box
            );

            GUILayout.Label("QTE DEVELOPMENT TEST");

            GUILayout.Label(
                $"Last result: {lastResult}"
            );

            if (HasActiveChallenge)
            {
                float remaining =
    ActiveChallenge.TargetTime -
    GetChallengeProgress();

                GUILayout.Label(
                    $"Direction: " +
                    $"{ActiveChallenge.RequiredDirection}"
                );

                string unit = challengeProgress == null
    ? "s"
    : " units";

                GUILayout.Label(
                    $"Distance/time to target: {remaining:F2}{unit}"
                );

                bool valid = IsWithinActiveWindow;

                Color previousColor = GUI.color;

                GUI.color = valid
                    ? Color.green
                    : Color.white;

                GUILayout.Label(
                    valid ? "PRESS NOW!" : "WAIT..."
                );

                GUI.color = previousColor;
            }
            else
            {
                GUILayout.Label("No active QTE");

                GUILayout.BeginHorizontal();

                if (GUILayout.Button("Up"))
                    StartTest(QTEDirection.Up);

                if (GUILayout.Button("Down"))
                    StartTest(QTEDirection.Down);

                if (GUILayout.Button("Left"))
                    StartTest(QTEDirection.Left);

                if (GUILayout.Button("Right"))
                    StartTest(QTEDirection.Right);

                GUILayout.EndHorizontal();
            }

            if (GUILayout.Button("Cancel QTE"))
                CancelActiveQTE();

            GUILayout.EndArea();
        }
    }
}
