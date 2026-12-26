using FixedIncomeManager;
using FixedIncomeManager.Commands;

namespace FixedIncomeService.Services;
public class CommandsService
{
    private readonly ILoggerFactory _loggerFactory;
    private readonly ILogger<CommandsService> _logger;
    private Dictionary<string, ICommandBase> _commands { get; } = new(StringComparer.OrdinalIgnoreCase);
    public string CommandNames
    {
        get
        {
            return string.Join(", ", _commands.Where(command => command.Value.Available)
                .Select(command => command.Key));
        }
    }
    public CommandsService(
        PortfolioManager portfolioManager,
        ILogger<CommandsService> logger,
        ILoggerFactory loggerFactory)
    {
        _logger = logger;
        _loggerFactory = loggerFactory;
        InitCommands(portfolioManager);
        _logger.LogInformation("commands initialized");
    }
    public async Task<object> ExecuteAsync(string commandName, string[] args,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation($"command {commandName} received");
        if (_commands.TryGetValue(commandName, out ICommandBase? command))
        {
            return await command.ExecuteAsync(args);
        }
        return await _commands["help"].ExecuteAsync(args);
    }
    private void InitCommands(PortfolioManager portfolioManager)
    {
        /*
        curl.exe-- % -X POST http://localhost:1818/execute -H "Content-Type: application/json" -d "{\"command\": \"list-assets\", \"args\": []}"
        */
        void Register(ICommandBase command)
        {
            if (command.Available)
            {
                _commands[command.Name] = command;
                _logger.LogInformation($"{command.Name} available");
            }
        }

        Register(new PrintRates(portfolioManager, _loggerFactory.CreateLogger<PrintRates>()));
        Register(new PrintAssets(portfolioManager, _loggerFactory.CreateLogger<PrintAssets>()));
        Register(new PrintSummary(portfolioManager, _loggerFactory.CreateLogger<PrintSummary>()));
        Register(new InsertAsset(portfolioManager, _loggerFactory.CreateLogger<InsertAsset>()));
        Register(new FillDatabase(portfolioManager, _loggerFactory.CreateLogger<FillDatabase>()));
        Register(new Help(_commands.Values));
    }
}