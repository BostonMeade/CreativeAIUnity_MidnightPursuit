
using System;
using UnityEngine;
using MidnightPursuit.Core;

namespace MidnightPursuit.Pursuit
{
    public class CriminalController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private PursuitDistanceController pursuit;

        [SerializeField]
        private GameManager gameManager;

        [SerializeField]
        private Transform player;

        [SerializeField]
        private Transform criminalVisual;

        [SerializeField]
        private Transform attackOrigin;

        [SerializeField]
        private Camera gameplayCamera;

        [Header("Positioning")]
        [SerializeField, Min(0.1f)]
        private float minimumSeparation = 1.75f;

        [SerializeField, Min(0.1f)]
        private float rightEdgePadding = 1f;

        [SerializeField, Min(0.01f)]
        private float positionSmoothTime = 0.25f;

        private float originalHeight;
        private float originalDepth;
        private float horizontalVelocity;

        private bool initialised;

        public PursuitDistanceController Pursuit =>
            pursuit;

        public GameManager GameManager =>
            gameManager;

        public Transform Player => player;

        public Transform CriminalVisual =>
            criminalVisual;

        public Transform AttackOrigin =>
            attackOrigin;

        public Camera GameplayCamera =>
            gameplayCamera;

        public float MinimumSeparation =>
            minimumSeparation;

        public float RightEdgePadding =>
            rightEdgePadding;

        public float PositionSmoothTime =>
            positionSmoothTime;

        public bool IsVisible
        {
            get;
            private set;
        }

        public float TargetPositionX
        {
            get;
            private set;
        }

        public Vector3 CurrentPosition =>
            transform.position;

        public Vector3 AttackWorldPosition =>
            attackOrigin != null
                ? attackOrigin.position
                : transform.position;

        public bool CanThrowObjects =>
            initialised &&
            isActiveAndEnabled &&
            IsVisible &&
            pursuit != null &&
            pursuit.IsCriminalWithinVisibilityRange &&
            gameManager != null &&
            !gameManager.IsPaused &&
            !gameManager.IsGameOver &&
            gameManager.CurrentState ==
                GameState.Running;

        public event Action<bool>
            OnVisibilityChanged;

        private void Awake()
        {
            originalHeight = transform.position.y;
            originalDepth = transform.position.z;

            horizontalVelocity = 0f;

            if (criminalVisual != null)
            {
                criminalVisual.gameObject.SetActive(false);
            }

            IsVisible = false;
        }

        private void OnEnable()
        {
            if (pursuit != null)
            {
                pursuit.OnDistanceChanged +=
                    HandleDistanceChanged;
            }

            if (gameManager != null)
            {
                gameManager.OnStateChanged +=
                    HandleStateChanged;

                gameManager.OnPauseChanged +=
                    HandlePauseChanged;
            }

            if (initialised)
            {
                RefreshVisibility();
            }
        }

        private void Start()
        {
            if (!HasValidReferences())
            {
                Debug.LogError(
                    "[Criminal] Missing or invalid references.",
                    this
                );

                enabled = false;
                return;
            }

            initialised = true;

            RefreshVisibility();
        }

        private void OnDisable()
        {
            if (pursuit != null)
            {
                pursuit.OnDistanceChanged -=
                    HandleDistanceChanged;
            }

            if (gameManager != null)
            {
                gameManager.OnStateChanged -=
                    HandleStateChanged;

                gameManager.OnPauseChanged -=
                    HandlePauseChanged;
            }

            SetVisible(false);
        }

        private bool HasValidReferences()
        {
            return pursuit != null &&
                   gameManager != null &&
                   player != null &&
                   criminalVisual != null &&
                   criminalVisual != transform &&
                   criminalVisual.IsChildOf(transform) &&
                   attackOrigin != null &&
                   attackOrigin.IsChildOf(transform) &&
                   gameplayCamera != null &&
                   gameplayCamera.orthographic;
        }


        public void SnapToPursuitPosition()
        {
            if (!initialised ||
                pursuit == null ||
                gameManager == null ||
                gameManager.CurrentState != GameState.Running)
            {
                return;
            }

            horizontalVelocity = 0f;

            TargetPositionX =
                CalculateTargetPositionX(
                    pursuit.CurrentDistance
                );

            transform.position = new Vector3(
                TargetPositionX,
                originalHeight,
                originalDepth
            );

            RefreshVisibility();
        }

