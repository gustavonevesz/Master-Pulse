using MasterPulse.Application.Dashboard;
using MasterPulse.Application.Play;

namespace MasterPulse.Tests.Play;

public sealed class PublishedTestimonialContentMapperTests
{
    [Fact]
    public void Map_PreservesPublishedTestimonialFields()
    {
        var id = Guid.NewGuid();
        var comment = new PublishedCommentDto(
            id,
            "Atendimento excelente e acolhedor.",
            new DateTime(2026, 8, 16),
            "Dra. Ana Exemplo",
            "Paciente Exemplo",
            10,
            9);

        var item = Assert.Single(PublishedTestimonialContentMapper.Map([comment], 40));

        Assert.Equal($"testimonial-{id:N}", item.Id);
        Assert.Equal(nameof(PlayContentType.Testimonial), item.Type);
        Assert.Equal(comment.Text, item.Body);
        Assert.Equal(comment.ProfessionalName, item.ProfessionalName);
        Assert.Equal(comment.PatientDisplayName, item.PatientDisplayName);
        Assert.Equal(10, item.NursingScore);
        Assert.Equal(9, item.MedicalScore);
        Assert.True(item.IsApprovedForPublicDisplay);
        Assert.Equal(40, item.Sequence);
    }
}
