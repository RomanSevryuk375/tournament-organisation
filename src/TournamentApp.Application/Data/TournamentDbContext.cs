using Microsoft.EntityFrameworkCore;
using TournamentApp.Domain.Models;
using TournamentApp.Domain.Models.Tournaments;

namespace TournamentApp.Application.Data
{
    public class TournamentDbContext(DbContextOptions<TournamentDbContext> options)
        : DbContext(options)
    {
        public DbSet<Tournament> Tournaments { get; set; }
        public DbSet<Participant> Participants { get; set; }
        public DbSet<Participant> TournamentParticipants { get; set; }
        public DbSet<Match> Matches { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<League> Leagues { get; set; }
        public DbSet<Team> Teams { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Participant>()
                .HasKey(tp => new { tp.TournamentId, tp.ParticipantId });

            modelBuilder.Entity<Participant>()
                .HasOne(tp => tp.Tournament)
                .WithMany(t => t.TournamentParticipants)
                .HasForeignKey(tp => tp.TournamentId);

            modelBuilder.Entity<Participant>()
                .HasOne(tp => tp.Participant)
                .WithMany(p => p.TournamentParticipants)
                .HasForeignKey(tp => tp.ParticipantId);

            modelBuilder.Entity<Match>()
                .HasOne(m => m.Tournament)
                .WithMany(t => t.Matches)
                .HasForeignKey(m => m.TournamentId);

            modelBuilder.Entity<Match>()
                .HasOne(m => m.HomeParticipant)
                .WithMany(p => p.HomeMatches)
                .HasForeignKey(m => m.HomeParticipantId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Match>()
                .HasOne(m => m.AwayParticipant)
                .WithMany(p => p.AwayMatches)
                .HasForeignKey(m => m.AwayParticipantId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Tournament>()
                .HasOne(t => t.Winner)
                .WithMany()
                .HasForeignKey(t => t.WinnerId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<League>()
                .HasOne(l => l.Country)
                .WithMany(c => c.Leagues)
                .HasForeignKey(l => l.CountryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Team>()
                .HasOne(t => t.League)
                .WithMany(l => l.Teams)
                .HasForeignKey(t => t.LeagueId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Team>()
                .Property(t => t.Stars)
                .HasPrecision(2, 1);

            modelBuilder.Entity<Participant>()
                .HasIndex(p => p.Email)
                .IsUnique()
                .HasFilter("[Email] IS NOT NULL");

            modelBuilder.Entity<Participant>()
                .HasIndex(p => p.Phone)
                .IsUnique()
                .HasFilter("[Phone] IS NOT NULL");
        }
    }
}