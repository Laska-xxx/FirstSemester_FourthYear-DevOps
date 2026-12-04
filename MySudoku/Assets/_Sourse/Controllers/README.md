# Controllers — MVP схлопнут в Controller (см. обсуждение архитектуры)

Namespace `Sudoku.Controllers.*`. Каждый UI-экран/панель — один
MonoBehaviour-Controller: сам хранит ссылки на кнопки/тексты, сам
подписывает кнопки на приватные методы через `AddListener` в `Awake()`,
получает сервисы через `[Inject] private void Init(...)`.

Единственное исключение — `GameController`: он НЕ MonoBehaviour (нет
собственных полей под инспектор, только оркестрирует уже существующие
BoardView/HudView/NumberPadView), поэтому получает зависимости обычным
конструктором, как GameSessionController.

## Состав

| Файл | Тип | Назначение |
|---|---|---|
| `IScreen.cs`, `IScreenService.cs`, `ScreenService.cs` | инфраструктура | навигация между экранами, ЛЕНИВЫЙ резолв (см. комментарий в ScreenService — иначе циклическая зависимость) |
| `ScreenControllerBase.cs` | база | общий fade через CanvasGroup для статичных экранов |
| `MainMenuController.cs` | экран | Продолжить/Новая игра/Спец. режим; не анимируется при старте — уже открыт |
| `NavigationBarController.cs` | всегда на экране | нижняя навигация (Меню/Статистика/Настройки), НЕ экран |
| `DifficultySelectController.cs` | оверлей поверх меню | НЕ экран — панель, закрывается кликом по фону за ней |
| `StatisticsController.cs`, `SettingsController.cs`, `TutorialController.cs` | экраны | — |
| `GameController.cs` | оркестратор (не MonoBehaviour) | весь игровой экран целиком |
| `PurchaseOfferController.cs` | оверлей | покупка доп. жизни/подсказки, одна панель на оба сценария |
| `GameOverPanelController.cs` | оверлей | рестарт того же пазла / выход в меню |
| `VictoryPanelController.cs` | оверлей | счёт+время, рестарт открывает выбор сложности / выход в меню |
| `BackgroundThemeApplier.cs` | утилита | красит общий задник игры по теме |
