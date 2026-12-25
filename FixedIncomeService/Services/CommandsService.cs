using FixedIncomeManager.Commands;

namespace FixedIncomeService.Services;
public class CommandsService
{
    private Dictionary<string, ICommandBase> _commands { get; } = new(StringComparer.OrdinalIgnoreCase);
    public string CommandNames
    {
        get
        {
            return string.Join(", ", _commands.Where(command => command.Value.Available)
                .Select(command => command.Key));
        }
    }
    public CommandsService()
    {
        InitCommands();
    }
    public async Task<object> ExecuteAsync(string commandName, string[] args,
        CancellationToken cancellationToken = default)
    {
        if (_commands.TryGetValue(commandName, out ICommandBase? command))
        {
            return await command.ExecuteAsync(args);
        }
        return await _commands["help"].ExecuteAsync(args);
    }
    private void InitCommands()
    {
        /*
        curl.exe-- % -X POST http://localhost:1818/execute -H "Content-Type: application/json" -d "{\"command\": \"list-assets\", \"args\": []}"
        */
        void Register(ICommandBase command) => _commands[command.Name] = command;

        Register(new PrintRates());
        Register(new PrintAssets());
        Register(new PrintSummary());
        Register(new InsertAsset());
        Register(new FillDatabase());
        Register(new Help(_commands.Values));
    }
}