using Endpoints;
using FixedIncomeService.Configurations;
using FixedIncomeService.Services;
using FixedIncomeService.Workers;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseWindowsService(options =>
{
    options.ServiceName = "FixedIncomeService";
});

builder.Services.AddSerilog((provider, loggerContext) => loggerContext
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(provider));
builder.Services.AddFixedIncomeConfiguration(builder.Configuration);
builder.Services.AddSingleton<CommandsService>();
builder.WebHost.AddKestrelEndpoints(builder.Configuration);

builder.Services.AddHostedService<RateMonitorWorker>();

var app = builder.Build();
app.MapCommandEndpoints();
app.Run();

