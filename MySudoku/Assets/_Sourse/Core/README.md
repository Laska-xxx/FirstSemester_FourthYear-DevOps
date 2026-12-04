# Core — слой, независимый от UnityEngine

Это чистый C#-код (namespace `Sudoku.Core.*`), реализующий доменную логику
судоку по ТЗ: модель доски, генерацию (Job System для 9×9, банк заготовок
для 16×16/25×25), Undo-команды, состояния партии и бинарные сохранения.

## Как подключить в проект

1. Скопируйте папку `Core` в `Assets/Core` вашего Unity-проекта.
2. Создайте отдельный **Assembly Definition** (`Core.asmdef`) для этой папки,
   чтобы гарантировать отсутствие зависимостей от `UnityEngine` (кроме
   пакетов Job System, перечисленных ниже) — это требование чеклиста ТЗ
   (раздел 13).

## Необходимые пакеты (Package Manager)

| Пакет | Назначение |
|---|---|
| `com.unity.collections` | `NativeArray`, `NativeList` для Job System |
| `com.unity.burst` | `[BurstCompile]` — ускорение генерации/солвера |
| `com.unity.jobs` (Entities/Jobs core) | `IJob`, `JobHandle` |
| `com.cysharp.unitask` (UniTask, устанавливается через OpenUPM или git-URL) | `UniTask` для асинхронной генерации без блокировки главного потока |

Если не хотите подключать UniTask — замените `UniTask`/`UniTask.WaitUntil`
в `Classic9x9Strategy`, `Grid16x16Strategy`, `Grid25x25Strategy` на
`System.Threading.Tasks.Task` и ручной polling через `Task.Yield()`;
интерфейс `IBoardGenerationStrategy` при этом придётся поменять на
`Task<BoardModel>`.

## Что НЕ входит в этот пакет файлов (реализуется в Services/Data/Installers)

- `DifficultyConfig` (ScriptableObject) — конвертируется в
  `IReadOnlyDictionary<DifficultyLevel, DifficultySettings>` и передаётся в
  `Classic9x9Strategy` через Zenject.
- `IPuzzleBankProvider` — реализация, читающая `PuzzleBankAsset`
  (ScriptableObject/StreamingAssets) и отдающая `PuzzleBankEntry` по
  размеру/сложности.
- `IGameStateHost` — реализуется `GameSessionController` в слое Services.
- Пути к файлам сохранений (`Application.persistentDataPath/...`) —
  передаются в `BinarySerializer.SaveGame/LoadGame/SaveStats/LoadStats`
  снаружи, из `SaveService`.
- `IHintService`, использующий `SudokuSolverJob` для генерации подсказки
  (job уже готов в `Core/Generation/Jobs`, обвязка — в Services).

## Структура

```
Core/
├── Board/            — BoardModel, CellModel, BoardValidation, енумы
├── Generation/        — Strategy + Factory, Job System, банк 16x16/25x25
│   ├── Strategies/
│   ├── Jobs/
│   └── PuzzleBank/
├── Commands/          — Command pattern (Undo, лимит 10 действий)
├── States/             — State pattern (Playing/Paused/GameOver/Won)
└── Save/               — бинарная сериализация (save.bin / stats.bin)
```

## Юнит-тесты (рекомендация из чеклиста ТЗ)

Так как весь этот код — чистый C#, его можно тестировать через Unity Test
Runner (Edit Mode) без запуска сцены:
- `Classic9x9Strategy.GenerateAsync` — сгенерированная доска всегда
  валидна (`BoardValidation.IsPlacementValid` для каждой заполненной
  клетки) и имеет единственное решение.
- `PuzzleTransformer.Randomize` — после любой комбинации преобразований
  результат остаётся валидным судоку с тем же количеством пустых клеток.
- `UndoService`/команды — Execute→Undo возвращает доску в исходное
  состояние; история не превышает 10 записей.
- `BinarySerializer` — `SaveGame`→`LoadGame` даёт идентичные данные;
  повреждённый файл (испорченный CRC) не крашит `LoadGame`, а возвращает
  `null`.
