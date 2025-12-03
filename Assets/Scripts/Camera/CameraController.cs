using UnityEngine;
using IsoGame.Inputs;

namespace IsoGame.Cameras
{
    public class CameraController : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float minSize = 5f;
        [SerializeField] private float maxSize = 30f;
        [SerializeField] private float zoomSpeed = 2f;
        [SerializeField] private float moveSpeed = 1f;

        private Camera cam;

        private void Start()
        {
            cam = GetComponent<Camera>();
            if (cam == null) cam = Camera.main;
        }

        private void Update()
        {
            if (InputManager.Instance == null) return;
            if (cam == null) { cam = Camera.main; if (cam == null) return; }

            HandleZoom();
            HandleMovement();
        }

        private void HandleZoom()
        {
            if (cam == null) return;
            float zoomDelta = InputManager.Instance.ZoomDelta;
            if (Mathf.Abs(zoomDelta) > 0.001f)
            {
                cam.orthographicSize = Mathf.Clamp(cam.orthographicSize + zoomDelta * zoomSpeed, minSize, maxSize);
            }
        }

        private void HandleMovement()
        {
            if (cam == null) return;
            if (InputManager.Instance.IsDragging)
            {
                Vector3 delta = InputManager.Instance.DragDelta;
                cam.transform.position += delta * moveSpeed;
            }
        }

        public void MoveTo(Vector3 worldPosition)
        {
            if (cam == null) cam = GetComponent<Camera>();
            if (cam == null) cam = Camera.main;
            if (cam == null) return;
            Vector3 pos = cam.transform.position;
            pos.x = worldPosition.x;
            pos.y = worldPosition.y;
            cam.transform.position = pos;
        }
    }
}
