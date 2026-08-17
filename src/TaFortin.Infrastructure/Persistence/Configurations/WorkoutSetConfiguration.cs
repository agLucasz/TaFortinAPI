using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence.Configurations
{
    public class WorkoutSetConfiguration : IEntityTypeConfiguration<WorkoutSet>
    {
        public void Configure(EntityTypeBuilder<WorkoutSet> builder)
        {
            builder.ToTable("WorkoutSets");

            builder.HasKey(w => w.WorkoutSetId);

            builder.Property(w => w.SetNumber)
                .IsRequired();

            builder.Property(w => w.Reps) 
                .IsRequired();

            builder.Property(w => w.TargetWeight)
                .IsRequired()
                .HasPrecision(6, 2);

            builder.Property(w => w.RestDuration)
                .IsRequired();

            builder.HasIndex(w => new { w.WorkoutExerciseId, w.SetNumber })
                .IsUnique();

            builder.HasOne<WorkoutExercise>()
                .WithMany()
                .HasForeignKey(w => w.WorkoutExerciseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

