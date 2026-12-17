
using System;
using UnityEngine;
using MidnightPursuit.Core;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Environment
{
    public class RoadCrossingController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private RoadSection roadPrefab;

        [SerializeField]
        private Transform roadParent;

        [SerializeField]
        private AlleywayGenerator alleywayGenerator;

        [SerializeField]
        private WorldMovementController worldMovement;

        [SerializeField]
        private GameManager gameManager;

        [SerializeField]
        private QTEManager qteManager;

        [SerializeField]
        private Transform player;

        [Header("Encounter Scheduling")]
        [SerializeField, Min(1f)]
        private float firstRoadDelay = 20f;

        [SerializeField, Min(1f)]
        private float minimumRoadInterval = 20f;

        [SerializeField, Min(1f)]
        private float maximumRoadInterval = 35f;

        [Header("Temporary Encounter")]
        [SerializeField, Min(0.1f)]
        private float placeholderCrossingDuration = 4f;

        [SerializeField]
        private bool showDebugOverlay = true;
        [SerializeField]
        private RoadChoiceController choiceController;

        public RoadChoiceController ChoiceController =>
            choiceController;
        [SerializeField]
        private RoadCinematicController cinematicController;

        public RoadCinematicController CinematicController =>
            cinematicController;

        private RoadSection activeRoad;

        private float runningTime;
        private float nextRoadDelay;
        private float encounterTimer;

        private int completedCrossings;

        public RoadCrossingPhase CurrentPhase
        {
            get;
            private set;
        } = RoadCrossingPhase.Inactive;

        public RoadSection RoadPrefab => roadPrefab;

        public Transform RoadParent => roadParent;

        public AlleywayGenerator AlleywayGenerator =>
            alleywayGenerator;

        public WorldMovementController WorldMovement =>
            worldMovement;

        public GameManager GameManager => gameManager;

        public QTEManager QTEManager => qteManager;

        public Transform Player => player;

        public float FirstRoadDelay => firstRoadDelay;

        public float MinimumRoadInterval =>
            minimumRoadInterval;

        public float MaximumRoadInterval =>
            maximumRoadInterval;

        public float PlaceholderCrossingDuration =>
            placeholderCrossingDuration;

        public RoadSection ActiveRoad => activeRoad;

        public int CompletedCrossings =>
            completedCrossings;

        public float RunningTime => runningTime;

        public event Action<RoadCrossingPhase>
            OnPhaseChanged;

        public event Action OnCrossingStarted;

        public event Action OnCrossingCompleted;

        private void Start()
        {
            if (!HasValidReferences())
            {
                Debug.LogError(
                    "[RoadCrossing] Missing or invalid references.",
                    this
                );

                enabled = false;
                return;
            }

            nextRoadDelay = firstRoadDelay;
            runningTime = 0f;
            encounterTimer = 0f;
            completedCrossings = 0;

            SetPhase(RoadCrossingPhase.Inactive);
        }

        private void OnEnable()
        {
            if (choiceController != null)
            {
                choiceController.OnChoiceSelected +=
                    HandleCrossingChoice;

                choiceController.OnSafeCrossingCompleted +=
                    HandleSafeCrossingCompleted;
            }
        }
        private void OnDisable()
        {
            if (choiceController != null)
            {
                choiceController.OnChoiceSelected -=
                    HandleCrossingChoice;

                choiceController.OnSafeCrossingCompleted -=
                    HandleSafeCrossingCompleted;
            }
        }

        private bool HasValidReferences()
        {
            return roadPrefab != null &&
                   roadPrefab.CrossingPoint != null &&
                   roadParent != null &&
                   alleywayGenerator != null &&
                   worldMovement != null &&
                   gameManager != null &&
                   qteManager != null &&
                   player != null && choiceController != null && cinematicController != null;
        }

        private void Update()
        {
            if (gameManager == null ||
                gameManager.IsPaused)
            {
                return;
            }

            if (gameManager.IsGameOver)
            {
                AbortEncounter();
                return;
            }

            switch (CurrentPhase)
            {
                case RoadCrossingPhase.Inactive:
                    UpdateScheduling();
                    break;

                case RoadCrossingPhase.Approaching:
                    UpdateApproach();
                    break;

                case RoadCrossingPhase.Choosing:
                case RoadCrossingPhase.SafeCrossing:
                case RoadCrossingPhase.RiskyCrossing:

                    if (gameManager.CurrentState !=
                        GameState.RoadCrossing)
                    {
                        AbortEncounter();
                    }

                    break;
            }
        }

        public void CompleteCinematicCrossing()
        {
            if (CurrentPhase !=
                RoadCrossingPhase.RiskyCrossing)
            {
                return;
            }

            choiceController.RecordOutcome(
                cinematicController.LastSuccessfulQTEs,
                cinematicController.LastFailedQTEs
            );

            CompleteCrossing();
        }


        private void UpdateScheduling()
        {
            if (gameManager.CurrentState !=
                GameState.Running)
            {
                return;
            }

            if (worldMovement.CurrentSpeed <= 0f)
                return;

            runningTime += Time.deltaTime;

            if (runningTime >= nextRoadDelay)
            {
                TryStartRoadApproach();
            }
        }

        public bool TryStartRoadApproach()
        {
            if (!Application.isPlaying ||
                !isActiveAndEnabled ||
                !HasValidReferences() ||
                CurrentPhase != RoadCrossingPhase.Inactive ||
                gameManager.IsPaused ||
                gameManager.CurrentState != GameState.Running ||
                worldMovement.CurrentSpeed <= 0f ||
                !alleywayGenerator.HasGeneratedSections)
            {
                return false;
            }

            if (!alleywayGenerator.BeginRoadApproach())
                return false;

            float centreX =
                alleywayGenerator.RightmostEdge +
                roadPrefab.Width * 0.5f;

            activeRoad = Instantiate(
                roadPrefab,
                new Vector3(centreX, 0f, 0f),
                Quaternion.identity,
                roadParent
            );

            activeRoad.name = "RoadSection_Active";

            SetPhase(RoadCrossingPhase.Approaching);

            Debug.Log(
                "[RoadCrossing] Road generated."
            );

            return true;
        }

        private void UpdateApproach()
        {
            if (activeRoad == null)
            {
                AbortEncounter();
                return;
            }

            if (gameManager.CurrentState !=
                GameState.Running)
            {
                return;
            }

            float movement =
                worldMovement.CurrentSpeed *
                Time.deltaTime;

            activeRoad.transform.position +=
                Vector3.left * movement;

            if (activeRoad.CrossingPoint.position.x <=
                player.position.x)
            {
                BeginEncounter();
            }
        }



        private void BeginEncounter()
        {
            if (!gameManager.TryChangeState(
                    GameState.RoadCrossing))
            {
                return;
            }

            float correction =
                player.position.x -
                activeRoad.CrossingPoint.position.x;

            activeRoad.transform.position +=
                Vector3.right * correction;

            qteManager.CancelActiveQTE();

            SetPhase(RoadCrossingPhase.Choosing);

            Debug.Log(
                "[RoadCrossing] Waiting for crossing choice."
            );

            OnCrossingStarted?.Invoke();

            if (!choiceController.BeginChoice(activeRoad))
            {
                Debug.LogError(
                    "[RoadCrossing] Unable to begin choice."
                );

                CompleteCrossing();
            }
        }

        private void HandleCrossingChoice(
            RoadCrossingChoice choice)
        {
            if (CurrentPhase !=
                RoadCrossingPhase.Choosing ||
                gameManager.CurrentState !=
                    GameState.RoadCrossing)
            {
                return;
            }

            switch (choice)
            {
                case RoadCrossingChoice.Safe:

                    SetPhase(
                        RoadCrossingPhase.SafeCrossing
                    );

                    if (!choiceController.BeginSafeCrossing(
                            player,
                            cinematicController.GameplayCamera))
                    {
                        Debug.LogError(
                            "[RoadCrossing] Safe crossing failed to start."
                        );

                        choiceController.CancelEncounter();
                        CompleteCrossing();
                    }

                    break;

                case RoadCrossingChoice.Risky:

                    SetPhase(
                        RoadCrossingPhase.RiskyCrossing
                    );

                    if (!cinematicController.BeginSequence(
                            activeRoad))
                    {
                        Debug.LogError(
                            "[RoadCrossing] Cinematic failed to start."
                        );

                        choiceController.CancelEncounter();
                        CompleteCrossing();
                    }

                    break;
            }
        }

        private void HandleSafeCrossingCompleted()
        {
            if (CurrentPhase !=
                RoadCrossingPhase.SafeCrossing)
            {
                return;
            }

            CompleteCrossing();
        }



        private void UpdatePlaceholderCrossing()
        {
            if (gameManager.CurrentState !=
                GameState.RoadCrossing)
            {
                AbortEncounter();
                return;
            }

            encounterTimer -= Time.deltaTime;

            if (encounterTimer <= 0f)
            {
                CompleteCrossing();
            }
        }

        private void CompleteCrossing()
        {
            if (gameManager.CurrentState !=
                GameState.RoadCrossing ||
                gameManager.IsPaused)
            {
                return;
            }

            SetPhase(RoadCrossingPhase.Departing);

            if (choiceController != null)
            {
                choiceController.EndEncounter();
            }

            RemoveActiveRoad();

            alleywayGenerator.PrepareNextAlleyway();

            if (!gameManager.TryChangeState(
                    GameState.Running))
            {
                AbortEncounter();
                return;
            }

            completedCrossings++;

            runningTime = 0f;

            nextRoadDelay = UnityEngine.Random.Range(
                minimumRoadInterval,
                Mathf.Max(
                    minimumRoadInterval,
                    maximumRoadInterval
                )
            );

            SetPhase(RoadCrossingPhase.Inactive);

            Debug.Log(
                $"[RoadCrossing] Completed crossing " +
                $"{completedCrossings}."
            );

            OnCrossingCompleted?.Invoke();
        }

        private void RemoveActiveRoad()
        {
            if (activeRoad == null)
                return;

            activeRoad.gameObject.SetActive(false);

            Destroy(activeRoad.gameObject);

            activeRoad = null;
        }

        private void AbortEncounter()
        {
            if (CurrentPhase ==
                RoadCrossingPhase.Inactive)
            {
                return;
            }
            if (cinematicController != null)
            {
                cinematicController.CancelSequence();
            }

            if (choiceController != null)
            {
                choiceController.CancelEncounter();
            }

            RemoveActiveRoad();

            if (alleywayGenerator != null)
            {
                if (gameManager != null &&
                    gameManager.CurrentState ==
                        GameState.Running)
                {
                    alleywayGenerator.PrepareNextAlleyway();
                }
                else
                {
                    alleywayGenerator.CancelRoadApproach();
                }
            }

            runningTime = 0f;
            encounterTimer = 0f;

            SetPhase(RoadCrossingPhase.Inactive);
        }

        private void SetPhase(RoadCrossingPhase phase)
        {
            if (CurrentPhase == phase)
                return;

            CurrentPhase = phase;

            Debug.Log(
                $"[RoadCrossing] Phase: {phase}"
            );

            OnPhaseChanged?.Invoke(phase);
        }

        [ContextMenu("Testing/Start Road Approach")]
        private void DebugStartRoad()
        {
            TryStartRoadApproach();
        }



        [ContextMenu("Testing/Complete Crossing")]
        private void DebugCompleteCrossing()
        {
            if (!Application.isPlaying ||
                gameManager.IsPaused)
            {
                return;
            }

            switch (CurrentPhase)
            {
                case RoadCrossingPhase.Choosing:

                    choiceController.SelectChoice(
                        RoadCrossingChoice.Safe
                    );

                    break;

                case RoadCrossingPhase.SafeCrossing:

                    choiceController
                        .ForceCompleteSafeCrossing();

                    break;

                case RoadCrossingPhase.RiskyCrossing:

                    cinematicController
                        .ForceCompleteSequence();

                    break;
            }
        }



        private void OnGUI()
        {
            if (!Application.isPlaying ||
                !showDebugOverlay ||
                gameManager == null ||
                gameManager.IsGameOver)
            {
                return;
            }

            if (CurrentPhase ==
                RoadCrossingPhase.Inactive)
            {
                return;
            }

            if (CurrentPhase ==
                RoadCrossingPhase.Approaching)
            {
                GUI.Box(
                    new Rect(
                        Screen.width * 0.5f - 110f,
                        20f,
                        220f,
                        45f
                    ),
                    "ROAD AHEAD"
                );

                return;
            }

            if (CurrentPhase ==
                RoadCrossingPhase.Choosing)
            {
                GUILayout.BeginArea(
                    new Rect(
                        Screen.width * 0.5f - 160f,
                        30f,
                        320f,
                        140f
                    ),
                    GUI.skin.box
                );

                GUILayout.Label("ROAD CROSSING");

                GUILayout.Label(
                    "Temporary encounter - M3.3.1"
                );

                GUILayout.Label(
                    $"Resuming in: " +
                    $"{Mathf.Max(0f, encounterTimer):F1}s"
                );

                GUILayout.Label(
                    $"Completed crossings: " +
                    $"{completedCrossings}"
                );

                GUILayout.EndArea();
            }
        }
    }
}
