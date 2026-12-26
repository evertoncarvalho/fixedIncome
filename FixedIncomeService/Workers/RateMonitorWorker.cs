using FixedIncomeManager;

namespace FixedIncomeService.Workers;
public class RateMonitorWorker : BackgroundService
{
    private readonly ILogger<RateMonitorWorker> _logger;
    private readonly TimeSpan _interval;
    private readonly PortfolioManager _portfolio;
    public RateMonitorWorker(
        PortfolioManager portfolio,
        IConfiguration config,
        ILogger<RateMonitorWorker> logger)
    {
        _interval = TimeSpan.FromHours(config.GetValue("RateMonitorIntervalHours", 3));
        _portfolio = portfolio;
        _logger = logger;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(_interval);
        while(await timer.WaitForNextTickAsync(stoppingToken))
        {
            bool updated = _portfolio.TryUpdatePortfolio();
            _logger.LogInformation("try to update portfolio: {0}",
                updated
                    ? "ok"
                    : "rates does not changed");
        }
    }
}