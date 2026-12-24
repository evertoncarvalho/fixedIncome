using FixedIncomeManager.Helpers;
using FixedIncomeManager.Models;
using Serilog;

namespace FixedIncomeManager.Commands;
public class FillAssets : ICommand<string>
{
    public FillAssets()
    {
        //NOOP
    }
    public bool Available { get { return true; } }
    public string Name { get { return "fill-assets"; } }
    public string Usage { get { return Name + "<csv-path>"; } }
    public string Discription { get { return "Import assets from csv to sqlite database."; } }
    public async Task<object> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
        => await ExecuteTypedAsync(args, cancellationToken);
    public async Task<string> ExecuteTypedAsync(string[] args, CancellationToken cancellationToken = default)
    {
        string csvFilePath = args[0];
        List<AssetModel> fromCSV = GetAssets(csvFilePath);
        Log.Information($"GetAssets from csv {fromCSV.Count}");
        string result = PortfolioManager.Instance.FillAssets(fromCSV);
        if(!string.IsNullOrEmpty(result))
        {
            return result;
        }
        return "ok";
    }
    protected List<AssetModel> GetAssets(string csvFilePath)
    {
        List<AssetModel> items = new(0);
        if (!File.Exists(csvFilePath)
            || new FileInfo(csvFilePath).Length == 0)
        {
            return items;
        }

        using (StreamReader reader = new (csvFilePath))
        {
            string? line = reader.ReadLine();
            string[] parts = !string.IsNullOrEmpty(line)
                ? line.Split(';')
                : [];
            DateTime lastBondValueUpdate = DateTime.Parse(parts[2]);
            while ((line = reader.ReadLine()) != null)
            {
                var fixedIncome = CSVToBond(line, lastBondValueUpdate);
                if (fixedIncome != null)
                {
                    items.Add(fixedIncome);
                }
            }
        }
        return items;
    }
    protected AssetModel? CSVToBond(string csv, DateTime? lastBondValueUpdate = null)
    {
        char separator = ';';
        if (csv.IndexOf(separator) == 0)
        {
            return null;
        }

        string[] parts = csv.Split(separator);
        AssetModel fixedIncome = new AssetModel(
            parts[0],
            parts[4],
            double.Parse(parts[1], System.Globalization.NumberStyles.Currency),
            double.Parse(parts[2], System.Globalization.NumberStyles.Currency),
            double.Parse(parts[5].Trim('%')),
            FinancialEnumParsers.ParseBondType(parts[8]),
            FinancialEnumParsers.ParseIndex(parts[6], parts[7]),
            DateTime.Parse(parts[3]),
            DateTime.Parse(parts[18]));
        if (lastBondValueUpdate != null)
        {
            fixedIncome.LastBondValueUpdate = lastBondValueUpdate.Value;
        }
        return fixedIncome;
    }
}
