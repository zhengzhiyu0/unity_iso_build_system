using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using IsoGame.Grid;
using IsoGame.UI;

namespace IsoGame.Building
{
    public class BuildingManager : MonoBehaviour
    {
        public static BuildingManager Instance { get; private set; }

        [Header("References")]
        [SerializeField] private Tilemap groundTilemap; // To check if tile exists
        [SerializeField] private Transform buildingsContainer;
        
        [Header("Highlight Settings")]
        [SerializeField] private GameObject highlightPrefab; // A simple square sprite
        [SerializeField] private Color validColor = new Color(0, 1, 0, 0.5f);
        [SerializeField] private Color invalidColor = new Color(1, 0, 0, 0.5f);
        [Header("Render Order")]
        [SerializeField] private int buildingSortingOrder = 20;
        [SerializeField] private int yOrderMultiplier = 100;
        [SerializeField] private int yOrderBase = 0;
        [SerializeField] private int previewOrderOffset = 0;
        [SerializeField] private int foregroundMinOrder = 100;
        [Header("Auto Placement")]
        [SerializeField] private bool useCenterAsDefaultSpawn = true;
        [SerializeField] private Vector2Int defaultSpawnGrid = new Vector2Int(0, 0);

        private BuildingData selectedBuilding;
        private GameObject previewObject;
        private List<GameObject> highlightTiles = new List<GameObject>();
        private bool isPlacing = false;
        private Vector2Int currentGridPos;
        private Sprite runtimeHighlightSprite;
        private bool isMoving = false;
        private Building movingBuilding;
        private Vector2Int movingOriginalPos;
        private bool previewFollow = false;

        // Dictionary to track occupied tiles
        private Dictionary<Vector2Int, Building> occupiedTiles = new Dictionary<Vector2Int, Building>();

        private void Awake()
        {
            Instance = this;
        }

        public void SelectBuilding(BuildingData data)
        {
            if (isPlacing)
            {
                CancelPlacement();
            }

            selectedBuilding = data;
            isPlacing = true;
            previewFollow = false;
            
            // Create a preview object
            previewObject = new GameObject("BuildingPreview");
            SpriteRenderer sr = previewObject.AddComponent<SpriteRenderer>();
            Sprite previewSprite = data.icon;
            if (previewSprite == null && data.prefab != null)
            {
                var prefabSR = data.prefab.GetComponent<SpriteRenderer>();
                if (prefabSR != null) previewSprite = prefabSR.sprite;
            }
            sr.sprite = previewSprite;
            sr.sortingOrder = 10;
            Color c = sr.color;
            c.a = 0.7f;
            sr.color = c;

            Vector2Int spawn = GetDefaultSpawnGrid();
            Vector2Int startPos = spawn;
            if (!IsPlacementValid(spawn, data.size))
            {
                if (FindNearestValid(spawn, data.size, out Vector2Int found))
                {
                    startPos = found;
                }
            }
            currentGridPos = startPos;
            previewObject.transform.position = GetPlacementAnchorWorld(startPos, data.size);
            var psr = previewObject.GetComponent<SpriteRenderer>();
            if (psr != null) psr.sortingOrder = Mathf.Max(ComputeSortingOrder(previewObject.transform.position) + previewOrderOffset, foregroundMinOrder);
            UpdateHighlight(startPos);
            var ui = IsoGame.UI.UIManager.Instance != null ? IsoGame.UI.UIManager.Instance : UnityEngine.Object.FindObjectOfType<IsoGame.UI.UIManager>();
            if (ui != null)
            {
                ui.ShowActionOverlay(GetOverlayAnchorForPreview(), () => ConfirmPlacement(), () => CancelPlacement());
            }
        }

        public void UpdatePlacementPosition(Vector3 worldPosition)
        {
            if (!isPlacing && !isMoving) return;
            if (isPlacing && selectedBuilding == null) return;
            if (isMoving && movingBuilding == null) return;
            if (isPlacing && !previewFollow) return;

            Vector2Int gridPos = GridManager.Instance.WorldToGrid(worldPosition);
            
            if (gridPos != currentGridPos)
            {
                currentGridPos = gridPos;
                Vector2Int sz = selectedBuilding != null ? selectedBuilding.size : (movingBuilding != null ? movingBuilding.Data.size : new Vector2Int(1,1));
                Vector3 anchorPos = GetPlacementAnchorWorld(gridPos, sz);
                if (previewObject != null) previewObject.transform.position = anchorPos;
                var psr2 = previewObject != null ? previewObject.GetComponent<SpriteRenderer>() : null;
                if (psr2 != null) psr2.sortingOrder = Mathf.Max(ComputeSortingOrder(anchorPos) + previewOrderOffset, foregroundMinOrder);

                UpdateHighlight(gridPos);
                if (previewObject != null)
                {
                    var ui2 = IsoGame.UI.UIManager.Instance != null ? IsoGame.UI.UIManager.Instance : UnityEngine.Object.FindObjectOfType<IsoGame.UI.UIManager>();
                    if (ui2 != null) ui2.UpdateActionOverlay(GetOverlayAnchorForPreview());
                }
            }
        }

