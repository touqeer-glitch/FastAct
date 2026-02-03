namespace FastAct.Configuration;

/// <summary>
/// Configuration for TikTok Business API (business-api.tiktok.com).
/// </summary>
public class TikTokBusinessApiOptions
{
    public const string SectionName = "TikTokBusinessApi";

    /// <summary>
    /// Base URL, e.g. https://business-api.tiktok.com
    /// </summary>
    public string BaseUrl { get; set; } = "https://business-api.tiktok.com";

    /// <summary>
    /// User permanent auth code (for bc/get and bc/create).
    /// </summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// Agency permanent auth token (for bc/partner/add and bc/advertiser/qualification/get).
    /// </summary>
    public string AgencyAccessToken { get; set; } = string.Empty;
}
