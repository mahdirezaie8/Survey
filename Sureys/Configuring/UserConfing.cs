using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Surveys.Entities;

namespace Surveys.Configuring
{
    public class UserConfing : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.Password)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasMany(u => u.CreatedSurveys)
                .WithOne(u => u.CreatedByUser)
                .HasForeignKey(u => u.CreatedByUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(u => u.Votes)
                .WithOne(u => u.User)
                .HasForeignKey(u => u.UserId)
                .OnDelete(DeleteBehavior.Restrict);

                 builder.Property(u => u.Role).HasConversion<string>();
        }
    }
}
