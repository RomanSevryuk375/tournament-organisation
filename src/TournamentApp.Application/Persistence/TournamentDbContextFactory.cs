using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TournamentApp.Application.Persistence;

public sealed class TournamentDbContextFactory : IDesignTimeDbContextFactory<TournamentDbContext>
{
    private const string DefaultConnectionString =
        "Server=(localdb)\\MSSQLLocalDB;Database=TournamentApp;Trusted_Connection=True;TrustServerCertificate=true;MultipleActiveResultSets=true";

    public TournamentDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            connectionString = DefaultConnectionString;
        }

        var optionsBuilder = new DbContextOptionsBuilder<TournamentDbContext>();
        optionsBuilder.UseSqlServer(
            connectionString,
            sqlOptions => sqlOptions.MigrationsAssembly(typeof(TournamentDbContext).Assembly.FullName));

        return new TournamentDbContext(optionsBuilder.Options);
    }
}
