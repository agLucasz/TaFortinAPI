using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence.Configurations
{
    public class MealConfiguration : IEntityTypeConfiguration<Meal>
    {
        public void Configure(EntityTypeBuilder<Meal> builder)
        {
            builder.ToTable("Meals");

            builder.HasKey(m => m.MealId);

            builder.Property(m => m.MealType)
                .IsRequired();

            builder.Property(m => m.Time);

            builder.HasIndex(m => new { m.MealPlanId, m.MealType })
                .IsUnique();

            builder.HasOne<MealPlan>()
                .WithMany()
                .HasForeignKey(m => m.MealPlanId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
