
using System;
using UnityEngine;
using MidnightPursuit.Core;
using MidnightPursuit.Pursuit;
using MidnightPursuit.Player;
using MidnightPursuit.QTE;
using MidnightPursuit.Environment;

namespace MidnightPursuit.Combat
{
    public class CombatEncounterController : MonoBehaviour
    {
        [Header("Core References")]
        [SerializeField]
        private GameManager gameManager;

        [SerializeField]
        private PursuitDistanceController pursuit;

        [SerializeField]
        private CriminalController criminal;

        [SerializeField]
        private CriminalAttackController criminalAttacks;

        [SerializeField]
        private QTEManager qteManager;

        [SerializeField]
        private QTEActivationZone activationZone;

        [SerializeField]
        private PlayerActionController playerActions;

        [Header("Character References")]
        [SerializeField]
        private Transform player;

        [SerializeField]
        private Transform playerVisual;

        [SerializeField]
        private Transform criminalVisual;

        [SerializeField]
        private Camera gameplayCamera;

        [Header("Combat Positioning")]
        [SerializeField, Min(0.1f)]
        private float positioningDuration = 1f;

        [SerializeField, Min(0.1f)]
        private float combatSeparation = 2.5f;

        [SerializeField]
        private float combatCentreOffset = 0f;

        [Header("Debug Settings")]
        [SerializeField]
        private bool showDebugOverlay = true;

        //[SerializeField]
        //private float debugReturnDistance = 25f;

        [SerializeField]
        private EncounterRecoveryController recoveryController;
        public EncounterRecoveryController RecoveryController =>
    recoveryController;

        private Vector3 originalPlayerPosition;
        private Vector3 originalCriminalPosition;

        private Vector3 targetPlayerPosition;
        private Vector3 targetCriminalPosition;

        private float positioningElapsed;

        private bool initialised;
        private bool encounterPoseCached;

        private bool activationLineWasActive;
        private bool activationWindowWasActive;
        private bool activationVisualsCached;

        private SpriteRenderer criminalRenderer;
        private SpriteRenderer playerRenderer;

        private bool originalCriminalFlip;
        private bool originalPlayerFlip;

        public CombatEncounterPhase CurrentPhase
        {
            get;
            private set;
        } = CombatEncounterPhase.Inactive;

        public bool IsEncounterActive =>
            CurrentPhase ==
                CombatEncounterPhase.Positioning ||
            CurrentPhase ==
                CombatEncounterPhase.Ready;

        public bool IsCombatReady =>
            CurrentPhase ==
                CombatEncounterPhase.Ready &&
            gameManager != null &&
            gameManager.CurrentState ==
                GameState.Combat;

        public float PositioningProgress =>
            Mathf.Clamp01(
                positioningElapsed /
                Mathf.Max(0.01f, positioningDuration)
            );

        public int TotalEncounters
        {
            get;
            private set;
        }

        public GameManager GameManager =>
            gameManager;

        public PursuitDistanceController Pursuit =>
            pursuit;

        public CriminalController Criminal =>
            criminal;

        public CriminalAttackController CriminalAttacks =>
            criminalAttacks;

        public QTEManager QTEManager =>
            qteManager;

        public QTEActivationZone ActivationZone =>
            activationZone;

        public PlayerActionController PlayerActions =>
            playerActions;

        public Transform Player => player;

        public Transform PlayerVisual =>
            playerVisual;

        public Transform CriminalVisual =>
            criminalVisual;

        public Camera GameplayCamera =>
            gameplayCamera;

        public float PositioningDuration =>
            positioningDuration;

        public float CombatSeparation =>
            combatSeparation;

        public float CombatCentreOffset =>
            combatCentreOffset;

        public event Action OnEncounterStarted;
        public event Action OnCombatReady;
        public event Action OnEncounterEnded;

        public event Action<
            CombatEncounterPhase,
            CombatEncounterPhase
        > OnPhaseChanged;

