using FixedIncomeManager;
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
    public CommandsService(Manager fixedIncomeManager)
    {
        InitCommands(fixedIncomeManager);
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
    private void InitCommands(Manager manager)
    {
        /*
        curl.exe-- % -X POST http://localhost:1818/execute -H "Content-Type: application/json" -d "{\"command\": \"list-bonds\", \"args\": []}"
        */
        void Register(ICommandBase command) => _commands[command.Name] = command;

        Register(new PrintRates(manager));
        Register(new PrintBonds(manager));
        Register(new PrintSummary(manager));
        Register(new InsertBond(manager));
        Register(new FillDataBase(manager));
        Register(new Help(_commands.Values));
    }
}