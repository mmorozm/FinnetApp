namespace EvolutionaryArchitecture.Passes.Application;

using Domain;

public sealed class PassService(
    IPassRepository repository,
    TimeProvider timeProvider) : IPassService
{
    public async Task<Guid> RegisterPassAsync(
        Guid customerId,
        DateTimeOffset from,
        DateTimeOffset validTo,
        CancellationToken ct = default)
    {
        var pass = Pass.Register(customerId, from, validTo);
        await repository.AddAsync(pass, ct);
        await repository.SaveChangesAsync(ct);
        return pass.Id;
    }
    public async Task<Guid> MarkPassAsExpiredAsync(Guid passId, CancellationToken ct = default)
    {
        var pass = await repository.GetByIdAsync(passId, ct)
                   ?? throw new KeyNotFoundException($"Pass {passId} not found.");

        pass.MarkAsExpired(timeProvider.GetUtcNow());
        await repository.SaveChangesAsync(ct);
        return pass.CustomerId;
    }

    public async Task<IReadOnlyList<PassDto>> GetAllPassesAsync(CancellationToken ct = default)
    {
        var passes = await repository.GetAllAsync(ct);
        return [.. passes.Select(p => new PassDto(p.Id, p.CustomerId))];
    }
}