        private void Start()
        {
            if (!HasValidReferences())
            {
                Debug.LogError(
                    "[CombatEncounter] Invalid references.",
                    this
                );

                enabled = false;
                return;
            }

            playerRenderer =
                playerVisual.GetComponentInChildren
                    <SpriteRenderer>(true);

            criminalRenderer =
                criminalVisual.GetComponentInChildren
                    <SpriteRenderer>(true);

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

            RestoreEncounterPresentation();

            CurrentPhase =
                CombatEncounterPhase.Inactive;
        }

        private bool HasValidReferences()
        {
            return gameManager != null &&
                   pursuit != null &&
                   criminal != null &&
                   criminalAttacks != null &&
                   qteManager != null &&
                   activationZone != null &&
                   playerActions != null &&
                   player != null &&
                   playerVisual != null &&
                   criminalVisual != null &&
                   gameplayCamera != null &&
                   gameplayCamera.orthographic &&
                   criminal.Player == player &&
                   criminal.CriminalVisual ==
                       criminalVisual && recoveryController != null;
        }

        private void LateUpdate()
        {
            if (!initialised ||
                gameManager.IsPaused)
            {
                return;
            }

            switch (gameManager.CurrentState)
            {
                case GameState.Running:
                    UpdateEncounterEligibility();
                    break;

                case GameState.Combat:
                    if (CurrentPhase ==
                        CombatEncounterPhase.Positioning)
                    {
                        UpdatePositioning();
                    }
                    break;

                default:
                    if (CurrentPhase ==
                        CombatEncounterPhase
                            .WaitingForClearQTE)
                    {
                        SetPhase(
                            CombatEncounterPhase.Inactive
                        );
                    }
                    break;
            }
        }


        public bool IsEligibleForEncounter()
        {
            return initialised &&
                   gameManager != null &&
                   pursuit != null &&
                   recoveryController != null &&
                   recoveryController.CanBeginEncounter &&
                   !gameManager.IsPaused &&
                   !gameManager.IsGameOver &&
                   gameManager.CurrentState ==
                       GameState.Running &&
                   pursuit.IsCriminalWithinEncounterRange;
        }


        private void UpdateEncounterEligibility()
        {
            if (!IsEligibleForEncounter())
            {
                if (CurrentPhase !=
                    CombatEncounterPhase.Inactive)
                {
                    SetPhase(
                        CombatEncounterPhase.Inactive
                    );
                }

                return;
            }

            if (qteManager.HasActiveChallenge)
            {
                SetPhase(
                    CombatEncounterPhase
                        .WaitingForClearQTE
                );

                return;
            }

            BeginEncounter();
        }

        public bool BeginEncounter()
        {
            if (!IsEligibleForEncounter() ||
                IsEncounterActive ||
                qteManager.HasActiveChallenge)
            {
                return false;
            }

            CacheEncounterPresentation();

            playerActions.ResetAction();

            positioningElapsed = 0f;

            CalculateCombatTargets(
                out targetPlayerPosition,
                out targetCriminalPosition
            );

            // Enter Combat before cancelling future attacks.
            // The existing state listeners will suspend pursuit.
            if (!gameManager.TryChangeState(
                    GameState.Combat))
            {
                encounterPoseCached = false;
                return false;
            }

            criminalAttacks.CancelAllAttacks();

            CacheAndHideActivationVisuals();

            FaceCharactersTowardsEachOther();

            TotalEncounters++;

            SetPhase(
                CombatEncounterPhase.Positioning
            );

            Debug.Log(
                $"[CombatEncounter] Started. " +
                $"Distance: {pursuit.CurrentDistance:0.##}"
            );

            OnEncounterStarted?.Invoke();

            return true;
        }

