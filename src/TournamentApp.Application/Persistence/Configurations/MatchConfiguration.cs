using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Persistence.Configurations;

internal class MatchConfiguration : IEntityTypeConfiguration<Match>
{
    public void Configure(EntityTypeBuilder<Match> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TournamentId).IsRequired();
        builder.Property(x => x.HomeParticipantId).IsRequired();
        builder.Property(x => x.AwayParticipantId).IsRequired();
        builder.Property(x => x.HomeScore).IsRequired(false);
        builder.Property(x => x.AwayScore).IsRequired(false);
        builder.Property(x => x.PlayedAt).IsRequired(false);
        builder.Property(x => x.IsCompleted).IsRequired();
        builder.Property(x => x.Type)
            .HasConversion<int>()
            .HasDefaultValue(Domain.Enums.MatchType.Group)
            .IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.Ignore(x => x.Result);
    }
}
