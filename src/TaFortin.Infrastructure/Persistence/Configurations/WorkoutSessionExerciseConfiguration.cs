using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence.Configurations
{
    public class WorkoutSessionExerciseConfiguration : IEntityTypeConfiguration<WorkoutSessionExercise>
    {
        public void Configure(EntityTypeBuilder<WorkoutSessionExercise> builder)
        {
            builder.ToTable("WorkoutSessionExercises");

            builder.HasKey(w => w.WorkoutSessionExerciseId);

            builder.Property(w => w.Sequence)
                .IsRequired();

            builder.HasIndex(w => new { w.WorkoutSessionId, w.Sequence })
               .IsUnique();

            builder.HasOne<WorkoutSession>()
                .WithMany()
                .HasForeignKey(w => w.WorkoutSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Exercise>()
                .WithMany()
                .HasForeignKey(w => w.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
