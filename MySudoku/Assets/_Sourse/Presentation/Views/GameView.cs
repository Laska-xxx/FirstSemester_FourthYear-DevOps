using UnityEngine;

namespace Presentation.Views
{
    /// <summary>
    /// Корневая обёртка GameplayCanvas (Board + Hud + NumberPad). Не
    /// входит в исходный список файлов ТЗ дословно, но нужна как единая
    /// точка Show()/Hide() для всего игрового экрана — сам он не участвует
    /// в ShowExclusive() между экранами StaticUICanvas, так как находится
    /// на отдельном Canvas (см. ТЗ, раздел 2).
    /// </summary>
    public class GameView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _canvasGroup;

        public void Show()
        {
            gameObject.SetActive(true);
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;
        }

        public void Hide()
        {
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
            gameObject.SetActive(false);
        }
    }
}
