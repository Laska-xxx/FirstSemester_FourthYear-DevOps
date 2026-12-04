using UnityEngine;
using UnityEngine.UI;
using Zenject;

using Controllers;

namespace Presentation.Views
{
    /// <summary>
    /// Тонкий адаптер для кнопки паузы на HudView. GameController не
    /// подписывается на неё сам (в отличие от NumberPadView), так как
    /// пауза концептуально не часть ввода судоку — вешается отдельно.
    /// Повесить этот компонент на GameObject с кнопкой паузы на HUD,
    /// назначить в инспекторе саму Button.
    /// </summary>
    public class PauseButtonBinder : MonoBehaviour
    {
        [SerializeField] private Button _pauseButton;

        private GameController _gameController;

        [Inject] private void Init(GameController gameController) => _gameController = gameController;

        private void Awake() => _pauseButton.onClick.AddListener(() => _gameController.RequestPause());
    }
}
