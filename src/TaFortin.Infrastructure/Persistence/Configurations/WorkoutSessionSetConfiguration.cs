using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence.Configurations
{
    public class WorkoutSessionSetConfiguration : IEntityTypeConfiguration<WorkoutSessionSet>
    {
        public void Configure(EntityTypeBuilder<WorkoutSessionSet> builder)
        {
            builder.ToTable("WorkoutSessionSets");

            builder.HasKey(w => w.WorkoutSessionSetId);

            builder.Property(w => w.SetNumber)
                .IsRequired();

            builder.Property(w => w.ActualReps)
                .IsRequired();

            builder.Property(w => w.ActualWeight)
                .IsRequired()
                .HasPrecision(6, 2);


            builder.HasIndex(w => new { w.WorkoutSessionExerciseId, w.SetNumber })
                .IsUnique();

            builder.HasOne<WorkoutSessionExercise>()
                .WithMany()
                .HasForeignKey(w => w.WorkoutSessionExerciseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
