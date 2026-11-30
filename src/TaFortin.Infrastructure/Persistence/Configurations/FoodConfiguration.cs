using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaFortin.Domain.Entities;
using TaFortin.Infrastructure.Persistence.Seeds;

namespace TaFortin.Infrastructure.Persistence.Configurations
{
    public class FoodConfiguration : IEntityTypeConfiguration<Food>
    {
        public void Configure(EntityTypeBuilder<Food> builder)
        {
            builder.ToTable("Foods");

            builder.HasKey(x => x.FoodId);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(120);

            builder.Property(x => x.SearchName)
                .IsRequired()
                .HasMaxLength(120);

            builder.Property(x => x.Calories)
                .IsRequired()
                .HasPrecision(7, 2);

            builder.Property(x => x.Protein)
                .IsRequired()
                .HasPrecision(7, 2);

            builder.Property(x => x.Carbohydrates)
                .IsRequired()
                .HasPrecision(7, 2);

            builder.Property(x => x.Fat)
                .IsRequired()
                .HasPrecision(7, 2);

            builder.Property(x => x.Active)
                .IsRequired();

            builder.Property(x => x.CreatedDate)
                .IsRequired();

            builder.HasIndex(x => x.SearchName);

            builder.HasData(FoodSeed.Foods);
        }
    }
}
