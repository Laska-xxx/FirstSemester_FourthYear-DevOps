namespace Core.States
{
    /// <summary>
    /// Не хранит ссылку на PausedState — переход в паузу инициирует сам
    /// GameSessionController (как IGameStateHost) через публичный метод
    /// Pause(), а не состояние изнутри себя. Это убирает циклическую
    /// зависимость PlayingState <-> PausedState при их создании.
    /// </summary>
    public class PlayingState : IGameState
    {
        private readonly IGameStateHost _host;
        private readonly IGameState _wonState;

        public PlayingState(IGameStateHost host, IGameState wonState)
        {
            _host = host;
            _wonState = wonState;
        }

        public void Enter() { }
        public void Exit() { }

        /// <summary>
        /// Переход в GameOverState больше НЕ происходит автоматически по
        /// Health &lt;= 0 — игроку сначала предлагается купить доп. жизнь
        /// (см. PurchaseOfferController, подписан на HealthDepletedSignal).
        /// Настоящий game over наступает только по явному вызову
        /// GameSessionController.ConfirmGameOver() — после отказа или
        /// неудачной покупки.
        /// </summary>
        public void Tick(float deltaTime)
        {
            _host.ElapsedSeconds += deltaTime;

            if (_host.IsBoardSolved)
            {
                _host.TransitionTo(_wonState);
            }
        }
    }
}
