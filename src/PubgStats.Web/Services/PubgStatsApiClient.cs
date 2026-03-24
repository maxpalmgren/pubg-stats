using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using PubgStats.Web.Models;

namespace PubgStats.Web.Services;

public sealed class PubgStatsApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;

    public PubgStatsApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<DashboardPageViewModel> GetDashboardAsync(PlayerSearchInputModel search, CancellationToken cancellationToken)
    {
        try
        {
            var encodedPlatform = Uri.EscapeDataString(search.Platform);
            var encodedPlayerName = Uri.EscapeDataString(search.PlayerName);

            var statsResponse = await _httpClient.GetAsync(
                $"api/players/{encodedPlatform}/{encodedPlayerName}/stats",
                cancellationToken);

            if (!statsResponse.IsSuccessStatusCode)
            {
                return new DashboardPageViewModel
                {
                    Search = search,
                    ErrorMessage = await ReadErrorAsync(statsResponse, cancellationToken)
                };
            }

            var matchesResponse = await _httpClient.GetAsync(
                $"api/players/{encodedPlatform}/{encodedPlayerName}/matches?count={search.MatchCount}",
                cancellationToken);

            if (!matchesResponse.IsSuccessStatusCode)
            {
                return new DashboardPageViewModel
                {
                    Search = search,
                    ErrorMessage = await ReadErrorAsync(matchesResponse, cancellationToken)
                };
            }

            var stats = await statsResponse.Content.ReadFromJsonAsync<PlayerStatsDto>(JsonOptions, cancellationToken);
            var matchHistory = await matchesResponse.Content.ReadFromJsonAsync<MatchHistoryDto>(JsonOptions, cancellationToken);

            return new DashboardPageViewModel
            {
                Search = search,
                Stats = stats,
                MatchHistory = matchHistory
            };
        }
        catch (HttpRequestException)
        {
            return new DashboardPageViewModel
            {
                Search = search,
                ErrorMessage = "The web app could not reach the backend API. Make sure PubgStatsApp is running on http://localhost:5072."
            };
        }
        catch (Exception)
        {
            return new DashboardPageViewModel
            {
                Search = search,
                ErrorMessage = "Something went wrong while loading player data. Please try another player name or platform."
            };
        }
    }

    private static async Task<string> ReadErrorAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>(JsonOptions, cancellationToken);
            if (!string.IsNullOrWhiteSpace(error?.Error))
            {
                return error.Error;
            }
        }
        catch
        {
        }

        return response.StatusCode switch
        {
            HttpStatusCode.NotFound => "The player could not be found for that platform.",
            HttpStatusCode.Unauthorized => "The PUBG API rejected the request. Check your API key.",
            _ => $"The backend request failed with status {(int)response.StatusCode}."
        };
    }

    private sealed class ApiErrorResponse
    {
        public string? Error { get; set; }
    }
}
