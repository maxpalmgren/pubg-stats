using PubgStatsApp.Configuration;
using PubgStatsApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<PubgOptions>(builder.Configuration.GetSection(PubgOptions.SectionName));
builder.Services.AddHttpClient<PubgApiClient>();

var app = builder.Build();

app.UseExceptionHandler(exceptionApp =>
{
    exceptionApp.Run(async context =>
    {
        var exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;

        var (statusCode, message) = exception switch
        {
            ArgumentOutOfRangeException ex => (StatusCodes.Status400BadRequest, ex.Message),
            ArgumentException ex => (StatusCodes.Status400BadRequest, ex.Message),
            InvalidOperationException ex => (StatusCodes.Status500InternalServerError, ex.Message),
            PubgApiException ex when ex.StatusCode == System.Net.HttpStatusCode.NotFound
                => (StatusCodes.Status404NotFound, "No player found. Check the player name and make sure the selected platform is correct."),
            PubgApiException ex => ((int)ex.StatusCode, ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new
        {
            error = message
        });
    });
});

app.MapGet("/", () => Results.Ok(new
{
    name = "PUBG Stats App",
    endpoints = new[]
    {
        "/api/players/{platform}/{playerName}/stats",
        "/api/players/{platform}/{playerName}/matches?count=5"
    }
}));

app.MapGet("/api/players/{platform}/{playerName}/stats", async (
    string platform,
    string playerName,
    PubgApiClient client,
    CancellationToken cancellationToken) =>
{
    var result = await client.GetPlayerStatsAsync(platform, playerName, cancellationToken);
    return result.IsSuccess
        ? Results.Ok(result.Value)
        : Results.Json(new { error = result.ErrorMessage }, statusCode: result.StatusCode);
})
.WithName("GetPlayerStats");

app.MapGet("/api/players/{platform}/{playerName}/matches", async (
    string platform,
    string playerName,
    int? count,
    PubgApiClient client,
    CancellationToken cancellationToken) =>
{
    var result = await client.GetRecentMatchesAsync(platform, playerName, count ?? 5, cancellationToken);
    return result.IsSuccess
        ? Results.Ok(result.Value)
        : Results.Json(new { error = result.ErrorMessage }, statusCode: result.StatusCode);
})
.WithName("GetRecentMatches");

app.Run();
