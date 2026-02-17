namespace EvolutionaryArchitecture.Fitnet.Passes.GetAllPasses;

using EvolutionaryArchitecture.Passes.Application;

internal static class GetAllPassesEndpoint
{
    internal static void MapGetAllPasses(this IEndpointRouteBuilder app) =>
        app.MapGet(PassesApiPaths.GetAll, async (
            IPassService passService,
            CancellationToken cancellationToken) =>
        {
            var passes = await passService.GetAllPassesAsync(cancellationToken);
            return Results.Ok(passes);
        });
}
