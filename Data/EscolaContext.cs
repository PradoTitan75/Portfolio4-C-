using Microsoft.EntityFrameworkCore;
using PortfolioComercial.Models;

namespace PortfolioComercial.Data
{
    public class EscolaContext : DbContext
    {
        public DbSet<Aluno> Alunos { get; set; }

        // String de conexão — será configurada pela tela de configurações
        public static string ConnectionString { get; set; } =
            "Server=localhost;Database=Escola;Uid=root;Pwd=;";

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                ConnectionString,
                ServerVersion.AutoDetect(ConnectionString),
                options => options.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null)
            );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Aluno>(entity =>
            {
                entity.HasKey(a => a.Id);

                entity.Property(a => a.Nome)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(a => a.Nota)
                    .HasPrecision(5, 2);
            });
        }
    }
}
