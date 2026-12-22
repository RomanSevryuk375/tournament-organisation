using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Persistence.Configurations;

internal class LeagueConfiguration : IEntityTypeConfiguration<League>
{
    public void Configure(EntityTypeBuilder<League> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasMaxLength(League.MAX_NAME_LENGTH)
            .IsRequired();
        builder.Property(x => x.CountryId).IsRequired();
        builder.Property(x => x.Gender)
            .HasConversion<int>()
            .IsRequired();

        builder.HasMany(x => x.Teams)
            .WithOne(x => x.League)
            .HasForeignKey(x => x.LeagueId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Teams)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
