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
        var commands = GetCommands(portfolio, logFactory);
        Loop(PortfolioManager.Instance, commands);
    }
    static Dictionary<string, ICommandBase> GetCommands(
        PortfolioManager portfolio,
        ILoggerFactory loggerFactory)
    {
        Dictionary<string, ICommandBase> commands
            = new Dictionary<string, ICommandBase>(StringComparer.OrdinalIgnoreCase);
        void Register(ICommandBase command) => commands[command.Name] = command;
        Register(new PrintRates(portfolio,loggerFactory.CreateLogger<PrintRates>()));
        Register(new PrintAssets(portfolio,loggerFactory.CreateLogger<PrintAssets>()));
        Register(new PrintSummary(portfolio,loggerFactory.CreateLogger<PrintSummary>()));
        Register(new InsertAsset(portfolio,loggerFactory.CreateLogger<InsertAsset>()));
        Register(new FillDatabase(portfolio,loggerFactory.CreateLogger<FillDatabase>()));
        Register(new Help(commands.Values));

        return commands;
    }
    static void Loop(PortfolioManager manager, Dictionary<string, ICommandBase> commands)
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
            if(commands.TryGetValue(commandName, out ICommandBase? command))
            {
                Console.WriteLine(command.ExecuteAsync(commandArgs).Result.ToString());
            }
            else
            {
                Console.WriteLine(commands["help"].ExecuteAsync(commandArgs).Result);
            }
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
            loggerFactory.CreateLogger<PortfolioManager>(),
            "Data Source=persistency/fixedIncome.db");
    }
}
