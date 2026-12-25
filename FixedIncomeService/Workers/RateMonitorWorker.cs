using FixedIncomeManager;

namespace FixedIncomeService.Workers;
public class RateMonitorWorker : BackgroundService
{
    private readonly TimeSpan _interval;
    private readonly PortfolioManager _portfolio;
    public RateMonitorWorker(PortfolioManager portfolio, IConfiguration config)
    {
        _interval = TimeSpan.FromHours(config.GetValue("RateMonitorIntervalHours", 3));
        _portfolio = portfolio;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(_interval);
        while(await timer.WaitForNextTickAsync(stoppingToken))
        {
            _portfolio.TryUpdatePortfolio();
        }
    }
}