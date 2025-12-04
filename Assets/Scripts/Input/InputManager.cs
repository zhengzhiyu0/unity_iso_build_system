using UnityEngine;
using UnityEngine.EventSystems;
using IsoGame.Building;
using IsoGame.Grid;

namespace IsoGame.Inputs
{
    public class InputManager : MonoBehaviour
    {
        public static InputManager Instance { get; private set; }

        [SerializeField] private Camera mainCamera;

        // Events for Camera Controller
        public float ZoomDelta { get; private set; }
        public Vector3 DragDelta { get; private set; }
        public bool IsDragging { get; private set; }

        private Vector3 lastDragPosition;
        private bool isTouchSupported;
        private float longPressThreshold = 0.3f;
        private bool pointerHeld;
        private float pointerHeldTime;
        [Header("Debug HUD")]
        [SerializeField] private bool showGridHUD = true;
        [SerializeField] private Color hudTextColor = Color.white;
        [SerializeField] private int hudFontSize = 14;
        private Vector2Int hoveredGrid;
        private Vector2 lastPointerScreenPos;
        private Vector2 holdStartScreenPos;
        private bool holdCancelled;
        [SerializeField] private float holdMoveTolerancePixels = 10f;

        private void Awake()
        {
            Instance = this;
            if (mainCamera == null) mainCamera = Camera.main;
            isTouchSupported = Input.touchSupported;
            lastPointerScreenPos = Input.mousePosition;
            holdStartScreenPos = lastPointerScreenPos;
        }

        private void Update()
        {
            if (mainCamera == null) { mainCamera = Camera.main; if (mainCamera == null) return; }
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

            HandlePlacementInput();
            HandleCameraInput();
        }

        private void HandlePlacementInput()
        {
            Vector3 screenPos = Vector3.zero;
            bool clicked = false;
            bool released = false;

            if (isTouchSupported && Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                screenPos = touch.position;
                if (touch.phase == TouchPhase.Began) { clicked = true; pointerHeld = true; pointerHeldTime = 0f; holdStartScreenPos = screenPos; holdCancelled = false; }
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) { released = true; pointerHeld = false; pointerHeldTime = 0f; holdCancelled = false; }
                
            }
            else if (Input.GetMouseButtonDown(0))
            {
                screenPos = Input.mousePosition;
                clicked = true;
                pointerHeld = true;
                pointerHeldTime = 0f;
                holdStartScreenPos = screenPos;
                holdCancelled = false;
            }
            else
            {
                screenPos = Input.mousePosition; // For hover
            }

            if (Input.GetMouseButtonUp(0)) { released = true; pointerHeld = false; pointerHeldTime = 0f; }

            Vector3 worldPos = mainCamera.ScreenToWorldPoint(screenPos);
            worldPos.z = 0;
            if (GridManager.Instance != null)
            {
                hoveredGrid = GridManager.Instance.WorldToGrid(worldPos);
            }

            if (BuildingManager.Instance != null && pointerHeld)
            {
                BuildingManager.Instance.UpdatePlacementPosition(worldPos);
            }
            lastPointerScreenPos = new Vector2(screenPos.x, screenPos.y);

            // Handle Click / Begin Drag
            if (clicked)
            {
                if (BuildingManager.Instance != null)
                {
                    if (BuildingManager.Instance.IsPlacing())
                    {
                        bool began = BuildingManager.Instance.TryBeginPreviewDrag(worldPos);
                        if (!began)
                        {
                            BuildingManager.Instance.OnGridClicked(worldPos);
                        }
                    }
                    else
                    {
                        if (BuildingManager.Instance.IsMoving())
                        {
                            BuildingManager.Instance.OnGridClicked(worldPos);
                        }
                        else
                        {
                            BuildingManager.Instance.TryBeginMove(worldPos);
                            if (!BuildingManager.Instance.IsMoving())
                            {
                                BuildingManager.Instance.OnGridClicked(worldPos);
                            }
                        }
                    }
                }
            }

            if (pointerHeld)
            {
                pointerHeldTime += Time.deltaTime;
                if (!holdCancelled)
                {
                    float d = (new Vector2(screenPos.x, screenPos.y) - holdStartScreenPos).magnitude;
                    if (d > holdMoveTolerancePixels) holdCancelled = true;
                }
                if (pointerHeldTime >= longPressThreshold)
                {
                    if (BuildingManager.Instance != null && !holdCancelled)
                    {
                        if (BuildingManager.Instance.IsPlacing())
                        {
                            BuildingManager.Instance.TryBeginPreviewDrag(worldPos);
                        }
                        else if (!BuildingManager.Instance.IsMoving())
                        {
                            BuildingManager.Instance.TryBeginMove(worldPos);
                        }
                    }
                }
            }

            if (released)
            {
                if (BuildingManager.Instance != null)
                {
                    BuildingManager.Instance.EndPreviewDrag();
                }
            }
        }

        private void OnGUI()
        {
            if (!showGridHUD) return;
            var style = new GUIStyle(GUI.skin.label);
            style.fontSize = hudFontSize;
            style.normal.textColor = hudTextColor;
            GUI.Label(new Rect(10, 10, 240, 24), $"Grid: {hoveredGrid.x},{hoveredGrid.y}", style);
        }

        private void HandleCameraInput()
        {
            ZoomDelta = 0;
            DragDelta = Vector3.zero;
            IsDragging = false;

            bool canPan = BuildingManager.Instance == null || (!BuildingManager.Instance.IsPlacing() && !BuildingManager.Instance.IsMoving());

            if (Input.GetMouseButtonDown(1) || (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Moved))
            {
                Vector3 currentPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
                if (Input.touchCount > 0) currentPos = mainCamera.ScreenToWorldPoint(Input.GetTouch(0).position);
                
                lastDragPosition = currentPos;
            }
            else if (Input.GetMouseButton(1) || (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Moved))
            {
                Vector3 currentPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
                if (Input.touchCount > 0) currentPos = mainCamera.ScreenToWorldPoint(Input.GetTouch(0).position);

                DragDelta = lastDragPosition - currentPos;
                IsDragging = true;
            }

            if (canPan)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    Vector3 currentPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
                    lastDragPosition = currentPos;
                }
                else if (Input.GetMouseButton(0))
                {
                    Vector3 currentPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
                    DragDelta = lastDragPosition - currentPos;
                    IsDragging = true;
                }
            }

            // Zoom (Scroll Wheel or Pinch)
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll != 0)
            {
                float mult = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) ? 10f : 5f;
                ZoomDelta = -scroll * mult;
            }

            // Pinch to Zoom
            if (Input.touchCount == 2)
            {
                Touch touchZero = Input.GetTouch(0);
                Touch touchOne = Input.GetTouch(1);

                Vector2 touchZeroPrevPos = touchZero.position - touchZero.deltaPosition;
                Vector2 touchOnePrevPos = touchOne.position - touchOne.deltaPosition;

                float prevTouchDeltaMag = (touchZeroPrevPos - touchOnePrevPos).magnitude;
                float touchDeltaMag = (touchZero.position - touchOne.position).magnitude;

                float deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;

                ZoomDelta = deltaMagnitudeDiff * 0.01f; // Sensitivity
            }
        }
    }
}
