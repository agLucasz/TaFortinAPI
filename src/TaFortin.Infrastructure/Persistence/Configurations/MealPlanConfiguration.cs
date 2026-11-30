using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence.Configurations
{
    public class MealPlanConfiguration : IEntityTypeConfiguration<MealPlan>
    {
        public void Configure(EntityTypeBuilder<MealPlan> builder)
        {
            builder.ToTable("MealPlans");

            builder.HasKey(m => m.MealPlanId);

            builder.Property(m => m.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(m => m.CalorieTarget)
                .IsRequired();

            builder.Property(m => m.ProteinTarget)
                .IsRequired();

            builder.Property(m => m.CarbohydrateTarget)
                .IsRequired();

            builder.Property(m => m.FatTarget)
                .IsRequired();

            builder.Property(m => m.Active)
                .IsRequired();

            builder.Property(m => m.CreatedDate)
                .IsRequired();

            // Cada usuário tem no máximo um plano alimentar ativo.
            builder.HasIndex(m => m.UserId)
                .IsUnique()
                .HasFilter("\"Active\" = true");

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
