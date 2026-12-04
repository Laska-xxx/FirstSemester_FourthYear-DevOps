using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Controllers
{
    /// <summary>
    /// Нижняя навигационная панель — всегда на экране, отдельно от самих
    /// экранов (Главное меню / Статистика / Настройки). Не регистрируется
    /// как IScreen и не участвует в ShowExclusive как объект переключения —
    /// сама переключает экраны через IScreenService.
    /// </summary>
    public class NavigationBarController : MonoBehaviour
    {
        [SerializeField] private Button _mainMenuButton;
        [SerializeField] private Button _statisticsButton;
        [SerializeField] private Button _settingsButton;

        private IScreenService _screenService;

        [Inject] private void Init(IScreenService screenService) => _screenService = screenService;

        private void Awake()
        {
            _mainMenuButton.onClick.AddListener(OnMainMenuClicked);
            _statisticsButton.onClick.AddListener(OnStatisticsClicked);
            _settingsButton.onClick.AddListener(OnSettingsClicked);
        }

        private void OnMainMenuClicked() => _screenService.ShowExclusive<MainMenuController>();

        private void OnStatisticsClicked() => _screenService.ShowExclusive<StatisticsController>();

        private void OnSettingsClicked() => _screenService.ShowExclusive<SettingsController>();
    }
}
