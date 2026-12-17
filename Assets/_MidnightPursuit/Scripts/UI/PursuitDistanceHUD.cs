
using UnityEngine;
using MidnightPursuit.Core;
using MidnightPursuit.Pursuit;

namespace MidnightPursuit.UI
{
    public class PursuitDistanceHUD : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private PursuitDistanceController pursuit;

        [SerializeField]
        private GameManager gameManager;

        [Header("Presentation")]
        [SerializeField]
        private bool showHUD = true;

        [SerializeField, Min(0f)]
        private float feedbackDuration = 1.5f;

        private float feedbackRemaining;

        public PursuitDistanceController Pursuit =>
            pursuit;

        public GameManager GameManager =>
            gameManager;

        public bool ShowHUD => showHUD;

        private void OnEnable()
        {
            if (pursuit != null)
            {
                pursuit.OnDistanceChanged +=
                    HandleDistanceChanged;
            }
        }

        private void OnDisable()
        {
            if (pursuit != null)
            {
                pursuit.OnDistanceChanged -=
                    HandleDistanceChanged;
            }
        }

        private void HandleDistanceChanged(
            float previous,
            float current)
        {
            feedbackRemaining =
                feedbackDuration;
        }

        private void Update()
        {
            if (gameManager == null ||
                gameManager.IsPaused)
            {
                return;
            }

            feedbackRemaining = Mathf.Max(
                0f,
                feedbackRemaining - Time.deltaTime
            );
        }

        private void OnGUI()
        {
            if (!Application.isPlaying ||
                !showHUD ||
                pursuit == null ||
                gameManager == null ||
                gameManager.IsPaused)
            {
                return;
            }

            if (gameManager.CurrentState !=
                    GameState.Running &&
                gameManager.CurrentState !=
                    GameState.Defeat)
            {
                return;
            }

            float width = Mathf.Min(
                340f,
                Screen.width - 40f
            );

            Rect panel = new Rect(
                20f,
                20f,
                width,
                145f
            );

            GUI.Box(panel, "");

            GUIStyle titleStyle =
                new GUIStyle(GUI.skin.label);

            titleStyle.fontSize = 18;
            titleStyle.fontStyle = FontStyle.Bold;

            GUI.Label(
                new Rect(
                    panel.x + 12f,
                    panel.y + 8f,
                    width - 24f,
                    28f
                ),
                $"PURSUIT: {pursuit.CurrentDistance:0.#}" +
                $" / {pursuit.MaximumDistance:0.#}",
                titleStyle
            );

            DrawDistanceBar(
                new Rect(
                    panel.x + 12f,
                    panel.y + 43f,
                    width - 24f,
                    18f
                )
            );

            string status;

            if (pursuit.HasCriminalEscaped)
            {
                status = "CRIMINAL ESCAPED";
            }
            else if (
                pursuit.IsCriminalWithinEncounterRange)
            {
                status = "ENCOUNTER RANGE";
            }
            else if (
                pursuit.IsCriminalWithinVisibilityRange)
            {
                status = "CLOSE PURSUIT";
            }
            else
            {
                status = "CRIMINAL OUT OF VIEW";
            }

            GUI.Label(
                new Rect(
                    panel.x + 12f,
                    panel.y + 70f,
                    width - 24f,
                    24f
                ),
                status
            );

            if (feedbackRemaining > 0f)
            {
                GUIStyle feedbackStyle =
                    new GUIStyle(GUI.skin.label);

                feedbackStyle.fontSize = 14;

                feedbackStyle.normal.textColor =
                    pursuit.LastDistanceChange < 0f
                        ? Color.green
                        : Color.red;

                GUI.Label(
                    new Rect(
                        panel.x + 12f,
                        panel.y + 98f,
                        width - 24f,
                        24f
                    ),
                    $"{pursuit.LastChangeReason}: " +
                    $"{pursuit.LastDistanceChange:+0.##;-0.##;0}",
                    feedbackStyle
                );
            }
        }

        private void DrawDistanceBar(Rect bar)
        {
            DrawRectangle(
                bar,
                new Color(0.15f, 0.15f, 0.15f)
            );

            Color distanceColour;

            if (pursuit.IsCriminalWithinVisibilityRange)
            {
                distanceColour = Color.green;
            }
            else if (pursuit.NormalisedDistance >= 0.8f)
            {
                distanceColour = Color.red;
            }
            else
            {
                distanceColour =
                    new Color(0.9f, 0.65f, 0.15f);
            }

            DrawRectangle(
                new Rect(
                    bar.x,
                    bar.y,
                    bar.width *
                        pursuit.NormalisedDistance,
                    bar.height
                ),
                distanceColour
            );

            DrawThreshold(
                bar,
                pursuit.VisibilityThreshold,
                Color.white
            );

            DrawThreshold(
                bar,
                pursuit.EncounterThreshold,
                new Color(0.4f, 0.9f, 1f)
            );
        }

        private void DrawThreshold(
            Rect bar,
            float threshold,
            Color colour)
        {
            float position = Mathf.InverseLerp(
                pursuit.MinimumDistance,
                pursuit.MaximumDistance,
                threshold
            );

            DrawRectangle(
                new Rect(
                    bar.x + bar.width * position,
                    bar.y - 2f,
                    2f,
                    bar.height + 4f
                ),
                colour
            );
        }

        private void DrawRectangle(
            Rect rectangle,
            Color colour)
        {
            Color previous = GUI.color;

            GUI.color = colour;

            GUI.DrawTexture(
                rectangle,
                Texture2D.whiteTexture
            );

            GUI.color = previous;
        }
    }
}
