using System.Text.Json.Serialization;

namespace PubgStatsApp.Models.Api;

public sealed class PubgPlayerLookupResponse
{
    [JsonPropertyName("data")]
    public List<PubgPlayerData> Data { get; set; } = [];
}

public sealed class PubgPlayerData
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("attributes")]
    public PubgPlayerAttributes Attributes { get; set; } = new();

    [JsonPropertyName("relationships")]
    public PubgPlayerRelationships Relationships { get; set; } = new();
}

public sealed class PubgPlayerAttributes
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("shardId")]
    public string ShardId { get; set; } = string.Empty;
}

public sealed class PubgPlayerRelationships
{
    [JsonPropertyName("matches")]
    public PubgMatchesRelationship Matches { get; set; } = new();
}

public sealed class PubgMatchesRelationship
{
    [JsonPropertyName("data")]
    public List<PubgRelationshipData> Data { get; set; } = [];
}

public sealed class PubgRelationshipData
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}
