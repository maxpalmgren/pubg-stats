using PubgStatsApp.Models.Api;

namespace PubgStatsApp.Models;

public sealed class PlayerStatsResponse
{
    public string PlayerId { get; set; } = string.Empty;

    public string PlayerName { get; set; } = string.Empty;

    public string Platform { get; set; } = string.Empty;

    public Dictionary<string, GameModeStats> GameModeStats { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
