using FixedIncomeManager.Helpers;
using FixedIncomeManager.Models;
using Microsoft.Extensions.Logging;

namespace FixedIncomeManager.Commands;

public class FillDatabase : ICommand<string>
{
    private readonly PortfolioManager _portfolioManager;
    private readonly ILogger<FillDatabase> _logger;
    public FillDatabase(PortfolioManager portfolioManager, ILogger<FillDatabase> logger)
    {
        _portfolioManager = portfolioManager;
        _logger = logger;
    }
    public bool Available { get { return true; } }
    public string Name { get { return "fill-database"; } }
    public string Usage { get { return Name + " <assets-csv-path> <ambima-holidays-csv-path>"; } }
    public string Discription { get { return "Import assets and holidays from csv to sqlite database."; } }
    public async Task<object> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
        => await ExecuteTypedAsync(args, cancellationToken);
    public async Task<string> ExecuteTypedAsync(string[] args, CancellationToken cancellationToken = default)
    {
        string csvFilePath = args[0];
        string holidaysFilePath = args[1];
        var rates = _portfolioManager.GetRates();
        var holidays = GetHolidays(holidaysFilePath);
        List<AssetModel> fromCSV = GetAssets(
            csvFilePath,
            rates,
            holidays.Select(item => item.Date).ToList());
        _logger.LogInformation($"GetAssets from csv {fromCSV.Count}");
        string result = _portfolioManager.FillDatabase(fromCSV, holidays, rates);
        if (!string.IsNullOrEmpty(result))
        {
            return result;
        }
        return "ok";
    }
    protected List<AssetModel> GetAssets(
        string csvFilePath,
        Dictionary<Models.Index, RateModel> rates,
        List<DateTime> holidays)
    {
        List<AssetModel> items = new(0);
        if (!File.Exists(csvFilePath)
            || new FileInfo(csvFilePath).Length == 0)
        {
            return items;
        }

        using (StreamReader reader = new(csvFilePath))
        {
            string? line = reader.ReadLine();
            string[] parts = !string.IsNullOrEmpty(line)
                ? line.Split(';')
                : [];
            DateTime updatedAt = DateTime.Parse(parts[2]);
            while ((line = reader.ReadLine()) != null)
            {
                var asset = CSVToBond(line, updatedAt);
                if (asset != null)
                {
                    asset.UpdateAssetsProjections(asset.Index == AssetIndex.INFLATION_LINKED
                            ? rates[Models.Index.IPCA12]
                            : rates[Models.Index.CDI],
                        updatedAt,
                        holidays);
                    items.Add(asset);
                }
            }
        }
        return items;
    }
    protected AssetModel? CSVToBond(string csv, DateTime? updatedAt = default)
    {
        char separator = ';';
        if (csv.IndexOf(separator) == 0)
        {
            return null;
        }

        string[] parts = csv.Split(separator);
        AssetModel asset = new AssetModel(
            parts[0],
            parts[4],
            double.Parse(parts[1], System.Globalization.NumberStyles.Currency),
            double.Parse(parts[2], System.Globalization.NumberStyles.Currency),
            double.Parse(parts[5].Trim('%')),
            FinancialEnumParsers.ParseBondType(parts[8]),
            FinancialEnumParsers.ParseIndex(parts[6], parts[7]),
            DateTime.Parse(parts[3]),
            DateTime.Parse(parts[18]));
        if (updatedAt != null)
        {
            asset.UpdatedAt = updatedAt.Value;
        }
        return asset;
    }
    protected List<Holiday> GetHolidays(string holidaysFilePath)
    {
        List<Holiday> holidays = new();
        try
        {
            using StreamReader reader = new StreamReader(holidaysFilePath);
            reader.ReadLine(); //header
            string? line = null;
            while ((line = reader.ReadLine()) != null)
            {
                holidays.Add(new Holiday(
                    DateTime.Parse(line.Substring(0, line.IndexOf(';'))).Date));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
        }
        return holidays;
    }
}
