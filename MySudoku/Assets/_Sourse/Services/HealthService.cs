using Zenject;
using Signals;

namespace Services
{
    public interface IHealthService
    {
        int CurrentHealth { get; }
        bool ChillModeActive { get; set; }

        void Reset(int startingHealth = 3);
        void SetHealth(int health);
        void RegisterMistake();
        bool TryReviveWithCurrency();
    }

    /// <summary>
    /// В начале партии 3 HP (см. ГДД). При ChillModeActive = true ошибки не
    /// расходуют здоровье вообще — чилл-режим даёт бесконечные жизни, но
    /// такие партии не попадают в статистику (это решает StatsRepository /
    /// GameSessionController, не сам HealthService).
    /// </summary>
    public class HealthService : IHealthService
    {
        private const int StartingHealth = 3;
        private const int ReviveCost = 50; // цена доп. жизни в спец. валюте

        private readonly SignalBus _signalBus;
        private readonly ICurrencyService _currency;

        private int _health;

        public int CurrentHealth => _health;
        public bool ChillModeActive { get; set; }

        public HealthService(SignalBus signalBus, ICurrencyService currency)
        {
            _signalBus = signalBus;
            _currency = currency;
        }

        public void Reset(int startingHealth = StartingHealth) => _health = startingHealth;

        public void SetHealth(int health) => _health = health;

        public void RegisterMistake()
        {
            if (ChillModeActive) return; // бесконечные жизни в чилл-режиме
            if (_health <= 0) return;

            _health--;
            _signalBus.Fire(new MistakeMadeSignal { RemainingHealth = _health });

            if (_health <= 0)
                _signalBus.Fire(new HealthDepletedSignal());
        }

        public bool TryReviveWithCurrency()
        {
            if (_health > 0) return true;
            if (!_currency.TrySpend(ReviveCost)) return false;

            _health = 1;
            _signalBus.Fire(new ExtraLifePurchasedSignal { Amount = ReviveCost });
            return true;
        }
    }
}
