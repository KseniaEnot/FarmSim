// class to hold data for a farm tile, including seed information and growth state
public class TileFarmData
{
    private SO_Seed _seed;
    private int _seedState;

    public bool IsWater { get; private set; }
    public bool IsPlow { get; private set; }
    public int SeedState => _seedState;
    public SO_Seed Seed => _seed;


    public TileFarmData()
    {
        IsWater = false;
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
        if (IsPlow || _seed != null)
            return false;

        IsPlow = true;
        return true;
    }

    public bool TryPlant(SO_Seed seed)
    {
        if (seed == null || !seed.HasValidGrowthStages)
            return false;

        if (!IsPlow || _seed != null)
            return false;

        _seed = seed;
        _seedState = 0;

        return true;
    }

    public bool TryWater()
    {
        if (IsWater)
            return false;

        IsWater = true;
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
        if (!IsWater)
            return false;

        Grow();
        IsWater = false;
        return true;
    }
}
