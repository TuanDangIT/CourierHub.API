namespace CourierHub.API.Endpoints.Dpd;

public static class DpdShipmentEndpoints
{
    public static IEndpointRouteBuilder MapDpdEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/dpd", () =>
        {
            return Results.Ok("InPost API is running.");
        });

        return app;
    }
}
