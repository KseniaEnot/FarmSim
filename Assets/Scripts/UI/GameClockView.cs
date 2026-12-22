using UnityEngine;
using Zenject;

namespace FarmSim.UI
{
    public sealed class GameClockView : MonoBehaviour
    {
        [SerializeField] private RectTransform _hand;
        private GameClock _clock;

        [Inject]
        public void Construct(GameClock clock) => _clock = clock;

        private void LateUpdate()
        {
            if (_clock != null && _hand != null)
                _hand.localRotation = Quaternion.Euler(0, 0, -360f * _clock.DayProgress);
        }
    }
}
