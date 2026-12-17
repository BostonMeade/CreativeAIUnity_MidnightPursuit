
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Core
{
    public class InputManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private InputActionAsset inputActions;

        [SerializeField]
        private GameManager gameManager;

        public InputActionAsset InputActions =>
            inputActions;

        public GameManager GameManager =>
            gameManager;

        public event Action<QTEDirection>
            OnDirectionPressed;

        public event Action OnApprehendPressed;

        private InputActionAsset runtimeActions;

        private InputActionMap gameplayMap;

        private InputAction upAction;
        private InputAction downAction;
        private InputAction leftAction;
        private InputAction rightAction;
        private InputAction apprehendAction;
        private InputAction pauseAction;

        private void Awake()
        {
            if (inputActions == null ||
                gameManager == null)
            {
                Debug.LogError(
                    "[InputManager] Missing required references."
                );

                enabled = false;
                return;
            }

            runtimeActions = Instantiate(inputActions);

            gameplayMap = runtimeActions.FindActionMap(
                "Gameplay", true
            );

            upAction = gameplayMap.FindAction(
                "QTEUp", true
            );

            downAction = gameplayMap.FindAction(
                "QTEDown", true
            );

            leftAction = gameplayMap.FindAction(
                "QTELeft", true
            );

            rightAction = gameplayMap.FindAction(
                "QTERight", true
            );

            apprehendAction = gameplayMap.FindAction(
                "Apprehend", true
            );

            pauseAction = gameplayMap.FindAction(
                "Pause", true
            );
        }

        private void OnEnable()
        {
            if (gameplayMap == null)
                return;

            upAction.performed += HandleUp;
            downAction.performed += HandleDown;
            leftAction.performed += HandleLeft;
            rightAction.performed += HandleRight;

            apprehendAction.performed += HandleApprehend;
            pauseAction.performed += HandlePause;

            gameplayMap.Enable();
        }

        private void OnDisable()
        {
            if (gameplayMap == null)
                return;

            upAction.performed -= HandleUp;
            downAction.performed -= HandleDown;
            leftAction.performed -= HandleLeft;
            rightAction.performed -= HandleRight;

            apprehendAction.performed -= HandleApprehend;
            pauseAction.performed -= HandlePause;

            gameplayMap.Disable();
        }

        private void OnDestroy()
        {
            if (runtimeActions != null)
                Destroy(runtimeActions);
        }

        private bool CanAcceptGameplayInput()
        {
            return gameManager != null &&
                   !gameManager.IsPaused &&
                   !gameManager.IsGameOver;
        }

        private void EmitDirection(QTEDirection direction)
        {
            if (!CanAcceptGameplayInput())
                return;

            OnDirectionPressed?.Invoke(direction);
        }

        private void HandleUp(
            InputAction.CallbackContext context)
        {
            EmitDirection(QTEDirection.Up);
        }

        private void HandleDown(
            InputAction.CallbackContext context)
        {
            EmitDirection(QTEDirection.Down);
        }

        private void HandleLeft(
            InputAction.CallbackContext context)
        {
            EmitDirection(QTEDirection.Left);
        }

        private void HandleRight(
            InputAction.CallbackContext context)
        {
            EmitDirection(QTEDirection.Right);
        }

        private void HandleApprehend(
            InputAction.CallbackContext context)
        {
            if (CanAcceptGameplayInput() &&
                gameManager.CurrentState ==
                    GameState.Apprehension)
            {
                OnApprehendPressed?.Invoke();
            }
        }

        private void HandlePause(
            InputAction.CallbackContext context)
        {
            if (gameManager != null)
                gameManager.TogglePause();
        }
    }
}
