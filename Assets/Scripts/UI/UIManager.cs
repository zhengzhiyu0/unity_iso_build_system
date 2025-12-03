using UnityEngine;
using IsoGame.Building;

namespace IsoGame.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Building Buttons")]
        [SerializeField] private BuildingData[] availableBuildings;

        private void Awake()
        {
            Instance = this;
        }

        // Link this to UI Buttons
        public void OnBuildingButtonClicked(int buildingIndex)
        {
            if (buildingIndex >= 0 && buildingIndex < availableBuildings.Length)
            {
                BuildingManager.Instance.SelectBuilding(availableBuildings[buildingIndex]);
            }
        }

        public void OnConfirmClicked()
        {
            BuildingManager.Instance.ConfirmPlacement();
        }

        public void OnCancelClicked()
        {
            BuildingManager.Instance.CancelPlacement();
        }
    }
}
