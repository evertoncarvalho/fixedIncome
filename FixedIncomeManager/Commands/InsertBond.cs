using FixedIncomeManager.Models;
using FixedIncomeManager.Persistence;

namespace FixedIncomeManager.Commands
{
    public class InsertBond : ICommand<string>
    {
        private readonly Manager _manager;
        private readonly AppDbContext _sqlite;
        public InsertBond(Manager manager)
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
        public async Task<object> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
            => await ExecuteTypedAsync(args, cancellationToken); 
        public async Task<string> ExecuteTypedAsync(string[] args, CancellationToken cancellationToken = default)
        {
            string ret = "ok";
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
                    Console.WriteLine("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}\t{7}\t{8}\r",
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
                ret = $"invalid input, check args: {string.Join(", ", invalidInputs)}";
            }
            return ret;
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
}
