using MasterPulse.Application.Dashboard;

namespace MasterPulse.Application.Play;

public static class PublishedTestimonialContentMapper
{
    public static IReadOnlyList<RawPlayContentItem> Map(
        IEnumerable<PublishedCommentDto> comments,
        int firstSequence = 100)
    {
        ArgumentNullException.ThrowIfNull(comments);

        return comments.Select((comment, index) => new RawPlayContentItem
        {
            Id = $"testimonial-{comment.SurveyResponseId:N}",
            Type = nameof(PlayContentType.Testimonial),
            Eyebrow = "HISTÓRIA REAL",
            Title = "Uma experiência compartilhada",
            Body = comment.Text,
            ProfessionalName = comment.ProfessionalName,
            PatientDisplayName = comment.PatientDisplayName,
            NursingScore = comment.NursingScore,
            MedicalScore = comment.MedicalScore,
            IsActive = true,
            IsApprovedForPublicDisplay = true,
            Sequence = firstSequence + index,
            DurationSeconds = 18
        }).ToArray();
    }
}
