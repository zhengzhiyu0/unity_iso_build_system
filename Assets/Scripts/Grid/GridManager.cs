using UnityEngine;
using UnityEngine.Tilemaps;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace IsoGame.Grid
{
    public class GridManager : MonoBehaviour
    {
        public static GridManager Instance { get; private set; }

        [Header("Grid Settings")]
        [SerializeField] private Tilemap tilemap;
        [SerializeField] private float tileWidth = 1.28f;
        [SerializeField] private float tileHeight = 0.64f;
        [SerializeField] private Vector2 origin = Vector2.zero;
        [SerializeField] private int gridWidth = 100;
        [SerializeField] private int gridHeight = 100;

        [Header("Debug Gizmos")]
        [SerializeField] private bool drawGridGizmos = true;
        [SerializeField] private Color gridLineColor = new Color(1f, 1f, 1f, 0.2f);
        [SerializeField] private bool drawGridCoordinates = false;
        [SerializeField] private int coordinatesStep = 10;
        [SerializeField] private Color coordinatesColor = new Color(1f, 1f, 0f, 1f);
        [SerializeField] private int coordinatesFontSize = 12;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        // Convert Logic Grid Coordinates (gx, gy) to World Position (Screen/World Space)
        public Vector3 GridToWorld(Vector2Int gridPos)
        {
            float x = (gridPos.x - gridPos.y) * (tileWidth / 2f) + origin.x;
            float y = (gridPos.x + gridPos.y) * (tileHeight / 2f) + origin.y;
            return new Vector3(x, y, 0);
        }

        // Convert World Position to Logic Grid Coordinates
        public Vector2Int WorldToGrid(Vector3 worldPos)
        {
            float dx = worldPos.x - origin.x;
            float dy = worldPos.y - origin.y;

            float gx = (dy / (tileHeight / 2f) + dx / (tileWidth / 2f)) / 2f;
            float gy = (dy / (tileHeight / 2f) - dx / (tileWidth / 2f)) / 2f;

            return new Vector2Int(Mathf.RoundToInt(gx), Mathf.RoundToInt(gy));
        }

        // Get the center position of a tile in world space
        public Vector3 GetTileCenter(Vector2Int gridPos)
        {
            return GridToWorld(gridPos); // In this formula, the result is already center if origin is correct
        }

        // Snap a world position to the nearest grid center
        public Vector3 SnapToGrid(Vector3 worldPos)
        {
            Vector2Int gridPos = WorldToGrid(worldPos);
            return GridToWorld(gridPos);
        }

        public void SetOrigin(Vector2 newOrigin)
        {
            origin = newOrigin;
        }

        public void SetOriginByTileCenter(Vector2 worldPoint, Vector2Int tileCoord)
        {
            float ox = worldPoint.x - (tileCoord.x - tileCoord.y) * (tileWidth / 2f);
            float oy = worldPoint.y - (tileCoord.x + tileCoord.y) * (tileHeight / 2f);
            origin = new Vector2(ox, oy);
        }

        public void SetOriginByTileBottomVertex(Vector2 worldPoint, Vector2Int tileCoord)
        {
            float ox = worldPoint.x - (tileCoord.x - tileCoord.y) * (tileWidth / 2f);
            float oy = (worldPoint.y + (tileHeight / 2f)) - (tileCoord.x + tileCoord.y) * (tileHeight / 2f);
            origin = new Vector2(ox, oy);
        }

        public Vector3 GetTileBottomVertex(Vector2Int gridPos)
        {
            return GridToWorld(gridPos) + new Vector3(0f, -tileHeight / 2f, 0f);
        }

        public Vector2Int GetCenterGrid()
        {
            int cx = Mathf.FloorToInt(gridWidth * 0.5f);
            int cy = Mathf.FloorToInt(gridHeight * 0.5f);
            return new Vector2Int(cx, cy);
        }

        public bool IsInBounds(Vector2Int gridPos)
        {
            return gridPos.x >= 0 && gridPos.y >= 0 && gridPos.x < gridWidth && gridPos.y < gridHeight;
        }
        
        public Vector2Int ClampToBounds(Vector2Int gridPos)
        {
            int x = Mathf.Clamp(gridPos.x, 0, gridWidth - 1);
            int y = Mathf.Clamp(gridPos.y, 0, gridHeight - 1);
            return new Vector2Int(x, y);
        }
        
        private void OnDrawGizmos()
        {
            if (!drawGridGizmos) return;
            Gizmos.color = gridLineColor;

            for (int gx = 0; gx < gridWidth; gx++)
            {
                for (int gy = 0; gy < gridHeight; gy++)
                {
                    Vector3 center = GridToWorld(new Vector2Int(gx, gy));
                    Vector3 top = center + new Vector3(0f, tileHeight / 2f, 0f);
                    Vector3 right = center + new Vector3(tileWidth / 2f, 0f, 0f);
                    Vector3 bottom = center - new Vector3(0f, tileHeight / 2f, 0f);
                    Vector3 left = center - new Vector3(tileWidth / 2f, 0f, 0f);

                    Gizmos.DrawLine(top, right);
                    Gizmos.DrawLine(right, bottom);
                    Gizmos.DrawLine(bottom, left);
                    Gizmos.DrawLine(left, top);

#if UNITY_EDITOR
                    if (drawGridCoordinates)
                    {
                        if ((gx % Mathf.Max(1, coordinatesStep)) == 0 && (gy % Mathf.Max(1, coordinatesStep)) == 0)
                        {
                            var style = new GUIStyle();
                            style.normal.textColor = coordinatesColor;
                            style.fontSize = coordinatesFontSize;
                            Handles.Label(center, $"{gx},{gy}", style);
                        }
                    }
#endif
                }
            }
        }
    }
}
