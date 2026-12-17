
using System.Collections.Generic;
using UnityEngine;
using MidnightPursuit.Core;
using MidnightPursuit.Player;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Environment
{
    public class AlleywayGenerator : MonoBehaviour
    {
        [Header("Section References")]
        [SerializeField]
        private AlleywaySection sectionPrefab;

        [SerializeField]
        private Transform sectionParent;

        [Header("Obstacle References")]
        [SerializeField]
        private ObstacleDefinition[] obstacleDefinitions;

        public ObstacleDefinition[] ObstacleDefinitions =>
            obstacleDefinitions;
        [SerializeField]
        private QTEObstacle obstaclePrefab;

        [SerializeField]
        private Transform obstacleParent;

        [SerializeField]
        private QTEManager qteManager;

        [SerializeField]
        private QTEActivationZone activationZone;

        [SerializeField]
        private PlayerActionController playerActions;

        [Header("System References")]
        [SerializeField]
        private WorldMovementController worldMovement;

        [SerializeField]
        private GameManager gameManager;

        [Header("Generation Settings")]
        [SerializeField, Min(3)]
        private int sectionCount = 3;

        [SerializeField]
        private float initialCentreX = 0f;

        [SerializeField]
        private float recycleBoundary = -12f;

        [SerializeField]
        private bool randomDirections = true;

        private readonly List<AlleywaySection> sections =
            new List<AlleywaySection>();

        private int directionIndex;
        private int recycledSectionCount;

        public AlleywaySection SectionPrefab =>
            sectionPrefab;

        public Transform SectionParent =>
            sectionParent;

        public QTEObstacle ObstaclePrefab =>
            obstaclePrefab;

        public Transform ObstacleParent =>
            obstacleParent;

        public QTEManager QTEManager => qteManager;

        public QTEActivationZone ActivationZone =>
            activationZone;

        public PlayerActionController PlayerActions =>
            playerActions;

        public WorldMovementController WorldMovement =>
            worldMovement;

        public GameManager GameManager => gameManager;

        public int SectionCount => sectionCount;

        public float InitialCentreX => initialCentreX;

        public float RecycleBoundary => recycleBoundary;

        public bool RandomDirections => randomDirections;

        public int ActiveSectionCount => sections.Count;

        public int RecycledSectionCount =>
            recycledSectionCount;

        private bool roadApproaching;

        public bool IsRoadApproaching =>
            roadApproaching;

        public bool HasGeneratedSections =>
            sections.Count > 0;

        public float RightmostEdge =>
            sections.Count > 0
                ? sections[sections.Count - 1].RightEdge
                : initialCentreX;

        private void Start()
        {
            if (!HasValidReferences())
            {
                Debug.LogError(
                    "[AlleywayGenerator] Missing references.",
                    this
                );

                enabled = false;
                return;
            }

            GenerateInitialSections();
        }


        private bool HasValidObstacleDefinitions()
        {
            if (obstacleDefinitions == null ||
                obstacleDefinitions.Length == 0)
            {
                return false;
            }

            foreach (ObstacleDefinition definition
                     in obstacleDefinitions)
            {
                if (definition == null ||
                    !definition.HasValidDimensions)
                {
                    return false;
                }
            }

            return true;
        }


        private bool HasValidReferences()
        {
            return sectionPrefab != null &&
                   sectionParent != null &&
                   obstaclePrefab != null &&
                   obstacleParent != null &&
                   qteManager != null &&
                   activationZone != null &&
                   playerActions != null &&
                   worldMovement != null && 
                   HasValidObstacleDefinitions() &&
                   gameManager != null;
        }

        private void GenerateInitialSections()
        {
            for (int i = 0; i < sectionCount; i++)
            {
                Vector3 position = new Vector3(
                    initialCentreX +
                        i * sectionPrefab.Width,
                    0f,
                    0f
                );

                AlleywaySection section = Instantiate(
                    sectionPrefab,
                    position,
                    Quaternion.identity,
                    sectionParent
                );

                section.name = $"AlleywaySection_{i + 1}";

                sections.Add(section);

                // Keep the starting section obstacle-free.
                if (i > 0)
                    SpawnSectionObstacles(section);
            }

            Debug.Log(
                $"[AlleywayGenerator] Created " +
                $"{sections.Count} sections."
            );
        }

        private void Update()
        {
            if (gameManager.IsPaused ||
                gameManager.CurrentState !=
                    GameState.Running)
            {
                return;
            }

            float movement =
                worldMovement.CurrentSpeed *
                Time.deltaTime;

            if (movement <= 0f)
                return;

            foreach (AlleywaySection section in sections)
            {
                section.transform.position +=
                    Vector3.left * movement;
            }

            if (!roadApproaching)
            {
                RecycleSections();
            }
        }


        public bool BeginRoadApproach()
        {
            if (roadApproaching ||
                !HasGeneratedSections)
            {
                return false;
            }

            roadApproaching = true;

            Debug.Log(
                "[AlleywayGenerator] Road approach started."
            );

            return true;
        }

        public void CancelRoadApproach()
        {
            roadApproaching = false;
        }

        public void PrepareNextAlleyway()
        {
            if (qteManager != null)
            {
                qteManager.CancelActiveQTE();
            }

            foreach (AlleywaySection section in sections)
            {
                if (section != null)
                {
                    section.gameObject.SetActive(false);
                    Destroy(section.gameObject);
                }
            }

            sections.Clear();

            if (obstacleParent != null)
            {
                QTEObstacle[] obstacles =
                    obstacleParent
                        .GetComponentsInChildren<QTEObstacle>(
                            true
                        );

                foreach (QTEObstacle obstacle in obstacles)
                {
                    if (obstacle == null)
                        continue;

                    obstacle.gameObject.SetActive(false);
                    Destroy(obstacle.gameObject);
                }
            }

            roadApproaching = false;

            GenerateInitialSections();

            Debug.Log(
                "[AlleywayGenerator] Next alleyway prepared."
            );
        }


        private void RecycleSections()
        {
            while (sections.Count > 0)
            {
                AlleywaySection first = sections[0];

                if (first.RightEdge > recycleBoundary)
                    break;

                AlleywaySection last =
                    sections[sections.Count - 1];

                float newCentre =
                    last.RightEdge + first.Width * 0.5f;

                first.SetCentreX(newCentre);

                sections.RemoveAt(0);
                sections.Add(first);

                recycledSectionCount++;

                SpawnSectionObstacles(first);

                Debug.Log(
                    $"[AlleywayGenerator] Recycled section " +
                    $"{recycledSectionCount}."
                );
            }
        }

        private void SpawnSectionObstacles(
            AlleywaySection section)
        {
            Transform[] points =
                section.ObstacleSpawnPoints;

            if (points == null)
                return;

            foreach (Transform point in points)
            {
                if (point == null)
                    continue;

                // Avoid spawning directly in the visible area.
                if (point.position.x <= 8f)
                    continue;

                QTEObstacle obstacle = Instantiate(
                    obstaclePrefab,
                    point.position,
                    Quaternion.identity,
                    obstacleParent
                );


                obstacle.Initialise(
                    GetNextObstacleDefinition(),
                    qteManager,
                    activationZone,
                    worldMovement,
                    gameManager,
                    playerActions
                );

            }
        }


        private ObstacleDefinition GetNextObstacleDefinition()
        {
            if (randomDirections)
            {
                int index = Random.Range(
                    0,
                    obstacleDefinitions.Length
                );

                return obstacleDefinitions[index];
            }

            int sequentialIndex =
                directionIndex % obstacleDefinitions.Length;

            directionIndex++;

            return obstacleDefinitions[sequentialIndex];
        }

    }
}
