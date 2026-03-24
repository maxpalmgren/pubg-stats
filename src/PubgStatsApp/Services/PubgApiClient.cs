using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Options;
using PubgStatsApp.Configuration;
using PubgStatsApp.Models;
using PubgStatsApp.Models.Api;

namespace PubgStatsApp.Services;

public sealed class PubgApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;
    private readonly PubgOptions _options;

    public PubgApiClient(HttpClient httpClient, IOptions<PubgOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;

        if (string.IsNullOrWhiteSpace(_options.BaseUrl))
        {
            throw new InvalidOperationException("PUBG base URL is not configured.");
        }

        _httpClient.BaseAddress = new Uri(_options.BaseUrl, UriKind.Absolute);
        _httpClient.DefaultRequestHeaders.Accept.Clear();
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.api+json"));

        if (!string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);
        }
    }

    public async Task<ApiResult<PlayerStatsResponse>> GetPlayerStatsAsync(string platform, string playerName, CancellationToken cancellationToken)
    {
        EnsureApiKey();

        var player = await GetPlayerAsync(platform, playerName, cancellationToken);
        if (player is null)
        {
            return ApiResult<PlayerStatsResponse>.Failure(
                StatusCodes.Status404NotFound,
                "No player found. Check the player name and make sure the selected platform is correct.");
        }

        var response = await GetFromApiAsync<PubgLifetimeStatsResponse>(
            $"shards/{platform}/players/{player.Id}/seasons/lifetime",
            cancellationToken);

        return ApiResult<PlayerStatsResponse>.Success(new PlayerStatsResponse
        {
            PlayerId = player.Id,
            PlayerName = player.Attributes.Name,
            Platform = platform,
            GameModeStats = response.Data.Attributes.GameModeStats
        });
    }

    public async Task<ApiResult<MatchHistoryResponse>> GetRecentMatchesAsync(
        string platform,
        string playerName,
        int count,
        CancellationToken cancellationToken)
    {
        EnsureApiKey();

        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Count must be greater than zero.");
        }

        var player = await GetPlayerAsync(platform, playerName, cancellationToken);
        if (player is null)
        {
            return ApiResult<MatchHistoryResponse>.Failure(
                StatusCodes.Status404NotFound,
                "No player found. Check the player name and make sure the selected platform is correct.");
        }

        var matchIds = player.Relationships.Matches.Data
            .Select(m => m.Id)
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Take(Math.Min(count, 10))
            .ToList();

        var matches = new List<MatchSummary>(matchIds.Count);

        foreach (var matchId in matchIds)
        {
            var match = await GetFromApiAsync<PubgMatchResponse>($"shards/{platform}/matches/{matchId}", cancellationToken);

            var rosterRank = match.Included
                .Where(i => string.Equals(i.Type, "roster", StringComparison.OrdinalIgnoreCase))
                .Select(i => i.Attributes?.Stats?.Rank)
                .FirstOrDefault(rank => rank.HasValue);

            matches.Add(new MatchSummary
            {
                MatchId = match.Data.Id,
                CreatedAt = match.Data.Attributes.CreatedAt,
                DurationSeconds = match.Data.Attributes.Duration,
                GameMode = match.Data.Attributes.GameMode,
                MapName = match.Data.Attributes.MapName,
                MatchType = match.Data.Attributes.MatchType,
                Rank = rosterRank
            });
        }

        return ApiResult<MatchHistoryResponse>.Success(new MatchHistoryResponse
        {
            PlayerId = player.Id,
            PlayerName = player.Attributes.Name,
            Platform = platform,
            Matches = matches
        });
    }

    private async Task<PubgPlayerData?> GetPlayerAsync(string platform, string playerName, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(platform))
        {
            throw new ArgumentException("Platform is required.", nameof(platform));
        }

        if (string.IsNullOrWhiteSpace(playerName))
        {
            throw new ArgumentException("Player name is required.", nameof(playerName));
        }

        var encodedPlayerName = Uri.EscapeDataString(playerName);
        var response = await TryGetFromApiAsync<PubgPlayerLookupResponse>(
            $"shards/{platform}/players?filter[playerNames]={encodedPlayerName}",
            cancellationToken);

        return response?.Data.FirstOrDefault();
    }

    private async Task<T> GetFromApiAsync<T>(string relativeUrl, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(relativeUrl, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new PubgApiException(response.StatusCode, body);
        }

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var result = await JsonSerializer.DeserializeAsync<T>(stream, JsonOptions, cancellationToken);

        return result ?? throw new InvalidOperationException("The PUBG API returned an empty response.");
    }

    private async Task<T?> TryGetFromApiAsync<T>(string relativeUrl, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(relativeUrl, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return default;
        }

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new PubgApiException(response.StatusCode, body);
        }

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        return await JsonSerializer.DeserializeAsync<T>(stream, JsonOptions, cancellationToken);
    }

    private void EnsureApiKey()
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new InvalidOperationException(
                "PUBG API key is missing. Set PUBG:ApiKey in configuration or the PUBG__ApiKey environment variable.");
        }
    }
}

public sealed class PubgApiException : Exception
{
    public PubgApiException(HttpStatusCode statusCode, string responseBody)
        : base($"PUBG API request failed with status {(int)statusCode} ({statusCode}). Response: {responseBody}")
    {
        StatusCode = statusCode;
        ResponseBody = responseBody;
    }

    public HttpStatusCode StatusCode { get; }

    public string ResponseBody { get; }
}
