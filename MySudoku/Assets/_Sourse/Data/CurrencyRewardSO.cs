using UnityEngine;
using Core.Board;

namespace Data
{
    /// <summary>
    /// Награда спец. валютой за победу — фиксированная сумма по размеру
    /// поля, не зависит от очков (см. правку: 1 за обычный режим,
    /// 3 за 16x16, 5 за 25x25).
    /// </summary>
    [CreateAssetMenu(fileName = "CurrencyReward", menuName = "Sudoku/CurrencyReward")]
    public class CurrencyRewardSO : ScriptableObject
    {
        [field: SerializeField] public int ClassicReward { get; private set; } = 1;
        [field: SerializeField] public int Grid16Reward { get; private set; } = 3;
        [field: SerializeField] public int Grid25Reward { get; private set; } = 5;

        public int GetReward(BoardSize size) => size switch
        {
            BoardSize.Nine => ClassicReward,
            BoardSize.Sixteen => Grid16Reward,
            BoardSize.TwentyFive => Grid25Reward,
            _ => ClassicReward
        };
    }
}
