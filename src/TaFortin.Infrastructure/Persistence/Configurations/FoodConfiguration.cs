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

            builder.Property(x => x.Source)
                .IsRequired();

            builder.Property(x => x.ExternalId)
                .HasMaxLength(50);

            builder.HasIndex(x => x.SearchName);

            builder.HasIndex(x => x.UserId);

            // Um produto do Open Food Facts é importado uma única vez.
            builder.HasIndex(x => new { x.Source, x.ExternalId })
                .IsUnique()
                .HasFilter("\"ExternalId\" IS NOT NULL");

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(FoodSeed.Foods);
        }
    }
}