        private void UpdateHighlight(Vector2Int baseGridPos)
        {
            // Clear old highlights
            foreach (var go in highlightTiles) Destroy(go);
            highlightTiles.Clear();

            Vector2Int size = selectedBuilding != null ? selectedBuilding.size : (movingBuilding != null ? movingBuilding.Data.size : new Vector2Int(1, 1));
            bool isValid = isMoving ? IsPlacementValidWithIgnore(baseGridPos, size, movingBuilding) : IsPlacementValid(baseGridPos, size);
            Color color = isValid ? validColor : invalidColor;

            // Create highlight for each tile the building occupies
            for (int x = 0; x < size.x; x++)
            {
                for (int y = 0; y < size.y; y++)
                {
                    Vector2Int tilePos = new Vector2Int(baseGridPos.x + x, baseGridPos.y + y);
                    Vector3 worldPos = GridManager.Instance.GridToWorld(tilePos);

                    GameObject hl = CreateHighlightTile(worldPos, color);
                    highlightTiles.Add(hl);
                }
            }
            
            // Update preview color as well
            if (previewObject)
            {
                 SpriteRenderer sr = previewObject.GetComponent<SpriteRenderer>();
                 sr.color = isValid ? new Color(1, 1, 1, 0.7f) : new Color(1, 0, 0, 0.7f);
            }
        }

        private GameObject CreateHighlightTile(Vector3 position, Color color)
        {
            if (highlightPrefab != null)
            {
                GameObject obj = Instantiate(highlightPrefab, position, Quaternion.identity);
                var sr = obj.GetComponent<SpriteRenderer>();
                if (sr != null) sr.color = color; else { var srs = obj.GetComponentsInChildren<SpriteRenderer>(); if (srs.Length > 0) srs[0].color = color; }
                return obj;
            }
            GameObject tile = new GameObject("TileHighlight");
            var renderer = tile.AddComponent<SpriteRenderer>();
            renderer.sprite = GetRuntimeHighlightSprite();
            renderer.color = color;
            tile.transform.position = position;
            renderer.sortingOrder = 1000;
            return tile;
        }

        private Sprite GetRuntimeHighlightSprite()
        {
            if (runtimeHighlightSprite == null)
            {
                var tex = new Texture2D(2, 2);
                var cols = new Color[] { Color.white, Color.white, Color.white, Color.white };
                tex.SetPixels(cols);
                tex.Apply();
                runtimeHighlightSprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 100f);
            }
            return runtimeHighlightSprite;
        }

        public bool IsPlacementValid(Vector2Int basePos, Vector2Int size)
        {
            for (int x = 0; x < size.x; x++)
            {
                for (int y = 0; y < size.y; y++)
                {
                    Vector2Int checkPos = new Vector2Int(basePos.x + x, basePos.y + y);
                    if (!GridManager.Instance.IsInBounds(checkPos)) return false;
                    
                    // Check if occupied
                    if (occupiedTiles.ContainsKey(checkPos)) return false;
                    
                    // Check if ground exists (optional, depends on game design)
                    // if (!groundTilemap.HasTile(new Vector3Int(checkPos.x, checkPos.y, 0))) return false;
                }
            }
            return true;
        }

        public bool IsPlacementValidWithIgnore(Vector2Int basePos, Vector2Int size, Building ignore)
        {
            for (int x = 0; x < size.x; x++)
            {
                for (int y = 0; y < size.y; y++)
                {
                    Vector2Int checkPos = new Vector2Int(basePos.x + x, basePos.y + y);
                    if (!GridManager.Instance.IsInBounds(checkPos)) return false;
                    if (occupiedTiles.TryGetValue(checkPos, out Building occ))
                    {
                        if (occ != null && occ != ignore) return false;
                    }
                }
            }
            return true;
        }

        public bool FindNearestValid(Vector2Int from, Vector2Int size, out Vector2Int result)
        {
            if (IsPlacementValid(from, size)) { result = from; return true; }
            int maxRadius = 200;
            for (int r = 1; r <= maxRadius; r++)
            {
                for (int dx = -r; dx <= r; dx++)
                {
                    int dy = r - Mathf.Abs(dx);
                    Vector2Int p1 = new Vector2Int(from.x + dx, from.y + dy);
                    Vector2Int p2 = new Vector2Int(from.x + dx, from.y - dy);
                    if (IsPlacementValid(p1, size)) { result = p1; return true; }
                    if (IsPlacementValid(p2, size)) { result = p2; return true; }
                }
            }
            result = from;
            return false;
        }

