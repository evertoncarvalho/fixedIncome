using FixedIncomeManager.Persistence;

namespace FixedIncomeManager.Commands
{
    public class FillDataBase : ICommand<string>
    {
        private readonly Manager _manager;
        private readonly AppDbContext _sqlite;
        public FillDataBase(Manager manager)
        {
            _manager = manager;
            _sqlite = new AppDbContext();
        }
        public bool Available { get { return true; } }
        public string Name { get { return "fill-database"; } }
        public string Usage { get { return Name; } }
        public string Discription { get { return "Import csv to sqlite database."; } }
        public async Task<object> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
            => await ExecuteTypedAsync(args, cancellationToken);
        public async Task<string> ExecuteTypedAsync(string[] args, CancellationToken cancellationToken = default)
        {
            DataSource sqlite = DataSource.Instance;
            sqlite.Drop();
            sqlite.FillBonds(_manager.Get());
            return "ok";
        }
    }
}
