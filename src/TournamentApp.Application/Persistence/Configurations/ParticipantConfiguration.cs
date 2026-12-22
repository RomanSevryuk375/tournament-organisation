using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TournamentApp.Domain.Models;

namespace TournamentApp.Application.Persistence.Configurations;

internal class ParticipantConfiguration : IEntityTypeConfiguration<Participant>
{
    public void Configure(EntityTypeBuilder<Participant> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasMaxLength(Participant.MAX_NAME_LENGTH)
            .IsRequired();
        builder.Property(x => x.Email)
            .HasMaxLength(Participant.MAX_EMAIL_LENGTH)
            .IsRequired(false);
        builder.Property(x => x.Phone)
            .HasMaxLength(Participant.MAX_PHONE_LENGTH)
            .IsRequired(false);
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasMany(x => x.TournamentParticipants)
            .WithOne(x => x.Participant)
            .HasForeignKey(x => x.ParticipantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.HomeMatches)
            .WithOne(x => x.HomeParticipant)
            .HasForeignKey(x => x.HomeParticipantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.AwayMatches)
            .WithOne(x => x.AwayParticipant)
            .HasForeignKey(x => x.AwayParticipantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(x => x.TournamentParticipants)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Navigation(x => x.HomeMatches)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Navigation(x => x.AwayMatches)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(p => p.Email).IsUnique()
            .HasFilter("[Email] IS NOT NULL");

        builder.HasIndex(p => p.Phone).IsUnique()
            .HasFilter("[Phone] IS NOT NULL");
    }
}
