using System.Text.Json.Serialization;

namespace PubgStatsApp.Models.Api;

public sealed class PubgLifetimeStatsResponse
{
    [JsonPropertyName("data")]
    public PubgLifetimeStatsData Data { get; set; } = new();
}

public sealed class PubgLifetimeStatsData
{
    [JsonPropertyName("attributes")]
    public PubgLifetimeStatsAttributes Attributes { get; set; } = new();
}

public sealed class PubgLifetimeStatsAttributes
{
    [JsonPropertyName("gameModeStats")]
    public Dictionary<string, GameModeStats> GameModeStats { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public sealed class GameModeStats
{
    [JsonPropertyName("assists")]
    public int Assists { get; set; }

    [JsonPropertyName("boosts")]
    public int Boosts { get; set; }

    [JsonPropertyName("dBNOs")]
    public int Dbnos { get; set; }

    [JsonPropertyName("dailyKills")]
    public int DailyKills { get; set; }

    [JsonPropertyName("dailyWins")]
    public int DailyWins { get; set; }

    [JsonPropertyName("damageDealt")]
    public double DamageDealt { get; set; }

    [JsonPropertyName("days")]
    public int Days { get; set; }

    [JsonPropertyName("headshotKills")]
    public int HeadshotKills { get; set; }

    [JsonPropertyName("heals")]
    public int Heals { get; set; }

    [JsonPropertyName("killPoints")]
    public double KillPoints { get; set; }

    [JsonPropertyName("kills")]
    public int Kills { get; set; }

    [JsonPropertyName("longestKill")]
    public double LongestKill { get; set; }

    [JsonPropertyName("longestTimeSurvived")]
    public double LongestTimeSurvived { get; set; }

    [JsonPropertyName("losses")]
    public int Losses { get; set; }

    [JsonPropertyName("maxKillStreaks")]
    public int MaxKillStreaks { get; set; }

    [JsonPropertyName("mostSurvivalTime")]
    public double MostSurvivalTime { get; set; }

    [JsonPropertyName("rankPoints")]
    public double RankPoints { get; set; }

    [JsonPropertyName("revives")]
    public int Revives { get; set; }

    [JsonPropertyName("rideDistance")]
    public double RideDistance { get; set; }

    [JsonPropertyName("roadKills")]
    public int RoadKills { get; set; }

    [JsonPropertyName("roundMostKills")]
    public int RoundMostKills { get; set; }

    [JsonPropertyName("roundsPlayed")]
    public int RoundsPlayed { get; set; }

    [JsonPropertyName("suicides")]
    public int Suicides { get; set; }

    [JsonPropertyName("swimDistance")]
    public double SwimDistance { get; set; }

    [JsonPropertyName("teamKills")]
    public int TeamKills { get; set; }

    [JsonPropertyName("timeSurvived")]
    public double TimeSurvived { get; set; }

    [JsonPropertyName("top10s")]
    public int Top10s { get; set; }

    [JsonPropertyName("vehicleDestroys")]
    public int VehicleDestroys { get; set; }

    [JsonPropertyName("walkDistance")]
    public double WalkDistance { get; set; }

    [JsonPropertyName("weaponsAcquired")]
    public int WeaponsAcquired { get; set; }

    [JsonPropertyName("weeklyKills")]
    public int WeeklyKills { get; set; }

    [JsonPropertyName("weeklyWins")]
    public int WeeklyWins { get; set; }

    [JsonPropertyName("winPoints")]
    public double WinPoints { get; set; }

    [JsonPropertyName("wins")]
    public int Wins { get; set; }
}
