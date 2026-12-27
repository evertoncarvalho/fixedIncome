using Microsoft.Extensions.Logging;
using System.Text;

namespace FixedIncomeManager.Commands;
public class PrintAssets : ICommand<string>
{
    private readonly ILogger<PrintAssets> _logger;
    private readonly PortfolioManager _portfolioManager;
    public PrintAssets(PortfolioManager portfolioManager, ILogger<PrintAssets> logger)
    {
        _portfolioManager = portfolioManager;
        _logger = logger;
    }
    public bool Available { get { return true; } }
    public string Name { get { return "print-assets"; } }
    public string Usage { get { return Name; } }
    public string Discription { get { return "Print the list of all available assets in the portfolio."; } }
    public async Task<object> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
        => await ExecuteTypedAsync(args, cancellationToken); 
    public async Task<string> ExecuteTypedAsync(string[] args, CancellationToken cancellationToken = default)
    {
        StringBuilder stringBuilder = new StringBuilder();
        var assets = _portfolioManager.GetAssets();
        var holidays = _portfolioManager.GetHolidays();
        foreach (var item in assets)
        {
            stringBuilder.AppendFormat("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}\t{7}\t{8}\t\t{9}\r\n",
                item.Id,
                item.Capital.ToString("C"),
                item.UpdatedAt.ToString("dd/MM/yy"),
                item.Expiration.ToString("dd/MM/yy"),
                item.GetWorkingDaysBetween(item.UpdatedAt, item.Expiration, holidays),
                item.CurrentAssetValue.ToString("C"),
                item.AssetValueAtExpiration.ToString("C"),
                item.Type,
                item.Index == Models.AssetIndex.LINKED
                    ? "CDI+"
                    : item.Index,
                item.Name);
        }
        return stringBuilder.ToString();
    }
}
