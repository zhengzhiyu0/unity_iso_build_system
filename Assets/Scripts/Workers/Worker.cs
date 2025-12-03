using UnityEngine;
using System.Collections;
using IsoGame.Grid;
using IsoGame.Building;

namespace IsoGame.Workers
{
    public class Worker : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 2f;
        
        private bool isBusy = false;

        // Move to a target grid position
        public void GoToBuild(Vector2Int targetGridPos, Building.Building targetBuilding)
        {
            if (isBusy) return;
            StartCoroutine(WorkRoutine(targetGridPos, targetBuilding));
        }

        private IEnumerator WorkRoutine(Vector2Int targetGridPos, Building.Building targetBuilding)
        {
            isBusy = true;

            Vector3 targetPos = GridManager.Instance.GridToWorld(targetGridPos);
            
            // Simple movement (no pathfinding for now, just direct line)
            while (Vector3.Distance(transform.position, targetPos) > 0.1f)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
                yield return null;
            }

            // Simulate working
            Debug.Log("Worker arrived at site. Building...");
            yield return new WaitForSeconds(2f); // Work animation time

            // Assuming the building handles its own construction timer, 
            // the worker might just trigger a "boost" or simply be visual.
            // For now, we just release the worker.
            
            isBusy = false;
            Debug.Log("Worker finished task.");
        }
    }
}
