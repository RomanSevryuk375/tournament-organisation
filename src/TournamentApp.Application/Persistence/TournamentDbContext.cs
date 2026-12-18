using Microsoft.EntityFrameworkCore;
using TournamentApp.Domain.Models;
using TournamentApp.Domain.Models.Tournaments;

namespace TournamentApp.Application.Persistence;

public sealed class TournamentDbContext(DbContextOptions<TournamentDbContext> options)
    : DbContext(options)
{
    public DbSet<Tournament> Tournaments => Set<Tournament>();
    public DbSet<Participant> Participants => Set<Participant>();
    public DbSet<TournamentParticipant> TournamentParticipants => Set<TournamentParticipant>();
    public DbSet<Match> Matches => Set<Match>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<League> Leagues => Set<League>();
    public DbSet<Team> Teams => Set<Team>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TournamentDbContext).Assembly);
    }
    //UPDATE Tournaments SET Name = FORMAT(StartDate, 'dd.MM.yyyy') WHERE Name IS NULL не забыть перед миграцией 
}