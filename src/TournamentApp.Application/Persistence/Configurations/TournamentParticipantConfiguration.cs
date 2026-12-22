using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TournamentApp.Domain.Models.Tournaments;

namespace TournamentApp.Application.Persistence.Configurations;

internal class TournamentParticipantConfiguration : IEntityTypeConfiguration<TournamentParticipant>
{
    public void Configure(EntityTypeBuilder<TournamentParticipant> builder)
    {
        builder.HasKey(x => new { x.TournamentId, x.ParticipantId });

        builder.Property(x => x.TeamName)
            .HasMaxLength(TournamentParticipant.MAX_TEAM_NAME_LENGTH)
            .IsRequired(false);
        builder.Property(x => x.JoinedAt).IsRequired();
    }
}
