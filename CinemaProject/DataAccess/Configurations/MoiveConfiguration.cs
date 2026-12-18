using CinemaProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaProject.Data.Configurations;

public sealed class MoiveConfiguration : IEntityTypeConfiguration<Moive>
{
    public void Configure(EntityTypeBuilder<Moive> builder)
    {
        builder.ToTable("Movies");

        builder.HasKey(movie => movie.Id);

        builder.Property(movie => movie.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(movie => movie.Discription)
            .HasColumnName("Description")
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(movie => movie.Price)
            .HasPrecision(18, 2);

        builder.Property(movie => movie.Status)
            .IsRequired();

        builder.Property(movie => movie.Date)
            .IsRequired();

        builder.Property(movie => movie.MainImage)
            .IsRequired()
            .HasMaxLength(2048);

        //builder.Property(movie => movie.SubImages)
            //.IsRequired();

        builder.HasOne(movie => movie.Category)
            .WithMany()
            .HasForeignKey(movie => movie.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(movie => movie.Cinema)
            .WithMany()
            .HasForeignKey(movie => movie.CinemaId)
            .OnDelete(DeleteBehavior.Restrict);

        // The singular navigation represents a primary actor; Actors is the full cast.
        builder.HasOne(movie => movie.Actor)
            .WithMany()
            .HasForeignKey("ActorId")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(movie => movie.Actors)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "MovieActor",
                actor => actor
                    .HasOne<Actor>()
                    .WithMany()
                    .HasForeignKey("ActorsId")
                    .OnDelete(DeleteBehavior.Cascade),
                movie => movie
                    .HasOne<Moive>()
                    .WithMany()
                    .HasForeignKey("MoviesId")
                    .OnDelete(DeleteBehavior.Cascade),
                join =>
                {
                    join.ToTable("MovieActors");
                    join.HasKey("MoviesId", "ActorsId");
                });
    }
}
