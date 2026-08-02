using Microsoft.EntityFrameworkCore;

namespace MasterPulse.Infrastructure.Persistence;

public sealed class DatabaseInitializer(MasterPulseDbContext dbContext)
{
    public Task InitializeAsync(CancellationToken cancellationToken) =>
        dbContext.Database.MigrateAsync(cancellationToken);
}
