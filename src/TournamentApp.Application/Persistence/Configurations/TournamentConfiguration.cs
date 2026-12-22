using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TournamentApp.Domain.Models.Tournaments;

namespace TournamentApp.Application.Persistence.Configurations;

internal sealed class TournamentConfiguration : IEntityTypeConfiguration<Tournament>
{
    public void Configure(EntityTypeBuilder<Tournament> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasMaxLength(Tournament.MAX_NAME_LENGTH)
            .IsRequired();
        builder.Property(x => x.StartDate).IsRequired();
        builder.Property(x => x.Type)
            .HasConversion<int>()
            .IsRequired();
        builder.Property(x => x.Gender)
            .HasConversion<int>()
            .IsRequired();
        builder.Property(x => x.MatchesPerOpponent)
            .HasDefaultValue(1)
            .IsRequired();
        builder.Property(x => x.PlayoffMatchesPerRound)
            .HasDefaultValue(1)
            .IsRequired();
        builder.Property(x => x.IsCompleted).IsRequired();
        builder.Property(x => x.PlayoffGenerated).IsRequired();
        builder.Property(x => x.HasThirdPlaceMatch).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.Ignore(x => x.HasStarted);

        builder.HasOne(t => t.Winner)
            .WithMany()
            .HasForeignKey(t => t.WinnerId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(x => x.TournamentParticipants)
            .WithOne(x => x.Tournament)
            .HasForeignKey(x => x.TournamentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Matches)
            .WithOne(x => x.Tournament)
            .HasForeignKey(x => x.TournamentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.TournamentParticipants)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Navigation(x => x.Matches)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
