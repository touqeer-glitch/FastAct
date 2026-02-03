namespace FastAct.Configuration;

/// <summary>
/// Configuration for TikTok Business API (business-api.tiktok.com).
/// Access tokens are obtained from other APIs and passed per request via headers (Access-Token, Agency-Access-Token).
/// </summary>
public class TikTokBusinessApiOptions
{
    public const string SectionName = "TikTokBusinessApi";

    /// <summary>
    /// Base URL, e.g. https://business-api.tiktok.com
    /// </summary>
    public string BaseUrl { get; set; } = "https://business-api.tiktok.com";
}
