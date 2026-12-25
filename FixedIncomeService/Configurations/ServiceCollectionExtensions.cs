using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Connections;

namespace FixedIncomeService.Configurations;
public static class SErviceCollectionExtensions
{
    public static IServiceCollection AddFixedIncomeConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=fixedIncome.db";
        var connectionStringBuilder = new SqliteConnectionStringBuilder(connectionString);
        if (!Path.IsPathRooted(connectionStringBuilder.DataSource))
        {
            connectionStringBuilder.DataSource = Path.Combine(
                AppContext.BaseDirectory,
                connectionStringBuilder.DataSource);
        }
        var portfolioManager = FixedIncomeManager.PortfolioManager.Initialize(connectionStringBuilder.ToString());
        services.AddSingleton(portfolioManager);
        return services;
    }
    public static IWebHostBuilder AddKestrelEndpoints(
        this IWebHostBuilder webHost,
        IConfiguration configuration)
    {
        webHost.ConfigureKestrel(options =>
        {
            options.ListenLocalhost(configuration.GetValue<int?>("ServerPorts:Http") ?? 1818);
            options.ListenLocalhost(configuration.GetValue<int?>("ServerPorts:Terminal") ?? 1819,
                listenOptions =>
                {
                    listenOptions.UseConnectionHandler<Handlers.TerminalConnectionHandler>();
                });
        });
        return webHost;
    }
}