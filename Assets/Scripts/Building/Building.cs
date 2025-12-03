using UnityEngine;
using System.Collections;

namespace IsoGame.Building
{
    public class Building : MonoBehaviour
    {
        public BuildingData Data { get; private set; }
        public Vector2Int GridPosition { get; private set; }
        public bool IsConstructed { get; private set; } = false;

        private SpriteRenderer spriteRenderer;

        public void Initialize(BuildingData data, Vector2Int gridPos)
        {
            Data = data;
            GridPosition = gridPos;
            spriteRenderer = GetComponent<SpriteRenderer>();
            
            // Start construction logic
            StartCoroutine(ConstructionRoutine());
        }

        private IEnumerator ConstructionRoutine()
        {
            // Placeholder for construction visuals (e.g., scaffolding)
            Debug.Log($"{Data.buildingName} started construction.");
            
            // Simulate construction time
            yield return new WaitForSeconds(Data.constructionTime);
            
            CompleteConstruction();
        }

        private void CompleteConstruction()
        {
            IsConstructed = true;
            Debug.Log($"{Data.buildingName} construction completed!");
            
            // Enable production logic here
            StartCoroutine(ProductionRoutine());
        }

        private IEnumerator ProductionRoutine()
        {
            while (true)
            {
                if (Data.producedResource != ResourceType.None)
                {
                    yield return new WaitForSeconds(Data.productionInterval);
                    Debug.Log($"Produced {Data.productionAmount} {Data.producedResource}");
                    // Add to global resource manager
                }
                else
                {
                    yield break;
                }
            }
        }

        public void SetTransparent(bool transparent)
        {
            if (spriteRenderer)
            {
                Color color = spriteRenderer.color;
                color.a = transparent ? 0.5f : 1f;
                spriteRenderer.color = color;
            }
        }
        
        public void SetColor(Color color)
        {
            if (spriteRenderer)
            {
                spriteRenderer.color = color;
            }
        }

        public void SetSortingOrder(int order)
        {
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer) spriteRenderer.sortingOrder = order;
        }

        public void SetGridPosition(Vector2Int gridPos)
        {
            GridPosition = gridPos;
        }
    }
}
