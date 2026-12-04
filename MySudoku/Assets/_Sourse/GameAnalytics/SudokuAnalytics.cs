using System;
using GameAnalyticsSDK;
using UnityEngine;
using Zenject;

using Services;
using Signals;

namespace Analytics
{
    public class SudokuAnalytics : IInitializable, IDisposable
    {
        private const string Currency = "Coins";

        private readonly GameSessionController _session;
        private readonly SignalBus _signalBus;

        public SudokuAnalytics(GameSessionController session, SignalBus signalBus)
        {
            _session = session;
            _signalBus = signalBus;
        }

        public void Initialize()
        {
            if (UnityEngine.Object.FindFirstObjectByType<GameAnalytics>() == null)
                new GameObject("GameAnalytics").AddComponent<GameAnalytics>();

            if (!GameAnalytics.Initialized)
                GameAnalytics.Initialize();

            _signalBus.Subscribe<GameStartedSignal>(OnGameStarted);
            _signalBus.Subscribe<BoardCompletedSignal>(OnBoardCompleted);
            _signalBus.Subscribe<GameOverSignal>(OnGameOver);
            _signalBus.Subscribe<HintUsedSignal>(OnHintUsed);
            _signalBus.Subscribe<HintPurchaseOfferedSignal>(OnHintPurchaseOffered);
            _signalBus.Subscribe<ExtraLifePurchasedSignal>(OnExtraLifePurchased);
            _signalBus.Subscribe<AnalyticsTestErrorRequestedSignal>(OnTestErrorRequested);
        }

        public void Dispose()
        {
            _signalBus.TryUnsubscribe<GameStartedSignal>(OnGameStarted);
            _signalBus.TryUnsubscribe<BoardCompletedSignal>(OnBoardCompleted);
            _signalBus.TryUnsubscribe<GameOverSignal>(OnGameOver);
            _signalBus.TryUnsubscribe<HintUsedSignal>(OnHintUsed);
            _signalBus.TryUnsubscribe<HintPurchaseOfferedSignal>(OnHintPurchaseOffered);
            _signalBus.TryUnsubscribe<ExtraLifePurchasedSignal>(OnExtraLifePurchased);
            _signalBus.TryUnsubscribe<AnalyticsTestErrorRequestedSignal>(OnTestErrorRequested);
        }

        private void OnGameStarted() => TrackProgression(GAProgressionStatus.Start);

        private void OnBoardCompleted(BoardCompletedSignal signal)
        {
            TrackProgression(GAProgressionStatus.Complete, signal.FinalScore);

            if (signal.CoinsAwarded > 0)
                GameAnalytics.NewResourceEvent(GAResourceFlowType.Source, Currency, signal.CoinsAwarded,
                    "Reward", "puzzle_win");
        }

        private void OnGameOver() => TrackProgression(GAProgressionStatus.Fail);

        private void OnHintUsed(HintUsedSignal signal)
        {
            if (signal.WasFree)
                GameAnalytics.NewDesignEvent("sudoku:hint:free_used");
        }

        private void OnHintPurchaseOffered() => GameAnalytics.NewDesignEvent("sudoku:hint:offer_opened");

        private void OnExtraLifePurchased(ExtraLifePurchasedSignal signal)
        {
            GameAnalytics.NewResourceEvent(GAResourceFlowType.Sink, Currency, signal.Amount,
                "ExtraLife", "revive");
        }

        private void OnTestErrorRequested() => GameAnalytics.NewErrorEvent(GAErrorSeverity.Warning, "analytics_test");

        private void TrackProgression(GAProgressionStatus status, int? score = null)
        {
            string mode = _session.ChillModeActive ? "chill" : "standard";
            int size = (int)_session.CurrentSize;
            string board = $"{size}x{size}";
            string difficulty = _session.CurrentDifficulty.ToString().ToLowerInvariant();

            if (score.HasValue)
                GameAnalytics.NewProgressionEvent(status, mode, board, difficulty, score.Value);
            else
                GameAnalytics.NewProgressionEvent(status, mode, board, difficulty);
        }
    }
}
