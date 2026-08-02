using MasterPulse.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MasterPulse.Tests.Persistence;

public sealed class DatabaseMigrationTests
{
    [Fact]
    public async Task InitialMigration_CreatesDatabaseAndRecordsHistory()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<MasterPulseDbContext>()
            .UseSqlite(connection)
            .Options;
        await using var context = new MasterPulseDbContext(options);

        await new DatabaseInitializer(context).InitializeAsync(CancellationToken.None);

        Assert.True(await context.Database.CanConnectAsync());
        Assert.Equal(0, await context.SurveyResponses.CountAsync());

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM __EFMigrationsHistory;";
        var migrationCount = Convert.ToInt32(await command.ExecuteScalarAsync());
        Assert.Equal(1, migrationCount);
    }
}
