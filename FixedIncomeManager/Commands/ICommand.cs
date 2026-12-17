namespace FixedIncomeManager.Commands
{
    public interface ICommandBase
    {
        public bool Available { get; }
        public string Name { get; }
        public string Usage { get; }
        public string Discription { get; }
        public Task<object> ExecuteAsync(string[] args, CancellationToken cancellationToken = default);
    }
    public interface ICommand<Result> : ICommandBase
    {
        public Task<Result> ExecuteTypedAsync(string[] args, CancellationToken cancellationToken = default);
    }
}
