using Microsoft.EntityFrameworkCore;
using AvaliacaoQuestor.Models;

namespace AvaliacaoQuestor.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Banco> Bancos { get; set; }
        public DbSet<Boleto> Boletos { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Boleto>()
                .Property(b => b.Valor)
                .HasPrecision(18, 2);

            base.OnModelCreating(modelBuilder);
        }
    }
}
