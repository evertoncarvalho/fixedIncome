using Microsoft.Extensions.Logging;
using System.Text;

namespace FixedIncomeManager.Commands;
public class PrintRates : ICommand<string>
{
    private readonly ILogger<PrintRates> _logger;
    private readonly PortfolioManager _portfolioManager;
    public PrintRates(PortfolioManager portfolioManager, ILogger<PrintRates> logger)
    {
        _portfolioManager = portfolioManager;
        _logger = logger;
    }
    public bool Available { get { return true; } }
    public string Name { get { return "print-rates"; } }
    public string Usage { get { return Name; } }
    public string Discription { get { return "Show the current value of rates."; } }
    public async Task<object> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
        => await ExecuteTypedAsync(args, cancellationToken); 
    public async Task<string> ExecuteTypedAsync(string[] args, CancellationToken cancellationToken = default)
    {
        StringBuilder builder = new StringBuilder();
        var rates = _portfolioManager.GetRates();
        builder.Append($"cdi: { rates[Models.Index.CDI].Rate }\r\n");
        builder.Append($"ipca: { rates[Models.Index.IPCA12].Rate }\r\n");
        return builder.ToString();
    }
}
