
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using MidnightPursuit.Environment;

namespace MidnightPursuit.Core
{
    public class GameManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private WorldMovementController worldMovement;

        [Header("Runtime Status")]
        [SerializeField]
        private GameState currentState = GameState.Running;

        [SerializeField]
        private bool isPaused;

        [SerializeField]
        private float elapsedPursuitTime;

        public GameState CurrentState => currentState;
        public bool IsPaused => isPaused;

        public float ElapsedPursuitTime =>
            elapsedPursuitTime;

        public WorldMovementController WorldMovement =>
            worldMovement;

        public bool IsGameOver =>
            currentState == GameState.Victory ||
            currentState == GameState.Defeat;

        public event Action<GameState, GameState>
            OnStateChanged;

        public event Action<bool> OnPauseChanged;

        private float timeScaleBeforePause = 1f;

        private void Awake()
        {
            currentState = GameState.Running;
            isPaused = false;
            elapsedPursuitTime = 0f;
        }

        private void Start()
        {
            ApplyMovementState();
        }

        private void Update()
        {
            if (!isPaused && !IsGameOver)
            {
                elapsedPursuitTime += Time.deltaTime;
            }
        }

        public static bool CanTransition(
            GameState from,
            GameState to)
        {
            if (from == to)
                return false;

            switch (from)
            {
                case GameState.Running:
                    return to == GameState.RoadCrossing ||
                           to == GameState.Combat ||
                           to == GameState.Defeat;

                case GameState.RoadCrossing:
                    return to == GameState.Running ||
                           to == GameState.Defeat;

                case GameState.Combat:
                    return to == GameState.Running ||
                           to == GameState.Apprehension;

                case GameState.Apprehension:
                    return to == GameState.Running ||
                           to == GameState.Victory;

                case GameState.Victory:
                case GameState.Defeat:
                    return false;

                default:
                    return false;
            }
        }

        public bool TryChangeState(GameState nextState)
        {
            if (isPaused ||
                !CanTransition(currentState, nextState))
            {
                return false;
            }

            GameState previousState = currentState;

            currentState = nextState;

            ApplyMovementState();

            Debug.Log(
                $"[GameManager] {previousState} -> {currentState}"
            );

            OnStateChanged?.Invoke(
                previousState,
                currentState
            );

            return true;
        }

        private void ApplyMovementState()
        {
            if (worldMovement == null)
                return;

            bool shouldMove =
                !isPaused &&
                (currentState == GameState.Running ||
                 currentState == GameState.RoadCrossing);

            if (shouldMove)
                worldMovement.ResumeMovement();
            else
                worldMovement.PauseMovement();
        }

        public void SetPaused(bool paused)
        {
            if (IsGameOver || isPaused == paused)
                return;

            isPaused = paused;

            if (isPaused)
            {
                timeScaleBeforePause = Time.timeScale;
                Time.timeScale = 0f;
            }
            else
            {
                Time.timeScale = timeScaleBeforePause;
            }

            ApplyMovementState();

            Debug.Log(
                $"[GameManager] Paused: {isPaused}"
            );

            OnPauseChanged?.Invoke(isPaused);
        }

        public void TogglePause()
        {
            SetPaused(!isPaused);
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            isPaused = false;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().name
            );
        }

        private void OnDestroy()
        {
            if (isPaused)
            {
                Time.timeScale = timeScaleBeforePause;
            }
        }

        // Temporary development controls.

        [ContextMenu("Testing/Enter Running")]
        private void DebugRunning()
        {
            DebugTransition(GameState.Running);
        }

        [ContextMenu("Testing/Enter Road Crossing")]
        private void DebugRoadCrossing()
        {
            DebugTransition(GameState.RoadCrossing);
        }

        [ContextMenu("Testing/Enter Combat")]
        private void DebugCombat()
        {
            DebugTransition(GameState.Combat);
        }

        [ContextMenu("Testing/Enter Apprehension")]
        private void DebugApprehension()
        {
            DebugTransition(GameState.Apprehension);
        }

        [ContextMenu("Testing/Enter Victory")]
        private void DebugVictory()
        {
            DebugTransition(GameState.Victory);
        }

        [ContextMenu("Testing/Enter Defeat")]
        private void DebugDefeat()
        {
            DebugTransition(GameState.Defeat);
        }

        [ContextMenu("Testing/Toggle Pause")]
        private void DebugPause()
        {
            if (Application.isPlaying)
                TogglePause();
        }

        [ContextMenu("Testing/Restart Game")]
        private void DebugRestart()
        {
            if (Application.isPlaying)
                RestartGame();
        }

        private void DebugTransition(GameState state)
        {
            if (!Application.isPlaying)
                return;

            if (!TryChangeState(state))
            {
                Debug.LogWarning(
                    $"[GameManager] Transition rejected: " +
                    $"{currentState} -> {state}"
                );
            }
        }
    }
}
