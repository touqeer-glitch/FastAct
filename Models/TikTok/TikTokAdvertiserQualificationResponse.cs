using System.Text.Json.Serialization;

namespace FastAct.Models.TikTok;

/// <summary>
/// Data part of response from GET open_api/v1.3/bc/advertiser/qualification/get/
/// </summary>
public class TikTokAdvertiserQualificationResponseData
{
    [JsonPropertyName("list")]
    public TikTokAdvertiserQualificationItem[] List { get; set; } = Array.Empty<TikTokAdvertiserQualificationItem>();

    [JsonPropertyName("page_info")]
    public TikTokPageInfo? PageInfo { get; set; }
}

public class TikTokAdvertiserQualificationItem
{
    [JsonPropertyName("bc_id")]
    public string? BcId { get; set; }

    [JsonPropertyName("advertiser_id")]
    public string? AdvertiserId { get; set; }

    [JsonPropertyName("qualification_status")]
    public string? QualificationStatus { get; set; }

    [JsonPropertyName("qualification_type")]
    public string? QualificationType { get; set; }
}
