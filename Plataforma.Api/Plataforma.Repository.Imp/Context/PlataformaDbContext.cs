using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Plataforma.Entity.Entities;
using System.Diagnostics.CodeAnalysis;

namespace Plataforma.Repository.Imp.Context
{
    public class PlataformaDbContext : DbContext
    {
        private static readonly ILoggerFactory _loggerFactory = LoggerFactory.Create(x => x.AddConsole());

        public DbSet<Escola> Escolas { get; set; }
        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Parcela> Parcelas { get; set; }

        private readonly string? _connectionString;

        public PlataformaDbContext(IConfiguration configuration, [NotNull] DbContextOptions<PlataformaDbContext> options) : base(options)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");

            // Só configurar timeout se não for InMemory
            if (_connectionString != null && !_connectionString.Contains("InMemory"))
            {
                Database.SetCommandTimeout(TimeSpan.FromMinutes(10));
            }
        }

        public void DetachObject<T>(T obj) where T : class
        {
            var entry = Entry(obj);
            entry.State = EntityState.Detached;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured)
                return;

            optionsBuilder.EnableSensitiveDataLogging();
            optionsBuilder.UseLoggerFactory(_loggerFactory);
            
            if (_connectionString != null)
            {
                optionsBuilder.UseSqlServer(new SqlConnection(_connectionString));
            }

            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PlataformaDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
