using FixedIncomeManager;
using FixedIncomeManager.Commands;
using Serilog;

namespace FixedIncome
{
    class Program
    {
        static void Main(string[] args)
        {
            CreatePersistencyDirectory();
            var persistency = new FixedIncomeManager.Persistence.JsonPersistencyController();
            //persistency.SaveBonds(
            //    new FixedIncomeManager.Persistence.SpreadsheetCsvParser().GetBonds());
            Manager manager = new Manager(persistency);
            Log.Information("start");
            var commands = GetCommands(manager);
            Loop(manager, commands);
            manager.Save();
        }

        static Dictionary<string, ICommand> GetCommands(Manager manager)
        {
            Dictionary<string, ICommand> commands
                = new Dictionary<string, ICommand>(StringComparer.OrdinalIgnoreCase);
            void Register(ICommand command) => commands[command.Name] = command;
            Register(new PrintRates(manager));
            Register(new PrintBonds(manager));
            Register(new PrintSummary(manager));
            Register(new InsertBond(manager));
            Register(new FillDataBase(manager));
            Register(new Help(commands.Values));

            return commands;
        }

        static void Loop(Manager manager, Dictionary<string, ICommand> commands)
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
                if(commands.TryGetValue(commandName, out ICommand? command))
                {
                    Console.WriteLine(command.ExecuteAsync(commandArgs).Result);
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
    }
}
