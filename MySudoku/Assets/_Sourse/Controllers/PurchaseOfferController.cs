using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

using Data;
using Services;
using Signals;

namespace Controllers
{
    /// <summary>
    /// Одна панель на оба сценария покупки — доп. жизнь (когда здоровье
    /// кончилось) и доп. подсказка (когда бесплатная уже потрачена).
    /// Отличается только текст и то, что покупается — по сути одна и та
    /// же форма "предложение + Купить/Закрыть", объединять оправдано в
    /// отличие от панелей победы/поражения (см. обсуждение).
    ///
    /// Закрыть без покупки можно всегда. Для варианта "жизнь" отказ или
    /// неудачная покупка ведёт к настоящему game over
    /// (GameSessionController.ConfirmGameOver()). Для "подсказки" отказ
    /// просто закрывает панель — игра продолжается как есть.
    /// </summary>
    public class PurchaseOfferController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private float _fadeDuration = 0.25f;
        [SerializeField] private Image _panelBackground;
        [SerializeField] private TextMeshProUGUI _messageText;
        [SerializeField] private Button _buyButton;
        [SerializeField] private Button _closeButton;

        private enum Kind { ExtraLife, ExtraHint }
        private Kind _currentKind;

        private GameSessionController _session;
        private SignalBus _signalBus;

        [Inject] private void Init(GameSessionController session, IThemeService themeService, SignalBus signalBus)
        {
            _session = session;
            _signalBus = signalBus;
            _panelBackground.color = themeService.Current.PopupPanel;
            _signalBus.Subscribe<HealthDepletedSignal>(OnHealthDepleted);
            _signalBus.Subscribe<ThemeChangedSignal>(OnThemeChanged);
        }

        private void OnThemeChanged(ThemeChangedSignal signal) => _panelBackground.color = signal.Theme.PopupPanel;

        private void Awake()
        {
            // ВАЖНО: GameObject этой панели должен быть АКТИВЕН в
            // иерархии по умолчанию — скрытие только через CanvasGroup.
            _buyButton.onClick.AddListener(OnBuyClicked);
            _closeButton.onClick.AddListener(OnCloseClicked);
            Hide();
        }

        private void OnDestroy()
        {
            if (_signalBus != null)
                _signalBus.Unsubscribe<HealthDepletedSignal>(OnHealthDepleted);
        }

        private void OnHealthDepleted(HealthDepletedSignal signal) => ShowFor(Kind.ExtraLife);

        /// <summary>Вызывается GameController, когда игрок нажал подсказку, а бесплатная уже потрачена.</summary>
        public void RequestHintPurchase()
        {
            ShowFor(Kind.ExtraHint);
            _signalBus.Fire(new HintPurchaseOfferedSignal());
        }

        private void ShowFor(Kind kind)
        {
            _currentKind = kind;
            _messageText.text = kind == Kind.ExtraLife
                ? "Жизни закончились. Купить ещё одну за спец. валюту?"
                : "Бесплатная подсказка уже использована. Купить ещё одну за спец. валюту?";
            Show();
        }

        private void OnBuyClicked()
        {
            bool success = _currentKind == Kind.ExtraLife
                ? _session.TryReviveWithCurrency()
                : _session.UseHint(); // UseHint сам списывает валюту, если бесплатной уже нет

            Hide();

            if (!success && _currentKind == Kind.ExtraLife)
                _session.ConfirmGameOver();
        }

        private void OnCloseClicked()
        {
            Hide();

            if (_currentKind == Kind.ExtraLife)
                _session.ConfirmGameOver();
        }

        private void Show()
        {
            gameObject.SetActive(true);
            DOTween.Kill(this);
            _canvasGroup.alpha = 0f;
            _canvasGroup.DOFade(1f, _fadeDuration)
                .SetUpdate(true)
                .SetId(this)
                .OnStart(() => _canvasGroup.blocksRaycasts = true);
        }

        private void Hide()
        {
            DOTween.Kill(this);
            _canvasGroup.DOFade(0f, _fadeDuration)
                .SetUpdate(true)
                .SetId(this)
                .OnComplete(() =>
                {
                    _canvasGroup.blocksRaycasts = false;
                    gameObject.SetActive(false);
                });
        }
    }
}