        public Vector2Int GetDefaultSpawnGrid()
        {
            return useCenterAsDefaultSpawn ? GridManager.Instance.GetCenterGrid() : defaultSpawnGrid;
        }

        public bool SpawnBuilding(BuildingData data)
        {
            if (data == null) return false;
            Vector2Int start = GetDefaultSpawnGrid();
            Vector2Int pos = start;
            if (!IsPlacementValid(start, data.size))
            {
                if (!FindNearestValid(start, data.size, out pos))
                {
                    Debug.LogWarning($"No valid position found near {start} for {data.buildingName}");
                    return false;
                }
            }
            PlaceBuilding(data, pos);
            return true;
        }

        public void ConfirmPlacement()
        {
            if (!isPlacing || selectedBuilding == null) return;

            if (IsPlacementValid(currentGridPos, selectedBuilding.size))
            {
                PlaceBuilding(selectedBuilding, currentGridPos);
                CancelPlacement(); // Or keep placing? Document says "Confirm Placement" implies single action usually, but can be modified.
            }
            else
            {
                Debug.Log("Invalid placement!");
            }
        }

        public void CancelPlacement()
        {
            isPlacing = false;
            selectedBuilding = null;
            if (previewObject) Destroy(previewObject);
            foreach (var go in highlightTiles) Destroy(go);
            highlightTiles.Clear();
            if (UIManager.Instance != null) UIManager.Instance.HideActionOverlay();
        }

        public void TryBeginMove(Vector3 worldPos)
        {
            if (isMoving) return;
            Vector2Int gridPos = GridManager.Instance.WorldToGrid(worldPos);
            Building b = null;
            if (!occupiedTiles.TryGetValue(gridPos, out b))
            {
                var set = new HashSet<Building>(occupiedTiles.Values);
                foreach (var candidate in set)
                {
                    var sr = candidate.GetComponent<SpriteRenderer>();
                    if (sr != null && sr.bounds.Contains(worldPos)) { b = candidate; break; }
                }
            }
            if (b != null)
            {
                BeginMove(b);
            }
        }

        private void BeginMove(Building b)
        {
            if (isPlacing) CancelPlacement();
            movingBuilding = b;
            isMoving = true;
            movingOriginalPos = b.GridPosition;
            previewObject = new GameObject("BuildingMovePreview");
            var sr = previewObject.AddComponent<SpriteRenderer>();
            var bs = b.GetComponent<SpriteRenderer>();
            if (bs != null) sr.sprite = bs.sprite;
            sr.sortingOrder = 10;
            var c = sr.color; c.a = 0.7f; sr.color = c;
            currentGridPos = movingOriginalPos;
            previewObject.transform.position = GetPlacementAnchorWorld(currentGridPos, b.Data.size);
            var msr = previewObject.GetComponent<SpriteRenderer>();
            if (msr != null) msr.sortingOrder = Mathf.Max(ComputeSortingOrder(previewObject.transform.position) + previewOrderOffset, foregroundMinOrder);
            UpdateHighlight(currentGridPos);
            var ui3 = IsoGame.UI.UIManager.Instance != null ? IsoGame.UI.UIManager.Instance : UnityEngine.Object.FindObjectOfType<IsoGame.UI.UIManager>();
            if (ui3 != null)
            {
                ui3.ShowActionOverlay(GetOverlayAnchorForPreview(), () => ConfirmMove(), () => RemoveMovingBuilding());
            }
        }

        private void ConfirmMove()
        {
            if (!isMoving || movingBuilding == null) return;
            Vector2Int size = movingBuilding.Data.size;
            if (!IsPlacementValidWithIgnore(currentGridPos, size, movingBuilding)) return;
            for (int x = 0; x < size.x; x++)
            {
                for (int y = 0; y < size.y; y++)
                {
                    Vector2Int pos = new Vector2Int(movingOriginalPos.x + x, movingOriginalPos.y + y);
                    if (occupiedTiles.TryGetValue(pos, out Building occ) && occ == movingBuilding)
                    {
                        occupiedTiles.Remove(pos);
                    }
                }
            }
            for (int x = 0; x < size.x; x++)
            {
                for (int y = 0; y < size.y; y++)
                {
                    Vector2Int pos = new Vector2Int(currentGridPos.x + x, currentGridPos.y + y);
                    occupiedTiles[pos] = movingBuilding;
                }
            }
            Vector3 finalPos = previewObject != null ? previewObject.transform.position : GetPlacementAnchorWorld(currentGridPos, size);
            movingBuilding.transform.position = finalPos;
            movingBuilding.SetGridPosition(currentGridPos);
            var mbsr = movingBuilding.GetComponent<SpriteRenderer>();
            if (mbsr != null) mbsr.sortingOrder = Mathf.Max(ComputeSortingOrder(finalPos) + yOrderBase, foregroundMinOrder);
            movingOriginalPos = currentGridPos;
            CancelMovement();
        }