        private void CacheEncounterPresentation()
        {
            originalPlayerPosition =
                player.position;

            originalCriminalPosition =
                criminal.transform.position;

            if (playerRenderer != null)
            {
                originalPlayerFlip =
                    playerRenderer.flipX;
            }

            if (criminalRenderer != null)
            {
                originalCriminalFlip =
                    criminalRenderer.flipX;
            }

            encounterPoseCached = true;
        }

        public void CalculateCombatTargets(
            out Vector3 playerTarget,
            out Vector3 criminalTarget)
        {
            float centreX =
                gameplayCamera.transform.position.x +
                combatCentreOffset;

            float halfSeparation =
                combatSeparation * 0.5f;

            playerTarget = new Vector3(
                centreX - halfSeparation,
                player.position.y,
                player.position.z
            );

            criminalTarget = new Vector3(
                centreX + halfSeparation,
                criminal.transform.position.y,
                criminal.transform.position.z
            );
        }

        private void FaceCharactersTowardsEachOther()
        {
            // The existing character sprites are assumed
            // to face right in their normal pursuit pose.
            if (playerRenderer != null)
            {
                playerRenderer.flipX =
                    originalPlayerFlip;
            }

            if (criminalRenderer != null)
            {
                criminalRenderer.flipX =
                    !originalCriminalFlip;
            }
        }

        private void UpdatePositioning()
        {
            positioningElapsed += Time.deltaTime;

            float progress = PositioningProgress;

            float easedProgress =
                Mathf.SmoothStep(
                    0f,
                    1f,
                    progress
                );

            player.position = Vector3.Lerp(
                originalPlayerPosition,
                targetPlayerPosition,
                easedProgress
            );

            criminal.transform.position =
                Vector3.Lerp(
                    originalCriminalPosition,
                    targetCriminalPosition,
                    easedProgress
                );

            if (progress >= 1f)
            {
                CompletePositioning();
            }
        }

        private void CompletePositioning()
        {
            if (CurrentPhase !=
                CombatEncounterPhase.Positioning)
            {
                return;
            }

            player.position =
                targetPlayerPosition;

            criminal.transform.position =
                targetCriminalPosition;

            SetPhase(
                CombatEncounterPhase.Ready
            );

            Debug.Log(
                "[CombatEncounter] Combat ready."
            );

            OnCombatReady?.Invoke();
        }

        private void CacheAndHideActivationVisuals()
        {
            if (activationVisualsCached)
                return;

            if (activationZone.ActivationLine != null)
            {
                GameObject line =
                    activationZone.ActivationLine.gameObject;

                activationLineWasActive =
                    line.activeSelf;

                line.SetActive(false);
            }

            if (activationZone.WindowVisual != null)
            {
                GameObject window =
                    activationZone.WindowVisual.gameObject;

                activationWindowWasActive =
                    window.activeSelf;

                window.SetActive(false);
            }

            activationVisualsCached = true;
        }

        private void RestoreActivationVisuals()
        {
            if (!activationVisualsCached)
                return;

            if (activationZone != null)
            {
                if (activationZone.ActivationLine != null)
                {
                    activationZone.ActivationLine.gameObject
                        .SetActive(activationLineWasActive);
                }

                if (activationZone.WindowVisual != null)
                {
                    activationZone.WindowVisual.gameObject
                        .SetActive(activationWindowWasActive);
                }
            }

            activationVisualsCached = false;
        }

        private void RestoreEncounterPresentation()
        {
            if (encounterPoseCached)
            {
                if (player != null)
                {
                    player.position =
                        originalPlayerPosition;
                }

                if (criminal != null)
                {
                    criminal.transform.position =
                        originalCriminalPosition;
                }

                if (playerRenderer != null)
                {
                    playerRenderer.flipX =
                        originalPlayerFlip;
                }

                if (criminalRenderer != null)
                {
                    criminalRenderer.flipX =
                        originalCriminalFlip;
                }

                encounterPoseCached = false;
            }

            RestoreActivationVisuals();
        }

