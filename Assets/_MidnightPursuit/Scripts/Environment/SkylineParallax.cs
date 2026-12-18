using UnityEngine;
using MidnightPursuit.Environment;

namespace MidnightPursuit.Environment
{
    public class SkylineParallax : MonoBehaviour
    {
        [SerializeField] private WorldMovementController worldMovement;
        [SerializeField] private Camera gameplayCamera;
        [SerializeField] private SpriteRenderer tile;
        [SerializeField, Min(0)] private float movementMultiplier = 0.15f;
        private SpriteRenderer[] tiles;
        private float width, offset, initialX;
        private void Start()
        {
            if (!worldMovement || !gameplayCamera || !tile || !tile.sprite)
            { Debug.LogError("Skyline: assign all references.", this); enabled = false; return; }
            width = tile.bounds.size.x;
            if (width <= 0 || !gameplayCamera.orthographic)
            { enabled = false; return; }
            initialX = tile.transform.position.x;
            float viewWidth = 2 * gameplayCamera.orthographicSize * gameplayCamera.aspect;
            int count = Mathf.CeilToInt(viewWidth / width) + 3;
            tiles = new SpriteRenderer[count];
            tiles[0] = tile;
            for (int i = 1; i < count; i++)
                tiles[i] = Instantiate(tile, tile.transform.parent);
            Layout();
        }
        private void LateUpdate()
        {
            if (tiles == null) return;
            offset = Mathf.Repeat(offset + worldMovement.CurrentSpeed * movementMultiplier * Time.deltaTime, width);
            Layout();
        }
        private void Layout()
        {
            float left = gameplayCamera.transform.position.x - gameplayCamera.orthographicSize * gameplayCamera.aspect;
            float first = left - Mathf.Repeat(left - initialX + offset, width) - width * 0.5f;
            for (int i = 0; i < tiles.Length; i++)
            {
                Vector3 p = tiles[i].transform.position;
                p.x = first + i * width;
                tiles[i].transform.position = p;
            }
        }
    }
}
