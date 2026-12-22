namespace FixedIncomeManager.Models;

public class PortfolioSummaryData
{
    public double Capital { get; internal set; }

    public double CurrentValue { get; internal set; }

    public double ValueAtExpiration { get; internal set; }
}
