using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaFortin.Domain.Entities;
using TaFortin.Infrastructure.Persistence.Seeds;

namespace TaFortin.Infrastructure.Persistence.Configurations
{
    public class FoodServingConfiguration : IEntityTypeConfiguration<FoodServing>
    {
        public void Configure(EntityTypeBuilder<FoodServing> builder)
        {
            builder.ToTable("FoodServings");

            builder.HasKey(s => s.FoodServingId);

            builder.Property(s => s.Description)
                .IsRequired()
                .HasMaxLength(60);

            builder.Property(s => s.Quantity)
                .IsRequired()
                .HasPrecision(7, 2);

            builder.HasIndex(s => s.FoodId);

            builder.HasOne<Food>()
                .WithMany()
                .HasForeignKey(s => s.FoodId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(FoodSeed.Servings);
        }
    }
}
