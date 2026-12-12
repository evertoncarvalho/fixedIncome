namespace FixedIncomeManager.Commands
{
    public interface ICommand
    {
        public bool Available { get; }
        public string Name { get; }
        public string Usage { get; }
        public string Discription { get; }
        public Task<string> ExecuteAsync(string[] args, CancellationToken cancellationToken = default);
    }
}
