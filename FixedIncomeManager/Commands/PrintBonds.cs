using System.Text;

namespace FixedIncomeManager.Commands
{
    public class PrintBonds : ICommand<string>
    {
        private readonly Manager _manager;
        public PrintBonds(Manager manager)
        {
            _manager = manager;
        }
        public bool Available { get { return true; } }
        public string Name { get { return "list-bonds"; } }
        public string Usage { get { return Name; } }
        public string Discription { get { return "Show the list of all available bonds in the portifolio."; } }
        public async Task<object> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
            => await ExecuteTypedAsync(args, cancellationToken); 
        public async Task<string> ExecuteTypedAsync(string[] args, CancellationToken cancellationToken = default)
        {
            int count = 0;
            StringBuilder stringBuilder = new StringBuilder();
            foreach (var item in _manager.Get())
            {
                stringBuilder.AppendFormat("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}\t{7}\t{8}\r\n",
                    ++count,
                    item.Capital.ToString("C"),
                    item.Hiring.ToString("dd/MM/yy"),
                    item.CurrentBondValue.ToString("C"),
                    item.BondValueAtExpiration.ToString("C"),
                    item.Expiration.ToString("dd/MM/yy"),
                    item.Type,
                    item.Indexer == Models.FixedIncomeIndexer.CDI_PLUS
                        ? "CDI+"
                        : item.Indexer,
                    item.Name);
            }
            return stringBuilder.ToString();
        }
    }
}
