using FixedIncomeManager.Models;
using FixedIncomeManager.Persistence;
using RateRequester;
using Serilog;
using Holidays = System.Collections.Generic.List<System.DateTime>;

namespace FixedIncomeManager;

public class PortfolioManager
{
    private static PortfolioManager? _instance = null;
    public static PortfolioManager Instance =>
        _instance ?? throw new InvalidOperationException("Initialize() is required");
    public static PortfolioManager Initialize(string connectionString)
    {
        if(_instance is not null)
        {
            throw new InvalidOperationException("Initialize() cannot to be called twice");
        }
        AppDbContext.ConnectionString = connectionString; // The complexity of .NET dependency injection (DI) makes no sense in this tiny project.
        _instance = new PortfolioManager(string.Empty);
        return _instance;
    }
    private PortfolioManager(string logConfig)
    {
        InitLog();
        using (var sqlite = new AppDbContext())
        {
            sqlite.Database.EnsureCreated(); //TODO use Migrate instead
        }
        TryUpdatePortfolio();
    }
    public List<AssetModel> GetAssets()
    {
        using var sqlite = new AppDbContext();
        return sqlite.Assets.ToList();
    }
    public Dictionary<Models.Index, RateModel> GetRates()
    {
        var rates = GetRatesFromDatabase();
        if (rates.Select(item => item.Value.Rate == 0).Any())
        {
            rates = GetCurrentRatesFromService();
        }
        return rates;
    }
    private Holidays GetHolidays()
    {
        using var sqlite = new AppDbContext();
        return sqlite.Holydays.Select(item => item.Date).ToList();
    }
    internal string FillDatabase(List<AssetModel> fromCSV, List<Holiday> holidays)
    {
        using var sqlite = new AppDbContext();
        string errorMessage = string.Empty;
        try
        {
            sqlite.Database.EnsureDeleted();
            sqlite.Database.EnsureCreated();
            sqlite.Holydays.AddRange(holidays);
            sqlite.Assets.AddRange(fromCSV);
            sqlite.SaveChanges();
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
        }
        return errorMessage;
    }
    public bool Add(
        string name,
        string broker,
        double capital,
        double remuneration,
        double lastBondValue,
        AssetType type,
        AssetIndex index,
        DateTime hiring,
        DateTime expiration)
    {
        return Add(new AssetModel(
                        name,
                        broker,
                        capital,
                        lastBondValue,
                        remuneration,
                        type,
                        index,
                        hiring,
                        expiration));
    }
    private bool Add(AssetModel fixedIncomeData)
    {
        //_fixedIncome.Add(fixedIncomeData);
        return true;
    }
    public PortfolioSummaryData GetSummary()
    {
        PortfolioSummaryData data = new PortfolioSummaryData();
        //foreach (AssetModel item in _fixedIncome)
        //{
        //    data.Capital += item.Capital;
        //    data.CurrentValue += item.CurrentBondValue;
        //    data.ValueAtExpiration += item.BondValueAtExpiration;
        //}
        return data;
    }
    public void Save()
    {
    }
    public bool TryUpdatePortfolio()
    {
        var serviceRates = GetCurrentRatesFromService();
        var databaseRates = GetRatesFromDatabase();
        bool updatePortfolio = IsRateChanged(serviceRates, databaseRates);
        if (updatePortfolio)
        {
            UpdateAssetsProjections(databaseRates);
            UpdateRates(serviceRates);
        }
        return updatePortfolio;
    }
    /// <summary>
    /// Request the current CDI and IPCA12 rates with requesterService.
    /// </summary>
    private Dictionary<Models.Index, RateModel> GetCurrentRatesFromService()
    {
        Dictionary<Models.Index, RateModel> currentRates = new();

        Requester requester = new Requester();
        currentRates[Models.Index.CDI] = new RateModel(Models.Index.CDI, requester.GetCDI().Rate);
        currentRates[Models.Index.IPCA12] = new RateModel(Models.Index.IPCA12, requester.GetIPCA().Rate);
        return currentRates;
    }
    /// <summary>
    /// Get current CDI and IPCA12 rates from database
    /// </summary>
    private Dictionary<Models.Index, RateModel> GetRatesFromDatabase()
    {
        Dictionary<Models.Index, RateModel> rates = new();
        using var sqlite = new AppDbContext();
        rates[Models.Index.CDI] = sqlite.Rates.Where(item => item.Type == Models.Index.CDI).FirstOrDefault()
            ?? new RateModel(Models.Index.CDI);
        rates[Models.Index.IPCA12] = sqlite.Rates.Where(item => item.Type == Models.Index.IPCA12).FirstOrDefault()
            ?? new RateModel(Models.Index.IPCA12);
        return rates;
    }
    private bool IsRateChanged(Dictionary<Models.Index, RateModel> serviceRates,
        Dictionary<Models.Index, RateModel> databaseRates)
    {
        return databaseRates.Any()
            && !(serviceRates[Models.Index.CDI].Equals(databaseRates[Models.Index.CDI])
                && serviceRates[Models.Index.IPCA12].Equals(databaseRates[Models.Index.IPCA12]));
    }
    private void UpdateAssetsProjections(Dictionary<Models.Index, RateModel> rates)
    {
        var holidays = GetHolidays();
        using var sqlite = new AppDbContext();
        foreach (AssetModel item in sqlite.Assets)
        {
            item.UpdateAssetsProjections(
                item.Index == AssetIndex.INFLATION_LINKED
                    ? rates[Models.Index.IPCA12]
                    : rates[Models.Index.CDI],
                holidays);
        }
        sqlite.SaveChanges();
    }
    private void UpdateRates(Dictionary<Models.Index, RateModel> rates)
    {
        using var sqlite = new AppDbContext();
        sqlite.Rates.RemoveRange(sqlite.Rates);
        foreach (var item in rates)
        {
            sqlite.Rates.Add(item.Value);
        }
        sqlite.SaveChanges();
    }

    private void InitLog()
    {
        string? rootPath = Path.GetPathRoot(Environment.SystemDirectory);
        if (string.IsNullOrEmpty(rootPath))
        {
            rootPath = "C:/";
        }
        Log.Logger = new LoggerConfiguration()
            .WriteTo.File(rootPath + "logs/fixed-income-.log", rollingInterval: RollingInterval.Day)
            .CreateLogger();
    }
}
