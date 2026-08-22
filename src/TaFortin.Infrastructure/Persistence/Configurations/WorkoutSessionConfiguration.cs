using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence.Configurations
{
    public class WorkoutSessionConfiguration : IEntityTypeConfiguration<WorkoutSession>
    {
        public void Configure(EntityTypeBuilder<WorkoutSession> builder)
        {
            builder.ToTable("WorkoutSessions");

            builder.HasKey(w => w.WorkoutSessionId);
            
            builder.Property(w => w.StartedAt)
                .IsRequired();

            builder.Property(w => w.FinishedAt);

            builder.Property(w => w.Status);

            builder.HasIndex(w => w.UserId);

            builder.HasIndex(w => w.WorkoutId);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Workout>()
                .WithMany()
                .HasForeignKey(w => w.WorkoutId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

