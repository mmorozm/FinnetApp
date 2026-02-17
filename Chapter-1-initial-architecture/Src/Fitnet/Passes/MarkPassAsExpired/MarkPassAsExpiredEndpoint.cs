namespace EvolutionaryArchitecture.Fitnet.Passes.MarkPassAsExpired;

using EvolutionaryArchitecture.Passes.Application;
using Events;
using EvolutionaryArchitecture.Fitnet.Common.Events.EventBus;

internal static class MarkPassAsExpiredEndpoint
{
    internal static void MapMarkPassAsExpired(this IEndpointRouteBuilder app) =>
        app.MapPatch(PassesApiPaths.MarkPassAsExpired, async (
                Guid id,
                IPassService passService,
                TimeProvider timeProvider,
                IEventBus eventBus,
                CancellationToken cancellationToken) =>
            {
                Guid customerId;
                try
                {
                    customerId = await passService.MarkPassAsExpiredAsync(id, cancellationToken);
                }
                catch (KeyNotFoundException)
                {
                    return Results.NotFound();
                }

                await eventBus.PublishAsync(
                    PassExpiredEvent.Create(id, customerId, timeProvider.GetUtcNow()),
                    cancellationToken);

                return Results.NoContent();
            })
            .WithSummary("Marks pass which expired")
            .WithDescription(
                "This endpoint is used to mark expired pass. Based on that it is possible to offer new contract to customer.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status500InternalServerError);
}
