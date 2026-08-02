using MasterPulse.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterPulse.Infrastructure.Persistence;

public sealed class SurveyResponseConfiguration : IEntityTypeConfiguration<SurveyResponse>
{
    public void Configure(EntityTypeBuilder<SurveyResponse> builder)
    {
        builder.ToTable("SurveyResponses", table =>
        {
            table.HasCheckConstraint("CK_SurveyResponses_NursingScore", "NursingScore BETWEEN 0 AND 10");
            table.HasCheckConstraint("CK_SurveyResponses_MedicalScore", "MedicalScore BETWEEN 0 AND 10");
        });

        builder.HasKey(response => response.Id);
        builder.Property(response => response.SourceHash).HasMaxLength(64).IsRequired();
        builder.HasIndex(response => response.SourceHash).IsUnique();
        builder.Property(response => response.NurseName).HasMaxLength(200).IsRequired();
        builder.Property(response => response.ProfessionalName).HasMaxLength(200).IsRequired();
        builder.Property(response => response.PatientDisplayName).HasMaxLength(200);
        builder.Property(response => response.OriginalComment).HasMaxLength(280);
        builder.Property(response => response.NormalizedComment).HasMaxLength(280);
        builder.Property(response => response.CommentDecision).HasConversion<string>().HasMaxLength(64).IsRequired();
        builder.Property(response => response.DecisionReason).HasMaxLength(100);
    }
}
