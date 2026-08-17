using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence.Configurations
{
    public class WorkoutExerciseConfiguration : IEntityTypeConfiguration<WorkoutExercise>
    {
        public void Configure(EntityTypeBuilder<WorkoutExercise> builder)
        {
            builder.ToTable("WorkoutExercises");

            builder.HasKey(w => w.WorkoutExerciseId);

            builder.Property(w => w.Sequence)
                .IsRequired();

            builder.HasIndex(w => new { w.WorkoutId, w.Sequence })
                .IsUnique();

            builder.HasOne<Workout>()
                .WithMany()
                .HasForeignKey(w => w.WorkoutId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Exercise>()
                .WithMany()
                .HasForeignKey(w => w.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