        private void CancelMovement()
        {
            isMoving = false;
            movingBuilding = null;
            if (previewObject) Destroy(previewObject);
            foreach (var go in highlightTiles) Destroy(go);
            highlightTiles.Clear();
            if (UIManager.Instance != null) UIManager.Instance.HideActionOverlay();
        }

        private void RemoveMovingBuilding()
        {
            if (!isMoving || movingBuilding == null) return;
            Vector2Int size = movingBuilding.Data.size;
            for (int x = 0; x < size.x; x++)
            {
                for (int y = 0; y < size.y; y++)
                {
                    Vector2Int pos = new Vector2Int(movingOriginalPos.x + x, movingOriginalPos.y + y);
                    if (occupiedTiles.TryGetValue(pos, out Building occ) && occ == movingBuilding)
                    {
                        occupiedTiles.Remove(pos);
                    }
                }
            }
            Destroy(movingBuilding.gameObject);
            CancelMovement();
        }

        public void CancelMove()
        {
            CancelMovement();
        }

        private void PlaceBuilding(BuildingData data, Vector2Int gridPos)
        {
            Vector3 worldPos = previewObject != null ? previewObject.transform.position : GetPlacementAnchorWorld(gridPos, data.size);
            if (data.prefab == null)
            {
                Debug.LogError("Building prefab is not assigned in BuildingData.");
                return;
            }
            GameObject buildingObj = Instantiate(data.prefab, worldPos, Quaternion.identity, buildingsContainer);
            Building building = buildingObj.GetComponent<Building>();
            if (building == null) building = buildingObj.AddComponent<Building>();
            var sr = buildingObj.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = Mathf.Max(ComputeSortingOrder(worldPos) + yOrderBase, foregroundMinOrder);
            
            building.Initialize(data, gridPos);
            building.SetSortingOrder(Mathf.Max(ComputeSortingOrder(worldPos) + yOrderBase, foregroundMinOrder));

            // Mark tiles as occupied
            for (int x = 0; x < data.size.x; x++)
            {
                for (int y = 0; y < data.size.y; y++)
                {
                    Vector2Int tilePos = new Vector2Int(gridPos.x + x, gridPos.y + y);
                    occupiedTiles[tilePos] = building;
                }
            }
        }
        
        // Method to handle click from InputManager
        public void OnGridClicked(Vector3 worldPos)
        {
            if (isPlacing) return;
            if (isMoving) return;
            Vector2Int gridPos = GridManager.Instance.WorldToGrid(worldPos);
            if (occupiedTiles.TryGetValue(gridPos, out Building building))
            {
            }
        }

        public bool IsMoving()
        {
            return isMoving;
        }

        public bool IsPlacing()
        {
            return isPlacing;
        }

        public bool IsPointerOnPreview(Vector3 worldPos)
        {
            if (previewObject == null) return false;
            var sr = previewObject.GetComponent<SpriteRenderer>();
            if (sr == null) return false;
            return sr.bounds.Contains(worldPos);
        }

        public bool TryBeginPreviewDrag(Vector3 worldPos)
        {
            if (IsPointerOnPreview(worldPos))
            {
                previewFollow = true;
                return true;
            }
            return false;
        }

        public void EndPreviewDrag()
        {
            previewFollow = false;
        }

        private Vector3 GetPlacementAnchorWorld(Vector2Int basePos, Vector2Int size)
        {
            if (size.x <= 1 && size.y <= 1)
            {
                return GridManager.Instance.GridToWorld(basePos);
            }
            return GridManager.Instance.GetTileBottomVertex(basePos);
        }

        private Vector3 GetOverlayAnchorForPreview()
        {
            if (previewObject != null)
            {
                var sr = previewObject.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    var b = sr.bounds;
                    return new Vector3(b.center.x, b.max.y, 0f);
                }
                return previewObject.transform.position;
            }
            return Vector3.zero;
        }

        private int ComputeSortingOrder(Vector3 worldPos)
        {
            return Mathf.RoundToInt(-worldPos.y * yOrderMultiplier);
        }
    }
}
