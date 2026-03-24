using System.Text.Json.Serialization;

namespace PubgStatsApp.Models.Api;

public sealed class PubgMatchResponse
{
    [JsonPropertyName("data")]
    public PubgMatchData Data { get; set; } = new();

    [JsonPropertyName("included")]
    public List<PubgIncludedData> Included { get; set; } = [];
}

public sealed class PubgMatchData
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("attributes")]
    public PubgMatchAttributes Attributes { get; set; } = new();
}

public sealed class PubgMatchAttributes
{
    [JsonPropertyName("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }

    [JsonPropertyName("duration")]
    public int Duration { get; set; }

    [JsonPropertyName("gameMode")]
    public string GameMode { get; set; } = string.Empty;

    [JsonPropertyName("mapName")]
    public string MapName { get; set; } = string.Empty;

    [JsonPropertyName("matchType")]
    public string MatchType { get; set; } = string.Empty;
}

public sealed class PubgIncludedData
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("attributes")]
    public PubgRosterAttributes? Attributes { get; set; }
}

public sealed class PubgRosterAttributes
{
    [JsonPropertyName("stats")]
    public PubgRosterStats Stats { get; set; } = new();
}

public sealed class PubgRosterStats
{
    [JsonPropertyName("rank")]
    public int? Rank { get; set; }

    [JsonPropertyName("teamId")]
    public int? TeamId { get; set; }
}
