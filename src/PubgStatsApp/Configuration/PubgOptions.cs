namespace PubgStatsApp.Configuration;

public sealed class PubgOptions
{
    public const string SectionName = "PUBG";

    public string BaseUrl { get; set; } = "https://api.pubg.com/";

    public string ApiKey { get; set; } = string.Empty;
}
