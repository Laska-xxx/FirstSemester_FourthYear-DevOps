using Data;

namespace Signals
{
    /// <summary>
    /// Signals (Observer) — объявляются в Zenject-инсталлере через
    /// Container.DeclareSignal&lt;T&gt;(). Структуры, а не классы — не
    /// аллоцируют на куче на каждый Fire. Все сигналы в одном файле по
    /// вашему пожеланию (в других проектах у вас они по одному файлу на
    /// сигнал, разложены по фичам — здесь оставляем компактно).
    /// </summary>
    public struct CellFilledSignal
    {
        public int Row;
        public int Col;
        public int Value;
        public bool IsCorrect;
    }

    public struct MistakeMadeSignal
    {
        public int RemainingHealth;
    }

    public struct HealthDepletedSignal { }

    public struct ComboChangedSignal
    {
        public int ComboCount;
    }

    public struct ScoreChangedSignal
    {
        public int NewScore;
        public int Delta;
    }

    public struct GameStartedSignal { }

    public struct BoardCompletedSignal
    {
        public int FinalScore;
        public int CoinsAwarded;
    }

    public struct HintUsedSignal
    {
        public bool WasFree;
    }

    public struct HintPurchaseOfferedSignal { }

    public struct ExtraLifePurchasedSignal
    {
        public int Amount;
    }

    public struct AnalyticsTestErrorRequestedSignal { }

    public struct ReturnedToMainMenuSignal { }

    /// <summary>
    /// Настоящий game over — здоровье кончилось И игрок отказался/не смог
    /// купить доп. жизнь (см. GameSessionController.ConfirmGameOver()).
    /// Кидается уже ПОСЛЕ решения по панели покупки, не сразу на 0 HP.
    /// </summary>
    public struct GameOverSignal { }

    /// <summary>Тема сменилась — CellView/BoardView/кнопки перекрашиваются без пересоздания.</summary>
    public struct ThemeChangedSignal
    {
        public ColorThemeSO Theme;
    }
}
