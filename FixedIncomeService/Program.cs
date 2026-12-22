using Endpoints;
using FixedIncomeService.Handlers;
using FixedIncomeService.Services;
using Microsoft.AspNetCore.Connections;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseWindowsService(options =>
{
    options.ServiceName = "FixedIncomeService";
});
builder.Services.AddSingleton(manager => FixedIncomeManager.PortifolioManager.Instance);
builder.Services.AddSingleton<CommandsService>();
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

