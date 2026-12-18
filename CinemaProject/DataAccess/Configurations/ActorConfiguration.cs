using CinemaProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaProject.Data.Configurations;

public sealed class ActorConfiguration : IEntityTypeConfiguration<Actor>
{
    public void Configure(EntityTypeBuilder<Actor> builder)
    {
        builder.ToTable("Actors");

        builder.HasKey(actor => actor.Id);

        builder.Property(actor => actor.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(actor => actor.Image)
            .IsRequired()
            .HasMaxLength(2048);
    }
}
