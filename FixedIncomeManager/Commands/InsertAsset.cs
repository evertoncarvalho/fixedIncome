using FixedIncomeManager.Models;
using FixedIncomeManager.Persistence;
using Microsoft.Extensions.Logging;

namespace FixedIncomeManager.Commands;
public class InsertAsset : ICommand<string>
{
    private readonly ILogger<InsertAsset> _logger;
    private readonly PortfolioManager _portfolioManager;
    public InsertAsset(PortfolioManager portfolioManager, ILogger<InsertAsset> logger)
    {
        _portfolioManager = portfolioManager;
        _logger = logger;
    }
    public bool Available => true;
    public string Name => "new-asset";
    public string Usage => Name +
        " <name> <capital> <hiring-date> <broker> <remuneration> <indexer> <rate type> <type> <expiration>";
    public string Discription => "Add new asset into portfolio and update it.";
    public async Task<object> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
        => await ExecuteTypedAsync(args, cancellationToken); 
    public async Task<string> ExecuteTypedAsync(string[] args, CancellationToken cancellationToken = default)
    {
        string ret = "ok";
        AssetModel? asset = GetAssetFromInput(args, out IEnumerable<string> invalidInputs);
        if (asset != null)
        {
            //add and save
            DataSource sqlite = DataSource.Instance;
            sqlite.Insert(asset);
            uint count = 0;
            foreach (var item in sqlite.GetAssets())
            {
                Console.WriteLine("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}\t{7}\t{8}\r",
                    ++count,
                    item.Capital.ToString("C"),
                    item.Hiring.ToString("dd/MM/yy"),
                    item.CurrentAssetValue.ToString("C"),
                    item.AssetValueAtExpiration.ToString("C"),
                    item.Expiration.ToString("dd/MM/yy"),
                    item.Type,
                    item.Index == AssetIndex.LINKED
                        ? "CDI+"
                        : item.Index,
                    item.Name);
            }
        }
        else
        {
            ret = $"invalid input, check args: { string.Join(", ", invalidInputs) }";
        }
        return ret;
    }
    /// <summary>
    /// Check whether the input is valid; If it is, return a instance of FixedIncomeModel, otherwise return null.
    /// </summary>
    /// <param name="args">User input args</param>
    /// <param name="invalidArgs">List of invalid args if any exists.</param>
    /// <returns>Nullable FixedIncomeModel</returns>
    private AssetModel? GetAssetFromInput(string[] args, out IEnumerable<string> invalidArgs)
    {
        /*
         new-asset bancoC6 60000 10/12/26 genial 115 cdi floating cdb 10/12/29
        */
        Dictionary<string, bool> okCheck = args.ToDictionary(key => key, value => false);
        if(args.Length != 9)
        {
            invalidArgs = new List<string>() { Usage };
            return null;
        }
        okCheck[args[0]] = !string.IsNullOrEmpty(args[0]);
        string name = args[0];
        okCheck[args[1]] = double.TryParse(args[1], out double capital);
        okCheck[args[2]] = DateTime.TryParse(args[2], out DateTime hiring);
        okCheck[args[3]] = !string.IsNullOrEmpty(args[3]);
        string broker = args[3];
        okCheck[args[4]] = double.TryParse(args[4], out double remuneration);
        AssetIndex index = Helpers.FinancialEnumParsers.ParseIndex(args[5], args[6]);
        okCheck[args[5]] = okCheck[args[6]] = index != AssetIndex.UNKNOWN;
        okCheck[args[7]] = Enum.TryParse(args[7], true, out AssetType type);
        okCheck[args[8]] = DateTime.TryParse(args[8], out DateTime expiration);
        invalidArgs = okCheck.Where(pair => !pair.Value).Select(pair => pair.Key).ToList();
        if (invalidArgs.Any())
        {
            return null;
        }
        return new AssetModel(name, capital, hiring, broker, remuneration, index, type, expiration);
    }
}
