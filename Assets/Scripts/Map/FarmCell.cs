using FarmSim.Inventory;

namespace FarmSim.Farming
{
    // class to hold data for a farm tile, including seed information and growth state
    public class FarmCell
    {
        private SeedDefinition _seed;
        private int _seedState;

        public bool IsWatered { get; private set; }
        public bool IsPlowed { get; private set; }
        public int SeedState => _seedState;
        public SeedDefinition Seed => _seed;


        public FarmCell()
        {
            IsWatered = false;
            _seedState = -1;
            _seed = null;
        }

        public void BreakSeed()
        {
            _seed = null;
            _seedState = -1;
        }

        public bool TryPlow()
        {
            if (IsPlowed || _seed != null)
                return false;

            IsPlowed = true;
            return true;
        }

        public bool TryPlant(SeedDefinition seed)
        {
            if (seed == null || !seed.HasValidGrowthStages)
                return false;

            if (!IsPlowed || _seed != null)
                return false;

            _seed = seed;
            _seedState = 0;

            return true;
        }

        public bool TryWater()
        {
            if (IsWatered)
                return false;

            IsWatered = true;
            return true;
        }

        public void Grow()
        {
            if (_seed != null && _seedState < _seed.GrowthStateCount - 1)
            {
                _seedState++;
            }
        }

        public bool EndDay()
        {
            if (!IsWatered)
                return false;

            Grow();
            IsWatered = false;
            return true;
        }
    }
}
