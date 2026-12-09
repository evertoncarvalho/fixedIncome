using Microsoft.EntityFrameworkCore;

namespace FixedIncomeManager.Persistence
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=fixedIncome.db"); //TODO deixar no config
        }
        /*
         * using SeuProjeto.Models;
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
    }
}
