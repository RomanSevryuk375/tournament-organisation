using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Persistence.Configurations;

internal class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasMaxLength(Country.MAX_NAME_LENGTH)
            .IsRequired();

        builder.HasMany(x => x.Leagues)
            .WithOne(x => x.Country)
            .HasForeignKey(x => x.CountryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Leagues)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
