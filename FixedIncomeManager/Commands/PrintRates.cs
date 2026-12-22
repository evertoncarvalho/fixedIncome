using System.Text;

namespace FixedIncomeManager.Commands
{
    public class PrintRates : ICommand<string>
    {
        public PrintRates()
        {
            //NOOP
        }
        public bool Available { get { return true; } }
        public string Name { get { return "show-rates"; } }
        public string Usage { get { return Name; } }
        public string Discription { get { return "Show the current value of rates."; } }
        public async Task<object> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
            => await ExecuteTypedAsync(args, cancellationToken); 
        public async Task<string> ExecuteTypedAsync(string[] args, CancellationToken cancellationToken = default)
        {
            StringBuilder builder = new StringBuilder("cdi ");
            string unnavailable = "indisponível\r\n";
            
            if (PortifolioManager.Instance.CDIRate != null)
            {
                builder.Append($"{PortifolioManager.Instance.CDIRate.Rate}\r\n");
            }
            else
            {
                builder.Append(unnavailable);
            }
            builder.Append("ipca ");
            if (PortifolioManager.Instance.IPCA12Rate != null)
            {
                builder.Append($"{PortifolioManager.Instance.IPCA12Rate.Rate}\r\n");
            }
            else
            {
                builder.Append("indisponível\r\n");
            }
            return builder.ToString();
        }
    }
}
