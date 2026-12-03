using UnityEngine;
using Screen = UnityEngine.Device.Screen;

namespace SafeArea
{
    [RequireComponent(typeof(RectTransform))]
    [DisallowMultipleComponent]
    public class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform _panel;
        private Rect _safeArea;
        private Vector2Int _screenSize;

        private void OnEnable()
        {
            _panel = GetComponent<RectTransform>();
            _screenSize = default;
            ApplySafeArea();
        }

        private void Start()
        {
            Debug.Log($"Screen.safeArea = {Screen.safeArea}", this);
        }

        private void Update()
        {
            ApplySafeArea();
        }

        private void ApplySafeArea()
        {
            var screenSize = new Vector2Int(Screen.width, Screen.height);
            Rect safeArea = Screen.safeArea;

            if (screenSize.x <= 0 || screenSize.y <= 0 || safeArea.width <= 0 || safeArea.height <= 0)
                return;

            if (screenSize == _screenSize && safeArea == _safeArea)
                return;

            _screenSize = screenSize;
            _safeArea = safeArea;

            _panel.anchorMin = new Vector2(safeArea.xMin / screenSize.x, safeArea.yMin / screenSize.y);
            _panel.anchorMax = new Vector2(safeArea.xMax / screenSize.x, safeArea.yMax / screenSize.y);
            _panel.offsetMin = Vector2.zero;
            _panel.offsetMax = Vector2.zero;
        }
    }
}
