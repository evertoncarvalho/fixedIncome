using System.Text;

namespace FixedIncomeManager.Commands
{
    public class Help : ICommand
    {
        private readonly IEnumerable<ICommand> _commands;
        public Help(IEnumerable<ICommand> commands)
        {
            _commands = commands;
        }
        public bool Available { get { return true; } }
        public string Name { get { return "help"; } }
        public string Usage { get { return Name; } }
        public string Discription { get { return "List all commands."; } }
        public async Task<string> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
        {
            StringBuilder builder = new StringBuilder();
            foreach (var item in _commands.OrderBy(x => x.Name))
            {
                builder.AppendFormat($"{item.Name,-12}\n\t{item.Discription}\n\tUsage: {item.Usage}\n");
            }
            builder.AppendFormat($"{"exit",-12}\n\tTurn off");
            return builder.ToString();
        }
    }
}