        private void LateUpdate()
        {
            if (!initialised ||
                gameManager.IsPaused)
            {
                return;
            }

            RefreshVisibility();

            if (!IsVisible)
                return;

            // Combat and apprehension controllers own
            // character positioning during their states.
            if (gameManager.CurrentState != GameState.Running)
            {
                horizontalVelocity = 0f;
                return;
            }

            TargetPositionX =
                CalculateTargetPositionX(
                    pursuit.CurrentDistance
                );

            Vector3 position = transform.position;

            position.x = Mathf.SmoothDamp(
                position.x,
                TargetPositionX,
                ref horizontalVelocity,
                positionSmoothTime,
                Mathf.Infinity,
                Time.deltaTime
            );

            position.x = Mathf.Clamp(
                position.x,
                GetMinimumPositionX(),
                GetMaximumPositionX()
            );

            position.y = originalHeight;
            position.z = originalDepth;

            transform.position = position;
        }



        private bool ShouldBeVisible()
        {
            if (!initialised ||
                pursuit == null ||
                gameManager == null ||
                gameManager.IsGameOver)
            {
                return false;
            }

            if (gameManager.CurrentState == GameState.Combat ||
                gameManager.CurrentState == GameState.Apprehension)
            {
                return true;
            }

            return gameManager.CurrentState == GameState.Running &&
                   pursuit.IsCriminalWithinVisibilityRange;
        }


        private void RefreshVisibility()
        {
            if (!initialised ||
                gameManager.IsPaused)
            {
                return;
            }

            SetVisible(ShouldBeVisible());
        }

        private void SetVisible(bool visible)
        {
            bool changed = IsVisible != visible;

            if (visible && changed)
            {
                horizontalVelocity = 0f;

                TargetPositionX =
                    CalculateTargetPositionX(
                        pursuit.CurrentDistance
                    );

                transform.position = new Vector3(
                    TargetPositionX,
                    originalHeight,
                    originalDepth
                );
            }

            if (!visible)
            {
                horizontalVelocity = 0f;
            }

            IsVisible = visible;

            if (criminalVisual != null &&
                criminalVisual.gameObject.activeSelf != visible)
            {
                criminalVisual.gameObject.SetActive(
                    visible
                );
            }

            if (!changed)
                return;

            Debug.Log(
                $"[Criminal] Visibility: {visible}"
            );

            OnVisibilityChanged?.Invoke(visible);
        }

        public float GetMinimumPositionX()
        {
            if (player == null)
                return transform.position.x;

            return player.position.x +
                   minimumSeparation;
        }

        public float GetMaximumPositionX()
        {
            float minimumX =
                GetMinimumPositionX();

            if (gameplayCamera == null)
                return minimumX;

            float halfWidth =
                gameplayCamera.orthographicSize *
                gameplayCamera.aspect;

            float rightBoundary =
                gameplayCamera.transform.position.x +
                halfWidth;

            return Mathf.Max(
                minimumX,
                rightBoundary - rightEdgePadding
            );
        }

        public float CalculateTargetPositionX(
            float pursuitDistance)
        {
            float minimumX =
                GetMinimumPositionX();

            float maximumX =
                GetMaximumPositionX();

            if (pursuit == null)
                return maximumX;

            float normalisedDistance =
                Mathf.InverseLerp(
                    pursuit.MinimumDistance,
                    pursuit.VisibilityThreshold,
                    pursuitDistance
                );

            return Mathf.Lerp(
                minimumX,
                maximumX,
                normalisedDistance
            );
        }

        private void HandleDistanceChanged(
            float previousDistance,
            float currentDistance)
        {
            RefreshVisibility();
        }

        private void HandleStateChanged(
            GameState previous,
            GameState next)
        {
            RefreshVisibility();
        }

        private void HandlePauseChanged(bool paused)
        {
            if (!paused)
            {
                RefreshVisibility();
            }
        }

        private void OnValidate()
        {
            minimumSeparation =
                Mathf.Max(0.1f, minimumSeparation);

            rightEdgePadding =
                Mathf.Max(0.1f, rightEdgePadding);

            positionSmoothTime =
                Mathf.Max(0.01f, positionSmoothTime);
        }
    }
}
