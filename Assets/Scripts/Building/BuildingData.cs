using UnityEngine;

namespace IsoGame.Building
{
    [CreateAssetMenu(fileName = "NewBuildingData", menuName = "IsoGame/Building Data")]
    public class BuildingData : ScriptableObject
    {
        public string buildingName;
        public Vector2Int size = new Vector2Int(1, 1); // Size in grid cells
        public GameObject prefab;
        public Sprite icon;
        public int constructionTime = 5; // Seconds
        
        [Header("Resources")]
        public int woodCost;
        public int stoneCost;
        
        [Header("Production")]
        public ResourceType producedResource;
        public int productionAmount;
        public float productionInterval;
    }

    public enum ResourceType
    {
        None,
        Wood,
        Stone,
        Food,
        Gold
    }
}
