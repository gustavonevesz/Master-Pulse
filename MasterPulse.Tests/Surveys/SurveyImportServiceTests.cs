using MasterPulse.Application.Comments;
using MasterPulse.Application.Surveys;
using MasterPulse.Domain.Comments;
using MasterPulse.Domain.Entities;

namespace MasterPulse.Tests.Surveys;

public sealed class SurveyImportServiceTests
{
    [Fact]
    public async Task ImportAsync_ImportsUniqueResponsesAndIgnoresDuplicatesInSameBatch()
    {
        var first = CreateRaw(2, "Equipe excelente e atenciosa.");
        var duplicate = first with { SourceRowNumber = 3 };
        var second = CreateRaw(4, "Atendimento ótimo e muito cuidadoso.", respondedAt: new DateTime(2026, 6, 17));
        var repository = new InMemoryRepository();
        var service = CreateService([first, duplicate, second], repository);

        var result = await service.ImportAsync(CancellationToken.None);

        Assert.Equal(3, result.ReadCount);
        Assert.Equal(2, result.ImportedCount);
        Assert.Equal(1, result.DuplicateCount);
        Assert.Equal(2, result.Decisions[nameof(CommentDecision.Published)]);
        Assert.Equal(2, repository.Responses.Count);
        Assert.Equal(2, repository.Responses.Select(response => response.SourceHash).Distinct().Count());
    }

    [Fact]
    public async Task ImportAsync_DoesNotImportResponseAlreadyInRepository()
    {
        var raw = CreateRaw(2, "Equipe excelente e atenciosa.");
        var existing = new SurveyResponse { SourceHash = SurveyResponseSourceHash.Create(raw) };
        var repository = new InMemoryRepository([existing]);
        var service = CreateService([raw], repository);

        var result = await service.ImportAsync(CancellationToken.None);

        Assert.Equal(0, result.ImportedCount);
        Assert.Equal(1, result.DuplicateCount);
        Assert.Single(repository.Responses);
    }

    [Fact]
    public async Task ImportAsync_DiscardsBlockedCommentAndPatientNameButNeverPersistsCpf()
    {
        var raw = CreateRaw(2,
            "Equipe excelente. Meu CPF é 123.456.789-00.",
            patientName: "Paciente Temporário",
            patientCpf: "123.456.789-00");
        var repository = new InMemoryRepository();
        var service = CreateService([raw], repository);

        await service.ImportAsync(CancellationToken.None);

        var stored = Assert.Single(repository.Responses);
        Assert.Equal(CommentDecision.BlockedByPersonalData, stored.CommentDecision);
        Assert.Null(stored.OriginalComment);
        Assert.Null(stored.NormalizedComment);
        Assert.Null(stored.PatientDisplayName);
        Assert.DoesNotContain(typeof(SurveyResponse).GetProperties(), property =>

            property.Name.Contains("Cpf", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task ImportAsync_PersistsLowScoresForStatisticsButDiscardsBlockedComment()
    {
        var raw = CreateRaw(2, "Equipe excelente.", nursingScore: 7, medicalScore: 10);
        var repository = new InMemoryRepository();
        var service = CreateService([raw], repository);

        var result = await service.ImportAsync(CancellationToken.None);

        var stored = Assert.Single(repository.Responses);
        Assert.Equal(7, stored.NursingScore);
        Assert.Equal(CommentDecision.BlockedByScore, stored.CommentDecision);
        Assert.Null(stored.OriginalComment);
        Assert.Equal(1, result.Decisions[nameof(CommentDecision.BlockedByScore)]);
    }

    [Fact]
    public async Task ImportAsync_CleansPublishedDisplayTextAndUsesConfiguredClock()
    {
        var raw = CreateRaw(2, "  Equipe\r\nexcelente   e atenciosa.  ", patientName: "  Paciente   Exemplo  ");
        var repository = new InMemoryRepository();
        var service = CreateService([raw], repository);

        await service.ImportAsync(CancellationToken.None);

        var stored = Assert.Single(repository.Responses);
        Assert.Equal("Equipe excelente e atenciosa.", stored.OriginalComment);
        Assert.Equal("Paciente Exemplo", stored.PatientDisplayName);
        Assert.Equal(new DateTime(2026, 8, 1, 15, 0, 0), stored.ImportedAt);
    }

    [Fact]
    public void SourceHash_IsDeterministicAndDoesNotIncludeTransientPatientData()
    {
        var first = CreateRaw(2, "Equipe excelente.", patientName: "Pessoa Um", patientCpf: "111");
        var second = first with { SourceRowNumber = 99, PatientName = "Pessoa Dois", PatientCpf = "222" };

        var firstHash = SurveyResponseSourceHash.Create(first);
        var secondHash = SurveyResponseSourceHash.Create(second);

        Assert.Equal(firstHash, secondHash);
        Assert.Equal(64, firstHash.Length);
    }

    private static SurveyImportService CreateService(
        IReadOnlyCollection<RawSurveyResponse> responses,
        InMemoryRepository repository) =>
        new(new StubSource(responses), repository, new CommentClassifier(), new FixedTimeProvider());

    private static RawSurveyResponse CreateRaw(
        int row,
        string? comment,
        int nursingScore = 10,
        int medicalScore = 10,
        DateTime? respondedAt = null,
        string? patientName = "Paciente Temporário",
        string? patientCpf = "000") =>
        new(
            row,
            respondedAt ?? new DateTime(2026, 6, 16, 8, 56, 11),
            "Enfermeira Exemplo",
            "Profissional Exemplo",
            patientName,
            patientCpf,
            nursingScore,
            medicalScore,
            comment);

    private sealed class StubSource(IReadOnlyCollection<RawSurveyResponse> responses) : ISurveyResponseSource
    {
        public Task<IReadOnlyCollection<RawSurveyResponse>> GetResponsesAsync(CancellationToken cancellationToken) =>
            Task.FromResult(responses);
    }

    private sealed class InMemoryRepository(IEnumerable<SurveyResponse>? initial = null) : ISurveyResponseRepository
    {
        public List<SurveyResponse> Responses { get; } = initial?.ToList() ?? [];

        public Task<IReadOnlyCollection<SurveyResponse>> GetAllAsync(
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyCollection<SurveyResponse>>(Responses);

        public Task<IReadOnlySet<string>> GetExistingSourceHashesAsync(
            IReadOnlyCollection<string> sourceHashes,
            CancellationToken cancellationToken)
        {
            IReadOnlySet<string> existing = Responses
                .Select(response => response.SourceHash)
                .Where(sourceHashes.Contains)
                .ToHashSet(StringComparer.Ordinal);
            return Task.FromResult(existing);
        }

        public Task AddRangeAsync(
            IReadOnlyCollection<SurveyResponse> responses,
            CancellationToken cancellationToken)
        {
            Responses.AddRange(responses);
            return Task.CompletedTask;
        }
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() =>
            new(2026, 8, 1, 15, 0, 0, TimeSpan.Zero);

        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }
}
