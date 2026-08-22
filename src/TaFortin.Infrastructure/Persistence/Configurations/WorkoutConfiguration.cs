using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence.Configurations
{
    public class WorkoutConfiguration : IEntityTypeConfiguration<Workout>
    {
        public void Configure(EntityTypeBuilder<Workout> builder)
        {
            builder.ToTable("Workouts");

            builder.HasKey(w => w.WorkoutId);

            builder.Property(w => w.Name)
                .IsRequired()
                .HasMaxLength(300);

            builder.Property(w => w.Description)
                .HasMaxLength(500);

            builder.Property(w => w.Active)
                .IsRequired();

            builder.Property(w => w.CreatedDate)
                .IsRequired();

            builder.HasIndex(w => w.UserId);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
