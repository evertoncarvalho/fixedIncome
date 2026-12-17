using Endpoints;
using FixedIncomeManager.Models;
using FixedIncomeManager.Persistence;
using FixedIncomeService.Handlers;
using FixedIncomeService.Services;
using Microsoft.AspNetCore.Connections;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseWindowsService(options =>
{
    options.ServiceName = "FixedIncomeService";
});
builder.Services.AddSingleton<IBondsPersistency<FixedIncomeModel, RateModel>>(new JsonPersistencyController()); //TODO remover quando for feita a carga no sqlite
builder.Services.AddSingleton<FixedIncomeManager.Manager>();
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

