using FixedIncomeManager.Models;
using System.Text;

namespace FixedIncomeManager.Commands
{
    public class PrintSummary : ICommand<string>
    {
        public PrintSummary()
        {
            //NOOP
        }
        public bool Available { get { return true; } }
        public string Name { get { return "show-summary"; } }
        public string Usage { get { return Name; } }
        public string Discription { get { return "Summary of all bonds."; } }
        public async Task<object> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
            => await ExecuteTypedAsync(args, cancellationToken); 
        public async Task<string> ExecuteTypedAsync(string[] args, CancellationToken cancellationToken = default)
        {
            PortfolioSummaryData summary = PortfolioManager.Instance.GetSummary();
            StringBuilder builder = new StringBuilder();
            builder.AppendFormat("\nCapital:\t\t{0:C}\nCurrent Value:\t\t{1:C}\nAt Expiration:\t\t{2:C}\r\n",
                summary.Capital,
                summary.CurrentValue,
                summary.ValueAtExpiration);
            return builder.ToString();
        }
    }
}
