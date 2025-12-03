using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IsoGame.Building;

public class BuildScene : MonoBehaviour
{
    [Header("Test Buildings")]
    public BuildingData[] testBuildings;

    // Update is called once per frame
    void Update()
    {
        // Select Building 1
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SelectBuilding(0);
        }
        // Select Building 2
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SelectBuilding(1);
        }
        // Select Building 3
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SelectBuilding(2);
        }
        // Select Building 4
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            SelectBuilding(3);
        }
        // Cancel Placement
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (BuildingManager.Instance != null)
            {
                BuildingManager.Instance.CancelPlacement();
                BuildingManager.Instance.CancelMove();
            }
        }
    }

    private void SelectBuilding(int index)
    {
        if (testBuildings != null && index < testBuildings.Length && testBuildings[index] != null)
        {
            if (BuildingManager.Instance != null)
            {
                BuildingManager.Instance.SelectBuilding(testBuildings[index]);
                Debug.Log($"Selected building: {testBuildings[index].buildingName}");
            }
            else
            {
                Debug.LogError("BuildingManager instance not found!");
            }
        }
        else
        {
            Debug.LogWarning($"No building assigned at index {index}");
        }
    }
}
