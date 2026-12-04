# Services — слой, связывающий Core с Unity/Zenject

Namespace `Sudoku.Services.*`. Здесь сервисы уже могут использовать
`UnityEngine` (Time, Mathf) и `Zenject` (SignalBus, IInitializable,
ITickable) — в отличие от `Core`, который остаётся чистым C#.

## Состав

| Файл | Назначение |
|---|---|
| `TimerService.cs` | Таймер партии, тикает только пока активен `PlayingState` |
| `CurrencyService.cs` | Спец. валюта, отдельный бинарный файл `currency.bin` |
| `HealthService.cs` | 3 HP, расход при ошибке, доп. жизнь за валюту, режим бога |
| `ScoreService.cs` | Начисление очков (комбо/скорость/прогресс), подписан на `MistakeMadeSignal` |
| `UndoService.cs` | Обёртка над `Core.Commands` — история на 10 действий |
| `NotesService.cs` | Режим заметок + очистка заметок у соседей при заполнении клетки |
| `HintService.cs` | 1 бесплатная подсказка, дальше — за валюту |
| `SaveService.cs` | Обёртка над `Core.Save.BinarySerializer` для `save.bin` |
| `StatsRepository.cs` | Обёртка над `BinarySerializer` для `stats.bin`, с разбивкой по обычному/особому режиму |
| `LocalizationService.cs` | RU/EN, событие `LanguageChanged` для UI |
| `GameSessionController.cs` | Реализует `IGameStateHost`, связывает всё остальное через `SignalBus` |

Дополнительно в этой поставке (не входили в исходный список файлов ТЗ, но
требуются для компиляции):
- `Signals/GameSignals.cs` — объявления всех сигналов, на которые ссылаются
  сервисы (`CellFilledSignal`, `MistakeMadeSignal`, `HealthDepletedSignal`,
  `ComboChangedSignal`, `ScoreChangedSignal`, `BoardCompletedSignal`,
  `HintUsedSignal`).
- **Патч `Core/States/PlayingState.cs` и `Core/States/PausedState.cs`** —
  убраны взаимные ссылки состояний друг на друга (циклическая зависимость
  при создании через `new`). Теперь переходы Playing → Paused → Playing
  инициирует сам `GameSessionController` через публичные методы
  `Pause()`/`Resume()`, вызывая `IGameStateHost.TransitionTo` напрямую —
  это и есть основной сценарий использования State в MVP-презентерах
  (кнопка паузы просто дёргает `GameSessionController.Pause()`).
  **Замените эти два файла в ранее скачанном `Core_Scripts.zip`.**

## Что нужно из Data/Installers, чтобы всё это заработало (не входит в эту поставку)

- `GameSceneInstaller`/`ProjectInstaller` — регистрация всех интерфейсов
  (`IScoreService → ScoreService` и т.д.), `Container.DeclareSignal<T>()`
  для каждого сигнала из `GameSignals.cs`.
- Пути к бинарным файлам передаются в конструкторы через `[Inject]`-фабрики
  или напрямую строкой при биндинге:
  ```csharp
  Container.Bind<string>().WithId("SaveFilePath")
      .FromInstance(Path.Combine(Application.persistentDataPath, "save.bin"));
  Container.Bind<ISaveService>().To<SaveService>().AsSingle()
      .WithArguments(Path.Combine(Application.persistentDataPath, "save.bin"));
  // аналогично для stats.bin и currency.bin
  ```
- `IReadOnlyDictionary<DifficultyLevel, DifficultySettings>` для
  `Classic9x9Strategy` — конвертируется из `ScriptableObject DifficultyConfig`
  (см. ТЗ, раздел 4.4) на этапе биндинга.
- `IPuzzleBankProvider` — реализация, читающая `PuzzleBankAsset`
  (ScriptableObject/StreamingAssets), нужна для `Grid16x16Strategy` и
  `Grid25x25Strategy`.
- `ILocalizationProvider` — реализация поверх `LocalizationTable`
  (ScriptableObject) для `LocalizationService`.

## Поток вызовов (кто кого вызывает)

```
DifficultySelectPresenter
    → GameSessionController.StartNewGameAsync(size, difficulty, isExtraMode, godMode)
        → IBoardGeneratorFactory.Get(size).GenerateAsync(...)   [Core]
        → UndoService/ScoreService/HealthService/TimerService/HintService .Reset()
        → StatsRepository.RegisterGameStarted(...)
        → SetState(PlayingState)

GameController (по нажатию клетки + подтверждению)
    → GameSessionController.TryFillCell(row, col, value)
        → FillCellCommand → UndoService.Execute(...)            [Core]
        → correct? ScoreService.RegisterCorrectFill : HealthService.RegisterMistake
        → SignalBus.Fire(CellFilledSignal)
        → HudPresenter/CellView реагируют на сигнал, проигрывают DoTween

GameSessionController.Tick()  [Zenject ITickable, каждый кадр]
    → currentState.Tick(deltaTime)
        → PlayingState: ElapsedSeconds += dt; проверка Health/IsBoardSolved
        → при необходимости host.TransitionTo(GameOverState / WonState)
            → GameSessionController.HandleWon()/HandleGameOver()
                → StatsRepository.RegisterGameCompleted(...) (если не GodMode)
                → CurrencyService.Add(...) (если не GodMode)
                → SaveService.ClearSave()
                → SignalBus.Fire(BoardCompletedSignal)
```
