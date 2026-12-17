using FixedIncomeService.Services;

namespace Endpoints;

public static class CommandEndpoints
{
    public record Request(string Command, string[] Args);
    public static IEndpointRouteBuilder MapCommandEndpoints(this IEndpointRouteBuilder builder)
    {
        builder.MapGet("/commands", async (HttpRequest request, CommandsService service) =>
        {
            var result = await service.ExecuteAsync("help", []);
            if (request.Headers.Accept.ToString().Contains("application/json"))
            {
                return Results.Ok(result);
            }
            return Results.Text(result.ToString(), "text/plain");
        });
        builder.MapPost("/execute", async (Request request, CommandsService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service.ExecuteAsync(request.Command, request.Args, cancellationToken);
            return Results.Ok(result);
        });
        return builder;
    }
}