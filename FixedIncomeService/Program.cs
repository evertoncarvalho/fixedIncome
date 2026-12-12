
using FixedIncomeManager.Models;
using FixedIncomeManager.Persistence;
using FixedIncomeService;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseWindowsService(options =>
{
    options.ServiceName = "FixedIncomeService";
});
builder.Services.AddSingleton<IBondsPersistency<FixedIncomeModel, RateModel>>(new JsonPersistencyController()); //TODO remover quando for feita a carga no sqlite
builder.Services.AddSingleton<FixedIncomeManager.Manager>();
builder.Services.AddSingleton<CommandsService>();
builder.WebHost.UseUrls("http://localhost:1818"); //TODO appconfig
var app = builder.Build();
//mapear comandos
app.MapGet("/commands", async (HttpRequest request, CommandsService service) =>
{
    var result = await service.Commands["help"].ExecuteAsync(new string[0]);
    if (request.Headers.Accept.ToString().Contains("application/json")) //TODO criar endpoint específicos para o terminal e gui
    {
        return Results.Ok(result);
    }
    return Results.Text(result, "text/plain");
});
app.MapPost("/execute", async (Request request, CommandsService service,
    CancellationToken cancellationToken) =>
{
    var result = await service.ExecuteAsync(request.command, request.args, cancellationToken);
    return Results.Ok(new Response(true, result)); //TODO ajustar interface para retornar a lista de objetos.
});
app.Run();

public record Request(string command, string[] args);
public record Response(bool ok, string responseContent);

