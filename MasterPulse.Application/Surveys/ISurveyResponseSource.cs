namespace MasterPulse.Application.Surveys;

public interface ISurveyResponseSource
{
    Task<IReadOnlyCollection<RawSurveyResponse>> GetResponsesAsync(
        CancellationToken cancellationToken);
}
