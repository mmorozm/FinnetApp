namespace EvolutionaryArchitecture.Passes.Infrastructure;

using Domain;
using Microsoft.EntityFrameworkCore;

internal sealed class PassesPersistence(DbContextOptions<PassesPersistence> options)
    : DbContext(options)
{
    private const string Schema = "Passes";

    public DbSet<Pass> Passes => Set<Pass>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.Entity<Pass>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.CustomerId).IsRequired();
            entity.Property(p => p.From).IsRequired();
            entity.Property(p => p.To).IsRequired();
        });
    }
}
