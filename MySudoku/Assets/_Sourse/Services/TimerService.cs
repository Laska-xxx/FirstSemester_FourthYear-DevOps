namespace Services
{
    public interface ITimerService
    {
        float ElapsedSeconds { get; }
        void Tick(float deltaTime);
        void Reset(float startingSeconds = 0f);
        void SetElapsed(float seconds);
    }

    /// <summary>
    /// Тикает только пока активен PlayingState — GameSessionController
    /// вызывает Tick из своего ITickable.Tick(), который в свою очередь
    /// делегирует в текущее IGameState.Tick(), а PlayingState прибавляет
    /// время через IGameStateHost.ElapsedSeconds (проксируется сюда же).
    /// </summary>
    public class TimerService : ITimerService
    {
        public float ElapsedSeconds { get; private set; }

        public void Tick(float deltaTime) => ElapsedSeconds += deltaTime;

        public void Reset(float startingSeconds = 0f) => ElapsedSeconds = startingSeconds;

        public void SetElapsed(float seconds) => ElapsedSeconds = seconds;
    }
}
