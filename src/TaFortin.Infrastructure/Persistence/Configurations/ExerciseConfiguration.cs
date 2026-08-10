using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence.Configurations
{
    public class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
    {
        public void Configure(EntityTypeBuilder<Exercise> builder)
        {
            builder.ToTable("Exercises");

            builder.HasKey(x => x.ExerciseId);

            builder.Property(x => x.ExternalId)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Source)
                .IsRequired();

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(120);

            builder.Property(x => x.Description)
                .IsRequired();

            builder.Property(x => x.MuscleGroup)
                .IsRequired();

            builder.Property(x => x.GifUrl)
                .HasMaxLength(500);

            builder.Property(x => x.Active)
                .IsRequired();

            builder.Property(x => x.CreatedDate)
                .IsRequired();

            builder.Property(x => x.LastSyncedDate);

            builder.HasIndex(x => new { x.ExternalId, x.Source })
                .IsUnique();
        }
    }
}
