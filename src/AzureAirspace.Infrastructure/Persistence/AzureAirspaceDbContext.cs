using Microsoft.EntityFrameworkCore;

namespace AzureAirspace.Infrastructure.Persistence;

public sealed class AzureAirspaceDbContext : DbContext
{
    public AzureAirspaceDbContext(DbContextOptions<AzureAirspaceDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AzureAirspaceDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}