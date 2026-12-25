namespace FixedIncomeManager.Models;
public enum Index
{
    CDI,
    IPCA12
}
public class RateModel
{
    /// <summary>
    /// Used with DbEntities
    /// </summary>
    public ulong Id { get; set; }
    public double Rate { get; private set; } = 1d;
    public Index Type { get; private set; }
    /// <summary>
    /// It changes when the remuneration tax change.
    /// </summary>
    public DateTime LastUpdate { get; set; }
    public RateModel(Index type, double rate = default)
    {
        Type = type;
        Rate = rate;
        LastUpdate = DateTime.Now.Date;
    }
    public override bool Equals(object? obj)
    {
        var other = obj as RateModel;
        if (other == null)
        {
            return false;
        }
        return Rate == other.Rate
            && Type == other.Type;
    }
    public override int GetHashCode()
    {
        return base.GetHashCode();
    }
}
