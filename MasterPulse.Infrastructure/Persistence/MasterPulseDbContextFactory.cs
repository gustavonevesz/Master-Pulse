using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MasterPulse.Infrastructure.Persistence;

public sealed class MasterPulseDbContextFactory : IDesignTimeDbContextFactory<MasterPulseDbContext>
{
    public MasterPulseDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<MasterPulseDbContext>()
            .UseSqlite("Data Source=masterpulse.db")
            .Options;

        return new MasterPulseDbContext(options);
    }
}
