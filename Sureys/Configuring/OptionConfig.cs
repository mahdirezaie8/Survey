using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Surveys.Entities;

namespace Surveys.Configuring
{
    public class OptionConfig : IEntityTypeConfiguration<Option>
    {
        public void Configure(EntityTypeBuilder<Option> builder)
        {
            builder.Property(o => o.Text)
                 .IsRequired()
                 .HasMaxLength(250);

            builder.HasOne(o => o.Question)
                .WithMany(o => o.Options)
                .HasForeignKey(o => o.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(o => o.Votes)
                .WithOne(o => o.Option)
                .HasForeignKey(o => o.OptionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
