using ServiceA.Interfaces;

namespace ServiceA.Endpoints;

public static class ServiceAEndpoints
{
    public static WebApplication UseServiceAEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("api/v1/transaction").WithTags("Transaction"); 
        
        group.MapPost("/run", async (ITransactionOrchestrator orchestrator, CancellationToken ct) =>
        {
            var result = await orchestrator.ExecuteAsync(ct);
            return Results.Ok(new { Success = result });
        });
        
        return app;
    }
}