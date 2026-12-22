using System;
using UnityEngine;
using Zenject;

namespace FarmSim
{
    public sealed class GameClock : ITickable
    {
        private readonly float _secondsPerDay;
        private float _elapsed;

        public int Day { get; private set; } = 1;
        public float DayProgress => _elapsed / _secondsPerDay;
        public event Action<int> DayStarted;

        public GameClock(float secondsPerDay)
        {
            if (secondsPerDay <= 0 || float.IsNaN(secondsPerDay) || float.IsInfinity(secondsPerDay))
                throw new ArgumentOutOfRangeException(nameof(secondsPerDay));

            _secondsPerDay = secondsPerDay;
        }

        public void Tick() => AdvanceTime(Time.deltaTime);

        public void AdvanceTime(float seconds)
        {
            if (seconds < 0 || float.IsNaN(seconds) || float.IsInfinity(seconds))
                throw new ArgumentOutOfRangeException(nameof(seconds));

            _elapsed += seconds;
            while (_elapsed >= _secondsPerDay)
            {
                _elapsed -= _secondsPerDay;
                Day++;
                DayStarted?.Invoke(Day);
            }
        }
    }
}
