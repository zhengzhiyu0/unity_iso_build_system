using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using IsoGame.Building;

namespace IsoGame.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Building Buttons")]
        [SerializeField] private BuildingData[] availableBuildings;

        [Header("Action Overlay")]
        [SerializeField] private Vector2 overlayScreenOffset = new Vector2(0, 40f);
        [SerializeField] private float worldCanvasScale = 0.01f;
        [SerializeField] private float overlayWorldOffsetY = 0f;
        [Header("Action Overlay Settings")]
        [SerializeField] private float overlaySpacing = 8f;
        [SerializeField] private Button confirmButtonPrefab;
        [SerializeField] private Button cancelButtonPrefab;
        private RectTransform overlayRoot;
        private Button confirmButton;
        private Button cancelButton;
        private System.Action confirmAction;
        private System.Action cancelAction;
        private Canvas overlayCanvas;
        private bool overlayVisible;

        

        private void Awake()
        {
            Instance = this;
        }

        public static UIManager Ensure()
        {
            if (Instance != null) return Instance;
            var found = Object.FindObjectOfType<UIManager>();
            if (found != null)
            {
                Instance = found;
                return Instance;
            }
            var go = new GameObject("UIManager");
            Instance = go.AddComponent<UIManager>();
            return Instance;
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

        public void ShowActionOverlay(Vector3 worldPos, System.Action onConfirm, System.Action onCancel)
        {
            EnsureOverlay();
            confirmAction = onConfirm;
            cancelAction = onCancel;
            confirmButton.onClick.RemoveAllListeners();
            cancelButton.onClick.RemoveAllListeners();
            confirmButton.onClick.AddListener(() => { confirmAction?.Invoke(); });
            cancelButton.onClick.AddListener(() => { cancelAction?.Invoke(); });
            overlayVisible = true;
            UpdateActionOverlay(worldPos);
        }

        public void UpdateActionOverlay(Vector3 worldPos)
        {
            if (!overlayVisible || overlayRoot == null) return;
            var cam = Camera.main;
            if (cam == null) cam = Camera.main;
            if (cam == null) return;
            overlayCanvas.worldCamera = cam;
            float unitsPerPixel = 2f * cam.orthographicSize / Screen.height;
            float canvasScale = (worldCanvasScale > 0 ? worldCanvasScale : unitsPerPixel);
            overlayCanvas.transform.localScale = Vector3.one * canvasScale;
            Vector3 worldOffset = new Vector3(overlayScreenOffset.x * unitsPerPixel, overlayScreenOffset.y * unitsPerPixel + overlayWorldOffsetY, 0f);
            overlayCanvas.transform.position = worldPos + worldOffset;
            overlayRoot.localPosition = Vector3.zero;
            overlayRoot.gameObject.SetActive(true);
        }

        public void HideActionOverlay()
        {
            overlayVisible = false;
            if (overlayRoot != null) overlayRoot.gameObject.SetActive(false);
            confirmAction = null;
            cancelAction = null;
        }

        private void EnsureOverlay()
        {
            if (overlayRoot != null) return;
            GameObject canvasGO = new GameObject("ActionOverlayCanvas");
            overlayCanvas = canvasGO.AddComponent<Canvas>();
            overlayCanvas.renderMode = RenderMode.WorldSpace;
            overlayCanvas.worldCamera = Camera.main;
            overlayCanvas.overrideSorting = true;
            overlayCanvas.sortingOrder = 1000;
            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();
            var cam2 = overlayCanvas.worldCamera != null ? overlayCanvas.worldCamera : Camera.main;
            float uppInit = (cam2 != null) ? (2f * cam2.orthographicSize / Screen.height) : worldCanvasScale;
            canvasGO.transform.localScale = Vector3.one * (worldCanvasScale > 0 ? worldCanvasScale : (uppInit > 0 ? uppInit : 0.01f));

            if (EventSystem.current == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }

            GameObject panelGO = new GameObject("ActionOverlayPanel");
            panelGO.transform.SetParent(canvasGO.transform, false);
            overlayRoot = panelGO.AddComponent<RectTransform>();
            var layout = panelGO.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = overlaySpacing;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            overlayRoot.localPosition = Vector3.zero;

            if (confirmButtonPrefab != null)
                confirmButton = Instantiate(confirmButtonPrefab, overlayRoot);
            else
                confirmButton = CreateFallbackButton(overlayRoot, "Confirm");

            if (cancelButtonPrefab != null)
                cancelButton = Instantiate(cancelButtonPrefab, overlayRoot);
            else
                cancelButton = CreateFallbackButton(overlayRoot, "Cancel");

            overlayRoot.sizeDelta = new Vector2(160, 40);
            overlayRoot.gameObject.SetActive(false);
        }

        private Button CreateFallbackButton(RectTransform parent, string label)
        {
            GameObject btnGO = new GameObject(label + "Button");
            btnGO.transform.SetParent(parent, false);
            var img = btnGO.AddComponent<Image>();
            img.color = Color.white;
            var rt = btnGO.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(72, 32);
            var btn = btnGO.AddComponent<Button>();

            GameObject txtGO = new GameObject("Text");
            txtGO.transform.SetParent(btnGO.transform, false);
            var txt = txtGO.AddComponent<Text>();
            txt.text = label;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.black;
            txt.fontSize = 14;
            var trt = txtGO.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            return btn;
        }
    }
}
