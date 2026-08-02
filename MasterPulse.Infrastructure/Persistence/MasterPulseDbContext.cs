using MasterPulse.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MasterPulse.Infrastructure.Persistence;

public sealed class MasterPulseDbContext(DbContextOptions<MasterPulseDbContext> options) : DbContext(options)
{
    public DbSet<SurveyResponse> SurveyResponses => Set<SurveyResponse>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MasterPulseDbContext).Assembly);
}
