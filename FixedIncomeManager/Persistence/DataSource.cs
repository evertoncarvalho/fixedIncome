using FixedIncomeManager.Models;

namespace FixedIncomeManager.Persistence
{
    public sealed class DataSource
    {
        private static Lazy<DataSource> _lazy = new Lazy<DataSource>(() => new DataSource());
        public static DataSource Instance = _lazy.Value;
        private DataSource()
        {
            using var sqlite = new AppDbContext();
            sqlite.Database.EnsureCreated();
        }
        /*
            using SeuProjeto.Models;
            using SeuProjeto.Persistence;

            using (var db = new AppDbContext())
            {
               // Cria o arquivo banco.db e as tabelas se ainda não existirem
               db.Database.Migrate();

               // SALVAR
               var novoProduto = new Produto { Nome = "Teclado", Preco = 150.00m };
               db.Produtos.Add(novoProduto);
               db.SaveChanges();

               // LER
               var todosProdutos = db.Produtos.ToList();

               // ATUALIZAR
               var item = db.Produtos.FirstOrDefault(p => p.Id == 1);
               if (item != null)
               {
                   item.Preco = 180.00m;
                   db.SaveChanges();
               }

               // DELETAR
               if (item != null)
               {
                   db.Produtos.Remove(item);
                   db.SaveChanges();
               }
            }
        */
        public void Drop()
        {
            throw new NotImplementedException();
        }

        public void FillBonds(List<FixedIncomeModel> fixedIncomeModels)
        {
            throw new NotImplementedException();
        }

        public void Insert(string name, double capital, DateTime hiring, string broker,
            double remuneration, FixedIncomeIndexer indexer, FixedIncomeRateType rateType,
            FixedIncomeType type, DateTime expiration)
        {
            Insert(new FixedIncomeModel(name, capital, hiring, broker, remuneration,
                indexer, rateType, type, expiration));
        }
        public void Insert(FixedIncomeModel bond)
        {
            using var sqlite = new AppDbContext();
            sqlite.Bonds.Add(bond);
            sqlite.SaveChanges();
        }
        public IEnumerable<FixedIncomeModel> GetBonds()
        {
            using var sqlite = new AppDbContext();
            return sqlite.Bonds.ToList();
        }
    }
}
