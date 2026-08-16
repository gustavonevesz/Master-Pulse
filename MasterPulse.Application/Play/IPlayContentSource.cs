namespace MasterPulse.Application.Play;

public interface IPlayContentSource
{
    Task<IReadOnlyCollection<RawPlayContentItem>> GetContentAsync(
        CancellationToken cancellationToken);
}
