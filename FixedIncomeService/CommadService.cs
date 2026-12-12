using FixedIncomeManager;
using FixedIncomeManager.Commands;

namespace FixedIncomeService
{
    public class CommandsService
    {
        public required Dictionary<string, ICommand> Commands { get; set; }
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
        public async Task<string> ExecuteAsync(string commandName, string[] args,
            CancellationToken cancellationToken = default)
        {
            if (Commands.TryGetValue(commandName, out ICommand? command))
            {
                var result = await command.ExecuteAsync(args);
                return result;
            }
            return await Commands["help"].ExecuteAsync(args);
        }
        private void InitCommands(Manager manager)
        {
            Commands = new Dictionary<string, ICommand>(StringComparer.OrdinalIgnoreCase);
            void Register(ICommand command) => Commands[command.Name] = command;
            Register(new PrintRates(manager));
            Register(new PrintBonds(manager));
            Register(new PrintSummary(manager));
            Register(new InsertBond(manager));
            Register(new FillDataBase(manager));
            Register(new Help(Commands.Values));
        }
    }
}
