namespace EvolutionaryArchitecture.Passes.Application;

using Domain;

public interface IPassRepository
{
    Task AddAsync(Pass pass, CancellationToken ct = default);
    Task<Pass?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Pass>> GetAllAsync(CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
