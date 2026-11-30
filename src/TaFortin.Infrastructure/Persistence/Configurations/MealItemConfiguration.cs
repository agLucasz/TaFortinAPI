using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence.Configurations
{
    public class MealItemConfiguration : IEntityTypeConfiguration<MealItem>
    {
        public void Configure(EntityTypeBuilder<MealItem> builder)
        {
            builder.ToTable("MealItems");

            builder.HasKey(m => m.MealItemId);

            builder.Property(m => m.Quantity)
                .IsRequired()
                .HasPrecision(7, 2);

            builder.HasIndex(m => m.MealId);

            builder.HasOne<Meal>()
                .WithMany()
                .HasForeignKey(m => m.MealId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Food>()
                .WithMany()
                .HasForeignKey(m => m.FoodId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
