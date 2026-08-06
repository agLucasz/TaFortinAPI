using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence.Configurations
{
    public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
    {
        public void Configure(EntityTypeBuilder<UserProfile> builder)
        {
            builder.ToTable("UserProfiles");

            builder.HasKey(u => u.UserProfileId);

            builder.Property(u => u.Document)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(u => u.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(u => u.BirthDate)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(u => u.Height)
                .IsRequired();

            builder.Property(u => u.CurrentWeight)
                .IsRequired();

            builder.Property(u => u.Address)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(u => u.Neighborhood)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.ZipCode)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(u => u.City)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.State)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(u => u.Gender)
                .IsRequired();

            builder.Property(u => u.ActivityLevel)
                .IsRequired();

            builder.Property(u => u.Goal)
                .IsRequired();

            builder.Property(u => u.CreatedDate)
                .IsRequired();

            builder.HasIndex(u => u.UserId)
                .IsUnique();

            builder.HasOne<User>()
                .WithOne()
                .HasForeignKey<UserProfile>(u => u.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}