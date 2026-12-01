using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence.Configurations
{
    public class WaterLogConfiguration : IEntityTypeConfiguration<WaterLog>
    {
        public void Configure(EntityTypeBuilder<WaterLog> builder)
        {
            builder.ToTable("WaterLogs");

            builder.HasKey(w => w.WaterLogId);

            builder.Property(w => w.Amount)
                .IsRequired();

            builder.Property(w => w.Date)
                .IsRequired();

            builder.Property(w => w.CreatedDate)
                .IsRequired();

            builder.HasIndex(w => new { w.UserId, w.Date });

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