        private void HandleStateChanged(
            GameState previous,
            GameState next)
        {
            if (next == GameState.RoadCrossing &&
                CurrentPhase ==
                    CombatEncounterPhase.WaitingForClearQTE)
            {
                SetPhase(
                    CombatEncounterPhase.Inactive
                );
            }

            bool leavingCombatSequence =
                (previous == GameState.Combat ||
                 previous == GameState.Apprehension) &&
                next != GameState.Combat &&
                next != GameState.Apprehension;

            if (!leavingCombatSequence)
                return;

            RestoreEncounterPresentation();

            positioningElapsed = 0f;

            SetPhase(
                CombatEncounterPhase.Inactive
            );

            if (next == GameState.Running &&
                criminal != null)
            {
                criminal.SnapToPursuitPosition();
            }

            Debug.Log(
                "[CombatEncounter] Encounter ended."
            );

            OnEncounterEnded?.Invoke();
        }

        private void SetPhase(
            CombatEncounterPhase next)
        {
            if (CurrentPhase == next)
                return;

            CombatEncounterPhase previous =
                CurrentPhase;

            CurrentPhase = next;

            OnPhaseChanged?.Invoke(
                previous,
                next
            );
        }


        [ContextMenu("Testing/Return To Pursuit")]
        public void DebugReturnToPursuit()
        {
            if (!Application.isPlaying ||
                !initialised ||
                gameManager == null ||
                recoveryController == null ||
                gameManager.IsPaused)
            {
                return;
            }

            switch (gameManager.CurrentState)
            {
                case GameState.Combat:
                    recoveryController
                        .RecoverFromCombatFailure();
                    break;

                case GameState.Apprehension:
                    recoveryController
                        .RecoverFromApprehensionFailure();
                    break;
            }
        }


        [ContextMenu("Testing/Complete Positioning")]
        private void DebugCompletePositioning()
        {
            if (!Application.isPlaying ||
                !initialised ||
                gameManager.IsPaused ||
                gameManager.CurrentState !=
                    GameState.Combat ||
                CurrentPhase !=
                    CombatEncounterPhase.Positioning)
            {
                return;
            }

            positioningElapsed =
                positioningDuration;

            CompletePositioning();
        }

        private void OnValidate()
        {
            positioningDuration =
                Mathf.Max(0.1f, positioningDuration);

            combatSeparation =
                Mathf.Max(0.1f, combatSeparation);
        }

        private void OnGUI()
        {
            if (!Application.isPlaying ||
                !initialised ||
                !showDebugOverlay ||
                gameManager.IsPaused ||
                gameManager.CurrentState !=
                    GameState.Combat)
            {
                return;
            }

            float width =
                Mathf.Min(420f, Screen.width - 40f);

            Rect panel = new Rect(
                (Screen.width - width) * 0.5f,
                20f,
                width,
                135f
            );

            GUILayout.BeginArea(panel, GUI.skin.box);

            GUIStyle titleStyle =
                new GUIStyle(GUI.skin.label);

            titleStyle.fontSize = 22;
            titleStyle.fontStyle = FontStyle.Bold;
            titleStyle.alignment =
                TextAnchor.MiddleCenter;

            GUILayout.Label(
                "COMBAT ENCOUNTER",
                titleStyle
            );

            if (CurrentPhase ==
                CombatEncounterPhase.Positioning)
            {
                GUILayout.Label(
                    "Characters moving into position..."
                );

                GUILayout.HorizontalSlider(
                    PositioningProgress,
                    0f,
                    1f
                );
            }
            else if (IsCombatReady)
            {
                GUILayout.Label(
                    "Combat ready - M5.2 pending."
                );

                if (GUILayout.Button(
                        "Testing: Return to Pursuit"))
                {
                    DebugReturnToPursuit();
                }
            }

            GUILayout.EndArea();
        }
    }
}
