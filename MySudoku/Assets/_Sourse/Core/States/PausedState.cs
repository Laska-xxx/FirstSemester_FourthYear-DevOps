namespace Core.States
{
    /// <summary>
    /// Не хранит ссылку на PlayingState — выход из паузы инициирует
    /// GameSessionController через публичный метод Resume().
    /// </summary>
    public class PausedState : IGameState
    {
        public void Enter() { }
        public void Exit() { }

        // Таймер не тикает на паузе — Tick намеренно ничего не делает.
        public void Tick(float deltaTime) { }
    }
}
