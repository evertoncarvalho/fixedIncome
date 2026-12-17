using FixedIncomeManager.Models;
using FixedIncomeManager.Persistence;
using FixedIncomeService;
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
    options.ListenLocalhost(1818);
    options.ListenLocalhost(1819, listenOptions =>
    {
        listenOptions.UseConnectionHandler<TerminalConnectionHandler>();
    });
});
var app = builder.Build();

app.MapGet("/commands", async (HttpRequest request, CommandsService service) =>
{
    var result = await service.Commands["help"].ExecuteAsync(new string[0]);
    if (request.Headers.Accept.ToString().Contains("application/json"))
    {
        return Results.Ok(result);
    }
    return Results.Text(result.ToString(), "text/plain");
});
app.MapPost("/execute", async (Request request, CommandsService service,
    CancellationToken cancellationToken) =>
{
    var result = await service.ExecuteAsync(request.command, request.args, cancellationToken);
    return Results.Ok(result);
});
app.Run();
public record Request(string command, string[] args);

