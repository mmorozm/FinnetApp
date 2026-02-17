namespace EvolutionaryArchitecture.Passes.Application;

public interface IPassService
{
    Task<Guid> RegisterPassAsync(Guid customerId, DateTimeOffset from, DateTimeOffset validTo, CancellationToken ct = default);
    Task<Guid> MarkPassAsExpiredAsync(Guid passId, CancellationToken ct = default);
    Task<IReadOnlyList<PassDto>> GetAllPassesAsync(CancellationToken ct = default);
}
public record PassDto(Guid Id, Guid CustomerId);
