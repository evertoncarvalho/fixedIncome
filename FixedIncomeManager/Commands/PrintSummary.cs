using FixedIncomeManager.Models;
using Microsoft.Extensions.Logging;
using System.Text;

namespace FixedIncomeManager.Commands;
public class PrintSummary : ICommand<string>
{
    private readonly ILogger<PrintSummary> _logger;
    private readonly PortfolioManager _portfolioManager;
    public PrintSummary(PortfolioManager portfolioManager, ILogger<PrintSummary> logger)
    {
        _portfolioManager = portfolioManager;
        _logger = logger;
    }
    public bool Available { get { return true; } }
    public string Name { get { return "print-summary"; } }
    public string Usage { get { return Name; } }
    public string Discription { get { return "Summary of all assets."; } }
    public async Task<object> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
        => await ExecuteTypedAsync(args, cancellationToken); 
    public async Task<string> ExecuteTypedAsync(string[] args, CancellationToken cancellationToken = default)
    {
        PortfolioSummaryData summary = _portfolioManager.GetSummary();
        StringBuilder builder = new StringBuilder();
        builder.AppendFormat("\nCapital:\t\t{0:C}\nCurrent Value:\t\t{1:C}\nAt Expiration:\t\t{2:C}\r\n",
            summary.Capital,
            summary.CurrentValue,
            summary.ValueAtExpiration);
        return builder.ToString();
    }
}
