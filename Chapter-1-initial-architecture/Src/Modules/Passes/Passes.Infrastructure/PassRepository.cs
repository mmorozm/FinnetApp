namespace EvolutionaryArchitecture.Passes.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Application;
using Domain;

internal sealed class PassRepository(PassesPersistence db) : IPassRepository
{
    public async Task AddAsync(Pass pass, CancellationToken ct = default)
        => await db.Passes.AddAsync(pass, ct);

    public async Task<Pass?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await db.Passes.FindAsync([id], ct);

    public async Task<IReadOnlyList<Pass>> GetAllAsync(CancellationToken ct = default)
        => await db.Passes.AsNoTracking().ToListAsync(ct);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => db.SaveChangesAsync(ct);
}
