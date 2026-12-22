using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Persistence.Configurations;

internal class TeamConfiguration : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasMaxLength(Team.MAX_NAME_LENGTH)
            .IsRequired();
        builder.Property(x => x.Stars)
            .HasPrecision(2, 1)
            .IsRequired();
        builder.Property(x => x.LeagueId).IsRequired();
    }
}
