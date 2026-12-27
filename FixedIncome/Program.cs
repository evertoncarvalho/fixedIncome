using FixedIncomeManager;
using FixedIncomeManager.Commands;
using Microsoft.Extensions.Logging;
using Serilog;


namespace FixedIncome;
class Program
{
    static void Main(string[] args)
    {
        CreatePersistencyDirectory();
        Log.Information("start");
        var logFactory = ConfigureLog();
        var portfolio = ConfigurePortfolio(logFactory);
        var commandService = new CommandsService(portfolio, logFactory);
        Loop(PortfolioManager.Instance, commandService);
    }
    static void Loop(PortfolioManager manager, CommandsService commandService)
    {
        while(true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            if (string.IsNullOrEmpty(input))
            {
                continue;
            }
            string[] args = input.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string commandName = args[0];
            string[] commandArgs = args.Skip(1).ToArray();
            if(commandName.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                Log.CloseAndFlush();
                return;
            }
            var result = commandService.ExecuteAsync(commandName, commandArgs);
            Console.WriteLine(result.Result);
        }
    }
    static void CreatePersistencyDirectory()
    {
        string directory = "persistency";
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
    static ILoggerFactory ConfigureLog()
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File(
                Path.Combine(AppContext.BaseDirectory, "logs/fixed-income-.log"),
                rollingInterval: RollingInterval.Day)
            .CreateLogger();
        return LoggerFactory.Create(builder =>
            {
                builder.AddSerilog(Log.Logger, dispose: true);
            });
    }
    static PortfolioManager ConfigurePortfolio(ILoggerFactory loggerFactory)
    {
        return PortfolioManager.Initialize(
            loggerFactory,
            "Data Source=persistency/fixedIncome.db");
    }
}
