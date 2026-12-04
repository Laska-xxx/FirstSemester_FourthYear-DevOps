using System.Collections.Generic;
using Core.Board;

namespace Core.Generation.PuzzleBank
{
    /// <summary>
    /// Источник заготовок для больших полей. Реализация (чтение из
    /// ScriptableObject/StreamingAssets) находится в слое Services —
    /// Core работает только через этот интерфейс.
    /// </summary>
    public interface IPuzzleBankProvider
    {
        IReadOnlyList<PuzzleBankEntry> GetEntries(BoardSize size, DifficultyLevel difficulty);
    }
}
