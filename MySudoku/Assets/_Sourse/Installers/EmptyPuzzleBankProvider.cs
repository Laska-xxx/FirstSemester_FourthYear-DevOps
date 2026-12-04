using System.Collections.Generic;
using Core.Board;
using Core.Generation.PuzzleBank;

namespace Installers
{
    /// <summary>
    /// Временная заглушка для IPuzzleBankProvider — позволяет проекту
    /// скомпилироваться и классику 9x9 работать сразу, не дожидаясь
    /// заполнения реального банка пазлов для 16x16/25x25. Пока банк
    /// пустой, выбор "Специального режима" будет выбрасывать исключение
    /// в GenerateAsync — это ожидаемо, замените на реальную реализацию,
    /// читающую PuzzleBankAsset, когда банк будет готов (см. ТЗ, раздел 5).
    /// </summary>
    public class EmptyPuzzleBankProvider : IPuzzleBankProvider
    {
        public IReadOnlyList<PuzzleBankEntry> GetEntries(BoardSize size, DifficultyLevel difficulty) =>
            new List<PuzzleBankEntry>();
    }
}
