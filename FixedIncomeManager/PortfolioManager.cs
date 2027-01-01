using FixedIncomeManager.Models;
using FixedIncomeManager.Persistence;
using RateRequester;
using Microsoft.Extensions.Logging;

using Holidays = System.Collections.Generic.List<System.DateTime>;
using Microsoft.EntityFrameworkCore;

namespace FixedIncomeManager;

public class PortfolioManager
{
    private static PortfolioManager? _instance = null;
    private readonly ILoggerFactory _loggerFactory;
    private readonly ILogger<PortfolioManager> _logger;
    public static PortfolioManager Instance =>
        _instance ?? throw new InvalidOperationException("Initialize() is required");
    public static PortfolioManager Initialize(
        ILoggerFactory loggerFactory,
        string connectionString)
    {
        if (_instance is not null)
        {
            throw new InvalidOperationException("Initialize() cannot to be called twice");
        }
        AppDbContext.ConnectionString = connectionString; // The complexity of .NET dependency injection (DI) makes no sense in this tiny project.
        _instance = new PortfolioManager(loggerFactory);
        return _instance;
    }
    private PortfolioManager(ILoggerFactory loggerFactory)
    {
        _loggerFactory = loggerFactory;
        _logger = loggerFactory.CreateLogger<PortfolioManager>();
        using var sqlite = new AppDbContext();
        sqlite.Database.EnsureCreated(); //TODO use Migrate instead
        TryUpdatePortfolio(sqlite);
        sqlite.SaveChanges();
    }
    public List<AssetModel> GetAssets(ulong id = 0)
    {
        using var sqlite = new AppDbContext();
        if (id == 0)
        {
            return sqlite.Assets.ToList();
        }
        return sqlite.Assets.Where(asset => asset.Id == id).ToList();
    }
    public Dictionary<Models.Index, RateModel> GetRates()
    {
        Dictionary<Models.Index, RateModel> rates;
        using (var sqlite = new AppDbContext())
        {
            rates = GetRatesFromDatabase(sqlite);
        }
        if (rates.Select(item => item.Value.Rate == 0).Any())
        {
            rates = GetCurrentRatesFromService();
        }
        return rates;
    }
    public bool InsertAsset(AssetModel asset)
    {
        using var sqlite = new AppDbContext();
        using var transaction = sqlite.Database.BeginTransaction();
        try
        {
            sqlite.Assets.Add(asset);
            sqlite.SaveChangesAsync();
            TryUpdatePortfolio(sqlite, true);
            sqlite.SaveChanges();
            transaction.Commit();
            return true;
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            _logger.LogError(ex.Message);
            return false;
        }
    }
    internal Holidays GetHolidays()
    {
        using var sqlite = new AppDbContext();
        return sqlite.Holydays.Select(item => item.Date).ToList();
    }
    internal string FillDatabase(
        List<AssetModel> fromCSV,
        List<Holiday> holidays,
        Dictionary<Models.Index, RateModel> rates)
    {
        using var sqlite = new AppDbContext();
        string errorMessage = string.Empty;
        try
        {
            sqlite.Database.EnsureDeleted();
            sqlite.Database.EnsureCreated();
            sqlite.Holydays.AddRange(holidays);
            sqlite.Assets.AddRange(fromCSV);
            sqlite.Rates.AddRange(rates.Values);
            sqlite.SaveChanges();
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
        }
        return errorMessage;
    }
    public PortfolioSummaryData GetSummary()
    {
        PortfolioSummaryData data = new();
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
        using var sqlite = new AppDbContext();
        var ok = TryUpdatePortfolio(sqlite);
        sqlite.SaveChanges();
        return ok;
    }
    private bool TryUpdatePortfolio(
        AppDbContext sqlite,
        bool force = false)
    {
        var serviceRates = GetCurrentRatesFromService();
        var databaseRates = GetRatesFromDatabase(sqlite);
        bool updatePortfolio = IsRateChanged(serviceRates, databaseRates);
        if (force || updatePortfolio)
        {
            DateTime referenceDate = force
                ? DateTime.Today
                : DateTime.Today.AddDays(-1);
            UpdateAssetsProjections(sqlite, databaseRates, referenceDate);
            UpdateRates(sqlite, serviceRates);
        }
        return updatePortfolio;
    }
    /// <summary>
    /// Request the current CDI and IPCA12 rates with requesterService.
    /// </summary>
    private Dictionary<Models.Index, RateModel> GetCurrentRatesFromService()
    {
        Dictionary<Models.Index, RateModel> currentRates = [];

        Requester requester = new(_loggerFactory.CreateLogger<Requester>());
        currentRates[Models.Index.CDI] = new RateModel(Models.Index.CDI, requester.GetCDI()?.Rate ?? 0);
        currentRates[Models.Index.IPCA12] = new RateModel(Models.Index.IPCA12, requester.GetIPCA()?.Rate ?? 0);
        return currentRates;
    }
    /// <summary>
    /// Get current CDI and IPCA12 rates from database
    /// </summary>
    private Dictionary<Models.Index, RateModel> GetRatesFromDatabase(
        AppDbContext sqlite)
    {
        Dictionary<Models.Index, RateModel> rates = new()
        {
            [Models.Index.CDI] = sqlite.Rates.Where(item => item.Type == Models.Index.CDI).FirstOrDefault()
            ?? new RateModel(Models.Index.CDI),
            [Models.Index.IPCA12] = sqlite.Rates.Where(item => item.Type == Models.Index.IPCA12).FirstOrDefault()
            ?? new RateModel(Models.Index.IPCA12)
        };
        return rates;
    }
    private bool IsRateChanged(Dictionary<Models.Index, RateModel> serviceRates,
        Dictionary<Models.Index, RateModel> databaseRates)
    {
        return databaseRates.Any()
            && !(serviceRates[Models.Index.CDI].Equals(databaseRates[Models.Index.CDI])
                && serviceRates[Models.Index.IPCA12].Equals(databaseRates[Models.Index.IPCA12]));
    }
    private void UpdateAssetsProjections(
        AppDbContext sqlite,
        Dictionary<Models.Index, RateModel> rates,
        DateTime referenceDate)
    {
        var holidays = sqlite.Holydays.Select(item => item.Date).ToList();
        UpdateAssetsProjections(
            rates,
            referenceDate,
            sqlite.Assets,
            holidays);
    }
    private void UpdateAssetsProjections(
        Dictionary<Models.Index, RateModel> rates,
        DateTime referenceDate,
        DbSet<AssetModel> assets,
        List<DateTime> holidays)
    {
        foreach (AssetModel item in assets)
        {
            item.UpdateAssetsProjections(
                item.Index == AssetIndex.INFLATION_LINKED
                    ? rates[Models.Index.IPCA12]
                    : rates[Models.Index.CDI],
                referenceDate,
                holidays);
        }
    }
    private void UpdateRates(
        AppDbContext sqlite,
        Dictionary<Models.Index, RateModel> rates)
    {
        sqlite.Rates.RemoveRange(sqlite.Rates);
        foreach (var item in rates)
        {
            sqlite.Rates.Add(item.Value);
        }
    }
}
