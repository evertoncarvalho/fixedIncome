using FixedIncomeManager;
using FixedIncomeManager.Commands;

namespace FixedIncomeService
{
    public class CommandsService
    {
        public required Dictionary<string, ICommandBase> Commands { get; set; }
        public string CommandNames
        {
            get
            {
                return string.Join(", ", Commands.Where(command => command.Value.Available)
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
            if (Commands.TryGetValue(commandName, out ICommandBase? command))
            {
                var result = await command.ExecuteAsync(args);
                return result;
            }
            return await Commands["help"].ExecuteAsync(args);
        }
        private void InitCommands(Manager manager)
        {
            /*
            curl.exe-- % -X POST http://localhost:1818/execute -H "Content-Type: application/json" -d "{\"command\": \"list-bonds\", \"args\": []}"
            */
            Commands = new Dictionary<string, ICommandBase>(StringComparer.OrdinalIgnoreCase);
            void Register(ICommandBase command) => Commands[command.Name] = command;

            Register(new PrintRates(manager));
            Register(new PrintBonds(manager));
            Register(new PrintSummary(manager));
            Register(new InsertBond(manager));
            Register(new FillDataBase(manager));
            Register(new Help(Commands.Values));
        }
    }
}
