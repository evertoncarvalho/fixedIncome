using FixedIncomeManager;
using System.Text;

namespace FixedIncome
{
    internal interface ICommand
    {
        internal string Name { get; }
        internal string Discription { get; }
        internal void Execute(string[] args);
    }
    internal class PrintTax : ICommand
    {
        private readonly Manager _manager;
        internal PrintTax(Manager manager)
        {
            _manager = manager;
        }
        string ICommand.Name { get { return "show-taxes";  } }

        string ICommand.Discription { get { return "Show the current value of taxes."; } } 

        void ICommand.Execute(string[] args)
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
        string ICommand.Name { get { return "list-bonds"; } }

        string ICommand.Discription { get { return "Show the list of all available bonds in the portifolio."; } }

        void ICommand.Execute(string[] args)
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

        string ICommand.Name { get { return "show-summary"; } }

        string ICommand.Discription { get { return "Summary of all bonds."; } }

        void ICommand.Execute(string[] args)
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

        string ICommand.Name { get { return "help"; } }

        string ICommand.Discription { get { return "List all commands."; } }

        void ICommand.Execute(string[] args)
        {
            foreach (var item in _commands.OrderBy(x => x.Name))
            {
                Console.WriteLine($"{item.Name, -12} - {item.Discription}");
            }
            Console.WriteLine($"{"exit", -12} - Turn off");
        }
    }
}
