using System.Text;

namespace FixedIncomeManager.Commands
{
    public class PrintRates : ICommand
    {
        private readonly Manager _manager;
        public PrintRates(Manager manager)
        {
            _manager = manager;
        }
        public bool Available { get { return true; } }
        public string Name { get { return "show-rates"; } }
        public string Usage { get { return Name; } }
        public string Discription { get { return "Show the current value of rates."; } }
        public async Task<string> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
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
            return builder.ToString();
        }
    }
}
