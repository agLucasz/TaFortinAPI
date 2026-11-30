using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence.Configurations
{
    public class FoodLogConfiguration : IEntityTypeConfiguration<FoodLog>
    {
        public void Configure(EntityTypeBuilder<FoodLog> builder)
        {
            builder.ToTable("FoodLogs");

            builder.HasKey(f => f.FoodLogId);

            builder.Property(f => f.MealType)
                .IsRequired();

            builder.Property(f => f.Quantity)
                .IsRequired()
                .HasPrecision(7, 2);

            builder.Property(f => f.Date)
                .IsRequired();

            builder.Property(f => f.CreatedDate)
                .IsRequired();

            builder.HasIndex(f => new { f.UserId, f.Date });

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Food>()
                .WithMany()
                .HasForeignKey(f => f.FoodId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
