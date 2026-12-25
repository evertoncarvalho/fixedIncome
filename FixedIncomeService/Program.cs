using Endpoints;
using FixedIncomeService.Handlers;
using FixedIncomeService.Services;
using FixedIncomeService.Workers;
using Microsoft.AspNetCore.Connections;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseWindowsService(options =>
{
    options.ServiceName = "FixedIncomeService";
});
builder.Services.AddSingleton(manager => FixedIncomeManager.PortfolioManager.Instance);
builder.Services.AddSingleton<CommandsService>();
builder.Services.AddHostedService<RateMonitorWorker>();
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(builder.Configuration.GetValue<int?>("ServerPorts:Http") ?? 1818);
    options.ListenLocalhost(builder.Configuration.GetValue<int?>("ServerPorts:Terminal") ?? 1819,
        listenOptions =>
    {
        listenOptions.UseConnectionHandler<TerminalConnectionHandler>();
    });
});
var app = builder.Build();
app.MapCommandEndpoints();
app.Run();

