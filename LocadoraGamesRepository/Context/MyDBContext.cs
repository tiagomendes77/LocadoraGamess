using LocadoraGamesDomain;
using LocadoraGamesRepository.Mapping;
using Microsoft.EntityFrameworkCore;

namespace LocadoraGamesRepository.Context
{
    public class MyDBContext : DbContext
    {
        public DbSet<Cliente> Cliente { get; set; }
        public DbSet<Funcionario> Funcionario { get; set; }
        public DbSet<Produto> Produto { get; set; }
        public DbSet<Locacao> Locacao { get; set; }
        public DbSet<ItemLocacao> ItemLocacao { get; set; }

        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Cliente>(new ClienteMap().Configure);
            modelBuilder.Entity<Funcionario>(new FuncionarioMap().Configure);
            modelBuilder.Entity<Produto>(new ProdutoMap().Configure);
            modelBuilder.Entity<Locacao>(new LocacaoMap().Configure);
            modelBuilder.Entity<ItemLocacao>(new ItemLocacaoMap().Configure);
        }
    }
}
