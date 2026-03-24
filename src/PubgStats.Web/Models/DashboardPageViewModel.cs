using System.ComponentModel.DataAnnotations;

namespace PubgStats.Web.Models;

public sealed class DashboardPageViewModel
{
    public PlayerSearchInputModel Search { get; set; } = new();

    public PlayerStatsDto? Stats { get; set; }

    public MatchHistoryDto? MatchHistory { get; set; }

    public string? ErrorMessage { get; set; }
}

public sealed class PlayerSearchInputModel
{
    [Required]
    public string Platform { get; set; } = "steam";

    [Required]
    public string PlayerName { get; set; } = string.Empty;

    [Range(1, 10)]
    public int MatchCount { get; set; } = 5;
}

public sealed class PlayerStatsDto
{
    public string PlayerId { get; set; } = string.Empty;

    public string PlayerName { get; set; } = string.Empty;

    public string Platform { get; set; } = string.Empty;

    public Dictionary<string, GameModeStatsDto> GameModeStats { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public sealed class GameModeStatsDto
{
    public int Assists { get; set; }

    public double DamageDealt { get; set; }

    public int Kills { get; set; }

    public int Losses { get; set; }

    public double LongestKill { get; set; }

    public int RoundsPlayed { get; set; }

    public int Top10s { get; set; }

    public double TimeSurvived { get; set; }

    public int Wins { get; set; }
}

public sealed class MatchHistoryDto
{
    public string PlayerId { get; set; } = string.Empty;

    public string PlayerName { get; set; } = string.Empty;

    public string Platform { get; set; } = string.Empty;

    public IReadOnlyList<MatchSummaryDto> Matches { get; set; } = [];
}

public sealed class MatchSummaryDto
{
    public string MatchId { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }

    public string GameMode { get; set; } = string.Empty;

    public string MapName { get; set; } = string.Empty;

    public string MatchType { get; set; } = string.Empty;

    public int DurationSeconds { get; set; }

    public int? Rank { get; set; }
}
