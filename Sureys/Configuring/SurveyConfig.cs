using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Surveys.Entities;

namespace Surveys.Configuring
{
    public class SurveyConfig : IEntityTypeConfiguration<Survey>
    {
        public void Configure(EntityTypeBuilder<Survey> builder)
        {
            builder.Property(s => s.Title)
                .IsRequired()
                .HasMaxLength(250);

            builder.HasOne(s => s.CreatedByUser)
                .WithMany(s => s.CreatedSurveys)
                .HasForeignKey(s => s.CreatedByUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(s => s.Questions)
                .WithOne(s => s.Survey)
                .HasForeignKey(s => s.SurveyId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
