using FixedIncomeManager;
using FixedIncomeManager.Models;
using FixedIncomeManager.Persistence;
using System.Text;

namespace FixedIncome
{
    internal interface ICommand
    {
        public bool Available { get; }
        public string Name { get; }
        public string Usage { get; }
        public string Discription { get; }
        public void Execute(string[] args);
    }
    internal class PrintTax : ICommand
    {
        private readonly Manager _manager;
        internal PrintTax(Manager manager)
        {
            _manager = manager;
        }
        public bool Available { get { return true; } }
        public string Name { get { return "show-taxes"; } }
        public string Usage { get { return Name; } }
        public string Discription { get { return "Show the current value of taxes."; } }
        public void Execute(string[] args)
        {
            StringBuilder builder = new StringBuilder("cdi ");
            string unnavailable = "indisponível\n";
            if (_manager.CDIRate != null)
            {
                builder.Append($"{_manager.CDIRate.Rate}\n");
            }
            else
            {
                builder.Append(unnavailable);
            }
            builder.Append("ipca ");
            if (_manager.IPCA12Rate != null)
            {
                builder.Append($"{_manager.IPCA12Rate.Rate}\n");
            }
            else
            {
                builder.Append("indisponível\n");
            }
            Console.WriteLine(builder);
        }
    }
    internal class PrintBonds : ICommand
    {
        private readonly Manager _manager;
        internal PrintBonds(Manager manager)
        {
            _manager = manager;
        }
        public bool Available { get { return true; } }
        public string Name { get { return "list-bonds"; } }
        public string Usage { get { return Name; } }
        public string Discription { get { return "Show the list of all available bonds in the portifolio."; } }
        public void Execute(string[] args)
        {
            int count = 0;
            foreach (var item in _manager.Get())
            {
                Console.WriteLine("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}\t{7}\t{8}",
                    ++count,
                    item.Capital.ToString("C"),
                    item.Hiring.ToString("dd/MM/yy"),
                    item.CurrentBondValue.ToString("C"),
                    item.BondValueAtExpiration.ToString("C"),
                    item.Expiration.ToString("dd/MM/yy"),
                    item.Type,
                    item.Indexer == FixedIncomeManager.Models.FixedIncomeIndexer.CDI_PLUS ? "CDI+" : item.Indexer,
                    item.Name);
            }
        }
    }
    internal class PrintSummary : ICommand
    {
        private readonly Manager _manager;
        internal PrintSummary(Manager manager)
        {
            _manager = manager;
        }
        public bool Available { get { return true; } }
        public string Name { get { return "show-summary"; } }
        public string Usage { get { return Name; } }
        public string Discription { get { return "Summary of all bonds."; } }
        public void Execute(string[] args)
        {
            FixedIncomeSummaryData summary = _manager.GetSummary();
            Console.WriteLine("\nCapital:\t\t{0:C}\nCurrent Value:\t\t{1:C}\nAt Expiration:\t\t{2:C}",
                summary.Capital,
                summary.CurrentValue,
                summary.ValueAtExpiration);
        }
    }
    internal class Help : ICommand
    {
        private readonly IEnumerable<ICommand> _commands;
        internal Help(IEnumerable<ICommand> commands)
        {
            _commands = commands;
        }
        public bool Available { get { return true; } }
        public string Name { get { return "help"; } }
        public string Usage { get { return Name; } }
        public string Discription { get { return "List all commands."; } }
        public void Execute(string[] args)
        {
            foreach (var item in _commands.OrderBy(x => x.Name))
            {
                Console.WriteLine($"{item.Name,-12}\n\t{item.Discription}\n\tUsage: {item.Usage}\n");
            }
            Console.WriteLine($"{"exit",-12}\n\tTurn off");
        }
    }
    internal class InsertBond : ICommand
    {
        private readonly Manager _manager;
        private readonly AppDbContext _sqlite;
        internal InsertBond(Manager manager)
        {
            _manager = manager;
            _sqlite = new AppDbContext();
        }
        public bool Available { get { return true; } }
        public string Name { get { return "insert-bond"; } }
        public string Usage
        {
            get
            {
                return Name + " <name> <capital> <hiring-date> <broker> <remuneration> <indexer> <rate type> <type> <expiration>";
            }
        }
        public string Discription
        {
            get
            {
                return "Add new bond into database.";
            }
        }
        public void Execute(string[] args)
        {
            FixedIncomeModel? bond = GetBondFromInput(args, out IEnumerable<string> invalidInputs);
            if (bond != null)
            {
                //add and save
                DataSource sqlite = DataSource.Instance;
                sqlite.Insert(bond.Name,
                    bond.Capital,
                    bond.Hiring,
                    bond.Broker,
                    bond.Remuneration,
                    bond.Indexer,
                    bond.RateType,
                    bond.Type,
                    bond.Expiration);
                uint count = 0;
                foreach (var item in sqlite.GetBonds())
                {
                    Console.WriteLine("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}\t{7}\t{8}",
                        ++count,
                        item.Capital.ToString("C"),
                        item.Hiring.ToString("dd/MM/yy"),
                        item.CurrentBondValue.ToString("C"),
                        item.BondValueAtExpiration.ToString("C"),
                        item.Expiration.ToString("dd/MM/yy"),
                        item.Type,
                        item.Indexer == FixedIncomeManager.Models.FixedIncomeIndexer.CDI_PLUS ? "CDI+" : item.Indexer,
                        item.Name);
                }
            }
            else
            {
                Console.WriteLine($"invalid input, check args: {string.Join(", ", invalidInputs)}");
            }
        }
        /// <summary>
        /// Check whether the input is valid; If it is, return a instance of FixedIncomeModel, otherwise return null.
        /// </summary>
        /// <param name="args">User input args</param>
        /// <param name="invalidArgs">List of invalid args if any exists.</param>
        /// <returns>Nullable FixedIncomeModel</returns>
        private FixedIncomeModel? GetBondFromInput(string[] args, out IEnumerable<string> invalidArgs)
        {
            /*
             insert-bond bancoC6 60000 10/12/26 genial 115 cdi floating_rate cdb 10/12/29
            */
            Dictionary<string, bool> okCheck = args.ToDictionary(key => key, value => false);
            okCheck[args[0]] = !string.IsNullOrEmpty(args[0]);
            string name = args[0];
            okCheck[args[1]] = double.TryParse(args[1], out double capital);
            okCheck[args[2]] = DateTime.TryParse(args[2], out DateTime hiring);
            okCheck[args[3]] = !string.IsNullOrEmpty(args[3]);
            string broker = args[3];
            okCheck[args[4]] = double.TryParse(args[4], out double remuneration);
            okCheck[args[5]] = Enum.TryParse(args[5], true, out FixedIncomeIndexer indexer);
            okCheck[args[6]] = Enum.TryParse(args[6], true, out FixedIncomeRateType rateType);
            okCheck[args[7]] = Enum.TryParse(args[7], true, out FixedIncomeType type);
            okCheck[args[8]] = DateTime.TryParse(args[8], out DateTime expiration);
            invalidArgs = okCheck.Where(pair => !pair.Value).Select(pair => pair.Key).ToList();
            if (invalidArgs.Any())
            {
                return null;
            }
            return new FixedIncomeModel(name, capital, hiring, broker, remuneration,
                indexer, rateType, type, expiration);
        }
    }
    internal class FillDataBase : ICommand
    {
        private readonly Manager _manager;
        private readonly AppDbContext _sqlite;
        internal FillDataBase(Manager manager)
        {
            _manager = manager;
            _sqlite = new AppDbContext();
        }
        public bool Available { get { return true; } }
        public string Name { get { return "fill-database"; } }
        public string Usage { get { return Name; } }
        public string Discription { get { return "Import csv to sqlite database."; } }
        public void Execute(string[] args)
        {
            DataSource sqlite = DataSource.Instance;
            sqlite.Drop();
            sqlite.FillBonds(_manager.Get());
        }
    }
}
