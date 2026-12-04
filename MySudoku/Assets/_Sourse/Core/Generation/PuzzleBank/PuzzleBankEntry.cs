using System;

namespace Core.Generation.PuzzleBank
{
    /// <summary>
    /// Одна заготовка судоку в офлайн-банке (для 16x16 / 25x25). Готовится
    /// заранее Editor-инструментом или консольной утилитой, не на устройстве
    /// игрока (см. ТЗ, раздел 5.1).
    /// </summary>
    [Serializable]
    public struct PuzzleBankEntry
    {
        public int Size;                 // 16 или 25
        public int Difficulty;           // индекс DifficultyLevel
        public byte[] FullSolution;      // N*N, полностью решённая сетка
        public byte[] PuzzleMask;        // N*N, 1 = клетка изначально пуста, 0 = дана

        public static byte[] ApplyMask(byte[] solution, byte[] mask)
        {
            var result = new byte[solution.Length];
            for (int i = 0; i < solution.Length; i++)
                result[i] = mask[i] == 1 ? (byte)0 : solution[i];
            return result;
        }
    }
}
