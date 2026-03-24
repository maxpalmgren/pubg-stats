namespace PubgStatsApp.Models;

public sealed class MatchHistoryResponse
{
    public string PlayerId { get; set; } = string.Empty;

    public string PlayerName { get; set; } = string.Empty;

    public string Platform { get; set; } = string.Empty;

    public IReadOnlyList<MatchSummary> Matches { get; set; } = [];
}

public sealed class MatchSummary
{
    public string MatchId { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }

    public string GameMode { get; set; } = string.Empty;

    public string MapName { get; set; } = string.Empty;

    public string MatchType { get; set; } = string.Empty;

    public int DurationSeconds { get; set; }

    public int? Rank { get; set; }
}
