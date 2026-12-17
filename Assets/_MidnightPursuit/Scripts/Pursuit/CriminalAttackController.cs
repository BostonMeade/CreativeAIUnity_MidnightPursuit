
using System;
using System.Collections.Generic;
using UnityEngine;
using MidnightPursuit.Core;
using MidnightPursuit.Environment;
using MidnightPursuit.Player;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Pursuit
{
    public class CriminalAttackController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private CriminalController criminal;

        [SerializeField]
        private PursuitDistanceController pursuit;

        [SerializeField]
        private GameManager gameManager;

        [SerializeField]
        private WorldMovementController worldMovement;

        [SerializeField]
        private QTEManager qteManager;

        [SerializeField]
        private QTEActivationZone activationZone;

        [SerializeField]
        private PlayerActionController playerActions;

        [Header("Spawning")]
        [SerializeField]
        private Transform environmentalObstacleParent;

        [SerializeField]
        private Transform thrownObjectParent;

        [SerializeField]
        private ThrownObjectQTE thrownObjectPrefab;

        [Header("Attack Settings")]
        [SerializeField, Min(0f)]
        private float preparationDuration = 0.3f;

        [SerializeField, Min(0.1f)]
        private float minimumWarningTime = 0.5f;

        [SerializeField, Min(0f)]
        private float windowClearance = 0.35f;

        [SerializeField, Min(0f)]
        private float throwArcHeight = 0.8f;

        [SerializeField, Min(0.1f)]
        private float cleanupDistance = 2f;

        [SerializeField, Min(0.1f)]
        private float schedulingLookAhead = 12f;

        [Header("Debug Presentation")]
        [SerializeField]
        private bool showPreparationIndicator = true;

        private readonly List<ThrownObjectQTE>
            activeObjects =
                new List<ThrownObjectQTE>();

        private readonly HashSet<int>
            usedGapEnds = new HashSet<int>();

        private readonly List<QTEObstacle>
            sortedObstacles =
                new List<QTEObstacle>();

        private QTEObstacle reservedFirst;
        private QTEObstacle reservedSecond;

        private float reservedTargetDistance;
        private float preparationRemaining;

        private bool initialised;
        private bool preparing;

        public CriminalController Criminal =>
            criminal;

        public PursuitDistanceController Pursuit =>
            pursuit;

        public GameManager GameManager =>
            gameManager;

        public WorldMovementController WorldMovement =>
            worldMovement;

        public QTEManager QTEManager =>
            qteManager;

        public QTEActivationZone ActivationZone =>
            activationZone;

        public PlayerActionController PlayerActions =>
            playerActions;

        public Transform EnvironmentalObstacleParent =>
            environmentalObstacleParent;

        public Transform ThrownObjectParent =>
            thrownObjectParent;

        public ThrownObjectQTE ThrownObjectPrefab =>
            thrownObjectPrefab;

        public float PreparationDuration =>
            preparationDuration;

        public float MinimumWarningTime =>
            minimumWarningTime;

        public float WindowClearance =>
            windowClearance;

        public float ThrowArcHeight =>
            throwArcHeight;

        public float CleanupDistance =>
            cleanupDistance;

        public float SchedulingLookAhead =>
            schedulingLookAhead;

        public bool IsPreparing => preparing;

        public int ActiveObjectCount =>
            activeObjects.Count;

        public int TotalAttacksThrown
        {
            get;
            private set;
        }

        public int SuccessfulAttackQTEs
        {
            get;
            private set;
        }

        public int FailedAttackQTEs
        {
            get;
            private set;
        }

        private bool useDynamicPreparationDuration;

        private float dynamicPreparationDuration;

        private float reservedPreparationDuration;

        public float EffectivePreparationDuration =>
            useDynamicPreparationDuration
                ? dynamicPreparationDuration
                : preparationDuration;

        public float ReservedPreparationDuration =>
            reservedPreparationDuration;

        public void SetDynamicPreparationDuration(
            float duration)
        {
            if (float.IsNaN(duration) ||
                float.IsInfinity(duration))
            {
                return;
            }

            dynamicPreparationDuration =
                Mathf.Max(0.01f, duration);

            useDynamicPreparationDuration = true;
        }

        public void ClearDynamicPreparationDuration()
        {
            useDynamicPreparationDuration = false;
        }

        public event Action<ThrownObjectQTE>
            OnAttackThrown;

        private void Start()
        {
            if (!HasValidReferences())
            {
                Debug.LogError(
                    "[CriminalAttack] Invalid references.",
                    this
                );

                enabled = false;
                return;
            }

            initialised = true;
        }

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged +=
                    HandleStateChanged;
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged -=
                    HandleStateChanged;
            }

            CancelAllAttacks();
        }

        private bool HasValidReferences()
        {
            return criminal != null &&
                   pursuit != null &&
                   gameManager != null &&
                   worldMovement != null &&
                   qteManager != null &&
                   activationZone != null &&
                   playerActions != null &&
                   environmentalObstacleParent != null &&
                   thrownObjectParent != null &&
                   thrownObjectPrefab != null &&
                   environmentalObstacleParent !=
                       thrownObjectParent;
        }

        private void LateUpdate()
        {
            if (!initialised)
                return;

            activeObjects.RemoveAll(
                item => item == null
            );

            if (gameManager.IsPaused)
                return;

            if (gameManager.IsGameOver ||
                gameManager.CurrentState !=
                    GameState.Running)
            {
                CancelAllAttacks();
                return;
            }

            if (!criminal.CanThrowObjects)
            {
                CancelPreparation();
                return;
            }

            if (worldMovement.CurrentSpeed <= 0f)
                return;

            if (preparing)
            {
                UpdatePreparation();
                return;
            }

            TryReserveAttack();
        }

        public float GetMinimumCentreSpacing()
        {
            if (activationZone == null)
                return 0f;

            return activationZone.EarlyDistance +
                   activationZone.LateDistance +
                   windowClearance;
        }

        public bool CanFitAttackInGap(
            float gapWidth)
        {
            return activationZone != null &&
                   gapWidth >=
                       GetMinimumCentreSpacing() * 2f;
        }

        public float CalculateGapMidpoint(
            float firstPosition,
            float secondPosition)
        {
            return (firstPosition +
                    secondPosition) * 0.5f;
        }

        private void CollectObstacles()
        {
            sortedObstacles.Clear();

            QTEObstacle[] obstacles =
                environmentalObstacleParent
                    .GetComponentsInChildren
                        <QTEObstacle>();

            foreach (QTEObstacle obstacle in obstacles)
            {
                if (obstacle == null ||
                    obstacle.ActivationPrompt == null)
                {
                    continue;
                }

                sortedObstacles.Add(obstacle);
            }

            sortedObstacles.Sort(
                (first, second) =>
                    first.ActivationPrompt.position.x
                    .CompareTo(
                        second.ActivationPrompt.position.x
                    )
            );
        }

        private float GetConservativeSchedulingSpeed()
        {
            float maximumFlowMultiplier = 1.5f;

            float potentialSpeed =
                worldMovement.BaseSpeed *
                worldMovement.SpeedMultiplier *
                worldMovement.ExhaustionMultiplier *
                maximumFlowMultiplier;

            return Mathf.Max(
                worldMovement.CurrentSpeed,
                potentialSpeed
            );
        }



        private void TryReserveAttack()
        {
            CollectObstacles();

            float activationX =
                activationZone.transform.position.x;

            float speed =
                worldMovement.CurrentSpeed;

            float minimumLeadDistance =
    GetConservativeSchedulingSpeed() *
    (EffectivePreparationDuration +
     minimumWarningTime) +
    activationZone.EarlyDistance;

            for (int i = 0;
                 i < sortedObstacles.Count - 1;
                 i++)
            {
                QTEObstacle first =
                    sortedObstacles[i];

                QTEObstacle second =
                    sortedObstacles[i + 1];

                if (second.IsResolved)
                    continue;

                if (usedGapEnds.Contains(
                        second.GetInstanceID()))
                {
                    continue;
                }

                float firstX =
                    first.ActivationPrompt.position.x;

                float secondX =
                    second.ActivationPrompt.position.x;

                float gapWidth = secondX - firstX;

                if (!CanFitAttackInGap(gapWidth))
                    continue;

                float midpoint =
                    CalculateGapMidpoint(
                        firstX,
                        secondX
                    );

                float leadDistance =
                    midpoint - activationX;

                if (leadDistance <
                        minimumLeadDistance ||
                    leadDistance >
                        schedulingLookAhead)
                {
                    continue;
                }

                float targetDistance =
                    worldMovement.DistanceTravelled +
                    leadDistance;

                if (!IsReservationClear(
                        targetDistance))
                {
                    continue;
                }

                reservedFirst = first;
                reservedSecond = second;

                reservedTargetDistance =
                    targetDistance;

                // Capture the current duration for this reservation.
                reservedPreparationDuration =
                    EffectivePreparationDuration;

                preparationRemaining =
                    reservedPreparationDuration;

                preparing = true;

                Debug.Log(
                    "[CriminalAttack] Preparing throw."
                );

                return;
            }
        }

        private bool IsReservationClear(
            float targetDistance)
        {
            float spacing =
                GetMinimumCentreSpacing();

            foreach (ThrownObjectQTE item
                     in activeObjects)
            {
                if (item == null ||
                    item.IsResolved)
                {
                    continue;
                }

                if (Mathf.Abs(
                        item.TargetWorldDistance -
                        targetDistance) < spacing)
                {
                    return false;
                }
            }

            return true;
        }

        private void UpdatePreparation()
        {
            if (reservedFirst == null ||
                reservedSecond == null ||
                reservedSecond.IsResolved)
            {
                CancelPreparation();
                return;
            }

            preparationRemaining -=
                Time.deltaTime;

            if (preparationRemaining > 0f)
                return;

            LaunchReservedAttack();
        }

        private void LaunchReservedAttack()
        {
            if (!criminal.CanThrowObjects ||
                reservedFirst == null ||
                reservedSecond == null)
            {
                CancelPreparation();
                return;
            }

            float firstX =
                reservedFirst.ActivationPrompt.position.x;

            float secondX =
                reservedSecond.ActivationPrompt.position.x;

            float midpoint =
                CalculateGapMidpoint(
                    firstX,
                    secondX
                );

            float remainingDistance =
                midpoint -
                activationZone.transform.position.x;

            float requiredLead =
    GetConservativeSchedulingSpeed() *
    minimumWarningTime +
    activationZone.EarlyDistance;

            if (!CanFitAttackInGap(
                    secondX - firstX) ||
                remainingDistance < requiredLead)
            {
                CancelPreparation();
                return;
            }

            reservedTargetDistance =
                worldMovement.DistanceTravelled +
                remainingDistance;

            if (!IsReservationClear(
                    reservedTargetDistance))
            {
                CancelPreparation();
                return;
            }

            int gapID =
                reservedSecond.GetInstanceID();

            QTEDirection direction =
                (QTEDirection)UnityEngine.Random.Range(
                    0,
                    4
                );

            Vector3 origin =
                criminal.AttackWorldPosition;

            ThrownObjectQTE item = Instantiate(
                thrownObjectPrefab,
                origin,
                Quaternion.identity,
                thrownObjectParent
            );

            bool success = item.Initialise(
                direction,
                origin,
                reservedTargetDistance,
                throwArcHeight,
                cleanupDistance,
                gameManager,
                worldMovement,
                qteManager,
                activationZone,
                playerActions,
                pursuit,
                criminal.Player
            );

            if (!success)
            {
                Destroy(item.gameObject);

                Debug.LogError(
                    "[CriminalAttack] Initialisation failed."
                );

                CancelPreparation();
                return;
            }

            usedGapEnds.Add(gapID);

            activeObjects.Add(item);

            item.OnResolved +=
                HandleAttackResolved;

            TotalAttacksThrown++;

            CancelPreparation();

            Debug.Log(
                $"[CriminalAttack] Thrown: {direction}. " +
                $"Total: {TotalAttacksThrown}"
            );

            OnAttackThrown?.Invoke(item);
        }

        private void HandleAttackResolved(
            ThrownObjectQTE item,
            QTEResult result)
        {
            item.OnResolved -=
                HandleAttackResolved;

            if (result == QTEResult.Success)
            {
                SuccessfulAttackQTEs++;
            }
            else if (
                result == QTEResult.WrongInput ||
                result == QTEResult.Missed)
            {
                FailedAttackQTEs++;
            }
        }

        private void CancelPreparation()
        {
            preparing = false;
            preparationRemaining = 0f;
            reservedPreparationDuration = 0f;

            reservedFirst = null;
            reservedSecond = null;

            reservedTargetDistance = 0f;
        }

        public void CancelAllAttacks()
        {
            CancelPreparation();

            foreach (ThrownObjectQTE item
                     in activeObjects)
            {
                if (item == null)
                    continue;

                item.OnResolved -=
                    HandleAttackResolved;

                item.CancelAndDestroy();
            }

            activeObjects.Clear();
            usedGapEnds.Clear();
        }

        private void HandleStateChanged(
            GameState previous,
            GameState next)
        {
            if (next != GameState.Running)
            {
                CancelAllAttacks();
            }
        }

        private void OnGUI()
        {
            if (!Application.isPlaying ||
                !showPreparationIndicator ||
                !preparing ||
                criminal == null ||
                !criminal.IsVisible ||
                gameManager.IsPaused)
            {
                return;
            }

            Vector3 position =
                criminal.CurrentPosition +
                Vector3.up * 2.5f;

            Vector3 screen =
                criminal.GameplayCamera
                    .WorldToScreenPoint(position);

            GUIStyle style =
                new GUIStyle(GUI.skin.label);

            style.fontSize = 30;
            style.fontStyle = FontStyle.Bold;
            style.alignment =
                TextAnchor.MiddleCenter;

            style.normal.textColor =
                Color.yellow;

            GUI.Label(
                new Rect(
                    screen.x - 25f,
                    Screen.height - screen.y - 25f,
                    50f,
                    50f
                ),
                "!",
                style
            );
        }
    }
}
