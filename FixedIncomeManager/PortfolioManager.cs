using FixedIncomeManager.Models;
using FixedIncomeManager.Persistence;
using Serilog;
using RateRequester;

using Holidays = System.Collections.Generic.List<System.DateTime>;

namespace FixedIncomeManager;

public class PortfolioManager
{
    private static readonly Lazy<PortfolioManager> _lazy = new Lazy<PortfolioManager>(() => new PortfolioManager());
    public static PortfolioManager Instance = _lazy.Value;
    private PortfolioManager()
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
        Dictionary<Models.Index, RateModel> rates = new();
        using var sqlite = new AppDbContext();
        foreach (var item in sqlite.Rates.ToList())
        {
            rates[item.Type] = item;
        }
        return rates;
    }
    internal string FillAssets(List<AssetModel> fromCSV)
    {
        using var sqlite = new AppDbContext();
        string errorMessage = string.Empty;
        try
        {
            sqlite.Database.EnsureDeleted();
            sqlite.Database.EnsureCreated();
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
    protected bool TryUpdatePortfolio()
    {
        Holidays holidays = GetHolidays();
        var serviceRates = GetCurrentRatesFromService();
        var databaseRates = GetRatesFromDatabase();
        bool updatePortfolio = IsRateChanged(serviceRates, databaseRates);
        if (updatePortfolio)
        {
            UpdateAssetsProjections(
                databaseRates,
                holidays,
                true);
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
    private void UpdateAssetsProjections(Dictionary<Models.Index, RateModel> rates,
        Holidays holidays, bool setLastUpdateDate = false)
    {
        using var sqlite = new AppDbContext();
        foreach (AssetModel item in sqlite.Assets)
        {
            item.UpdateAssetsProjections(
                item.Index == AssetIndex.INFLATION_LINKED
                    ? rates[Models.Index.IPCA12]
                    : rates[Models.Index.CDI],
                holidays,
                setLastUpdateDate);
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
    protected Holidays GetHolidays(string path = "holidays.csv")
    {
        Holidays holidays = new Holidays(0);
        try
        {
            using (StreamReader reader = new StreamReader(path))
            {
                reader.ReadLine(); //header
                string? line = null;
                while ((line = reader.ReadLine()) != null)
                {
                    holidays.Add(DateTime.Parse(line.Substring(0, line.IndexOf(';'))));
                }
            }
        }
        catch (Exception ex)
        {
            //TODO log
            Console.WriteLine(ex.Message);
        }
        return holidays;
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
