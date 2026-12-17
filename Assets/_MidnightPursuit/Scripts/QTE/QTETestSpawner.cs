
using UnityEngine;
using MidnightPursuit.Core;
using MidnightPursuit.Environment;
using MidnightPursuit.Player;

namespace MidnightPursuit.QTE
{
    public class QTETestSpawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private QTEObstacle obstaclePrefab;

        [SerializeField]
        private Transform obstacleParent;

        [SerializeField]
        private QTEManager qteManager;

        [SerializeField]
        private QTEActivationZone activationZone;

        [SerializeField]
        private WorldMovementController worldMovement;

        [SerializeField]
        private GameManager gameManager;

        [Header("Spawn Settings")]
        [SerializeField]
        private Vector3 spawnPosition =
            new Vector3(9f, -2.5f, 0f);

        [SerializeField, Min(3f)]
        private float spawnSpacing = 9f;

        [SerializeField]
        private bool autoSpawn = true;

        [SerializeField]
        private bool randomDirections = false;

        [SerializeField]
        private PlayerActionController playerActions;

        public PlayerActionController PlayerActions =>
            playerActions;
        private float nextSpawnDistance;
        private int directionIndex;

        public QTEObstacle ObstaclePrefab =>
            obstaclePrefab;

        public Transform ObstacleParent =>
            obstacleParent;

        public QTEManager QTEManager =>
            qteManager;

        public QTEActivationZone ActivationZone =>
            activationZone;

        public WorldMovementController WorldMovement =>
            worldMovement;

        public GameManager GameManager =>
            gameManager;

        public float SpawnSpacing => spawnSpacing;

        public Vector3 SpawnPosition => spawnPosition;

        public bool AutoSpawn => autoSpawn;

        private void Start()
        {
            if (worldMovement != null)
            {
                nextSpawnDistance =
                    worldMovement.DistanceTravelled;
            }
        }

        private void Update()
        {
            if (!autoSpawn ||
                !CanSpawn())
            {
                return;
            }

            if (worldMovement.DistanceTravelled >=
                nextSpawnDistance)
            {
                SpawnObstacle(GetNextDirection());

                nextSpawnDistance =
                    worldMovement.DistanceTravelled +
                    spawnSpacing;
            }
        }

        private bool CanSpawn()
        {
            return obstaclePrefab != null &&
                   obstacleParent != null &&
                   qteManager != null &&
                   activationZone != null &&
                   worldMovement != null &&
                   gameManager != null &&
                   !gameManager.IsPaused &&
                   gameManager.CurrentState ==
                       GameState.Running && playerActions != null &&
                   worldMovement.CurrentSpeed > 0f;
        }

        private QTEDirection GetNextDirection()
        {
            if (randomDirections)
            {
                return (QTEDirection)
                    Random.Range(0, 4);
            }

            QTEDirection direction =
                (QTEDirection)(directionIndex % 4);

            directionIndex++;

            return direction;
        }

        public void SpawnObstacle(
            QTEDirection direction)
        {
            if (!CanSpawn())
                return;

            QTEObstacle obstacle = Instantiate(
                obstaclePrefab,
                spawnPosition,
                Quaternion.identity,
                obstacleParent
            );

            obstacle.Initialise(
    direction,
    qteManager,
    activationZone,
    worldMovement,
    gameManager,
    playerActions
);
        }

        [ContextMenu("Testing/Spawn Next Obstacle")]
        private void DebugSpawn()
        {
            if (!Application.isPlaying)
                return;

            SpawnObstacle(GetNextDirection());

            if (worldMovement != null)
            {
                nextSpawnDistance =
                    worldMovement.DistanceTravelled +
                    spawnSpacing;
            }
        }
    }
}
