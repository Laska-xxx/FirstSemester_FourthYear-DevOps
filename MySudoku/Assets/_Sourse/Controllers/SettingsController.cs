using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

using Presentation.Views;
using Services;

namespace Controllers
{
    /// <summary>
    /// Настройки: туториал, чилл-режим, смена языка.
    ///
    /// Чилл-режим (было "режим бога" в ГДД) — теперь кнопка, а не тумблер.
    /// Выключен -> текст "Включить чилл режим". По клику всплывает
    /// предупреждение (переиспользуем ConfirmationDialogView) с Да/Нет.
    /// "Нет" просто закрывает панель. "Да" закрывает панель, включает
    /// режим и меняет текст на "Выключить чилл режим". Выключение обратно
    /// происходит без подтверждения — рисков там нет.
    /// </summary>
    public class SettingsController : ScreenControllerBase
    {
        [SerializeField] private Button _tutorialButton;
        [SerializeField] private Button _chillModeButton;
        [SerializeField] private TMP_Text _chillModeButtonText;
        [SerializeField] private Button _languageRussianButton;
        [SerializeField] private Button _languageEnglishButton;

        public bool ChillModeEnabled { get; private set; }

        private ILocalizationService _localization;
        private TutorialController _tutorialController;
        private ChillModeWarningView _chillModeWarning;

        [Inject]
        private void Init(
            ILocalizationService localization,
            TutorialController tutorialController,
            ChillModeWarningView chillModeWarning)
        {
            _localization = localization;
            _tutorialController = tutorialController;
            _chillModeWarning = chillModeWarning;

            UpdateChillModeButtonText();
        }

        private void Awake()
        {
            _tutorialButton.onClick.AddListener(OnTutorialClicked);
            _chillModeButton.onClick.AddListener(OnChillModeClicked);
            _languageRussianButton.onClick.AddListener(() => OnLanguageSelected(GameLanguage.Russian));
            _languageEnglishButton.onClick.AddListener(() => OnLanguageSelected(GameLanguage.English));
        }

        private void OnTutorialClicked() => _tutorialController.Open();

        private void OnChillModeClicked()
        {
            if (ChillModeEnabled)
            {
                // Выключение — сразу, без предупреждения.
                ChillModeEnabled = false;
                UpdateChillModeButtonText();
                return;
            }

            _chillModeWarning.Show(onAccept: () =>
            {
                ChillModeEnabled = true;
                UpdateChillModeButtonText();
            });
        }

        private void UpdateChillModeButtonText() =>
            _chillModeButtonText.text = ChillModeEnabled ? "Выключить чилл режим" : "Включить чилл режим";

        private void OnLanguageSelected(GameLanguage language) => _localization.SetLanguage(language);
    }
}
