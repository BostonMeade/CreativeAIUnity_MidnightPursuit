
using UnityEngine;
using MidnightPursuit.QTE;

namespace MidnightPursuit.Environment
{
    [CreateAssetMenu(
        fileName = "ObstacleDefinition",
        menuName = "Midnight Pursuit/Obstacle Definition",
        order = 0)]
    public class ObstacleDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField]
        private string displayName = "Obstacle";

        [SerializeField]
        private QTEDirection requiredDirection;

        [Header("Visual Configuration")]
        [SerializeField]
        private Sprite obstacleSprite;

        [SerializeField]
        private Color obstacleColour = Color.white;

        [SerializeField]
        private Vector2 dimensions =
            new Vector2(1.2f, 0.8f);

        [SerializeField, Min(0f)]
        private float bottomHeight = 0f;

        [Header("Prompt Configuration")]
        [SerializeField, Min(0.1f)]
        private float promptHeight = 2.8f;

        public string DisplayName => displayName;

        public QTEDirection RequiredDirection =>
            requiredDirection;

        public Sprite ObstacleSprite =>
            obstacleSprite;

        public Color ObstacleColour =>
            obstacleColour;

        public Vector2 Dimensions => dimensions;

        public float BottomHeight => bottomHeight;

        public float PromptHeight => promptHeight;

        public float TopHeight =>
            bottomHeight + dimensions.y;

        public float CentreHeight =>
            bottomHeight + dimensions.y * 0.5f;

        public bool HasValidDimensions =>
            dimensions.x > 0f &&
            dimensions.y > 0f;

        public bool HasPromptClearance(
            float promptHalfHeight)
        {
            return promptHeight -
                promptHalfHeight >= TopHeight;
        }

        private void OnValidate()
        {
            dimensions.x =
                Mathf.Max(0.1f, dimensions.x);

            dimensions.y =
                Mathf.Max(0.1f, dimensions.y);

            bottomHeight =
                Mathf.Max(0f, bottomHeight);

            promptHeight =
                Mathf.Max(0.1f, promptHeight);
        }
    }
}
