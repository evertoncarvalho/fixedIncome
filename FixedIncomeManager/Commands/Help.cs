using System.Text;

namespace FixedIncomeManager.Commands
{
    public class Help : ICommand<string>
    {
        private readonly IEnumerable<ICommandBase> _commands;
        public Help(IEnumerable<ICommandBase> commands)
        {
            _commands = commands;
        }
        public bool Available { get { return true; } }
        public string Name { get { return "help"; } }
        public string Usage { get { return Name; } }
        public string Discription { get { return "List all commands."; } }
        public async Task<object> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
            => await ExecuteTypedAsync(args, cancellationToken);
        public async Task<string> ExecuteTypedAsync(string[] args, CancellationToken cancellationToken = default)
        {
            StringBuilder builder = new StringBuilder();
            foreach (var item in _commands.OrderBy(x => x.Name))
            {
                builder.AppendFormat($"{item.Name,-12}\r\n\t{item.Discription}\r\n\tUsage: {item.Usage}\r\n");
            }
            builder.AppendFormat($"{"exit",-12}\r\n\tTurn off");
            return builder.ToString();
        }
    }
}
