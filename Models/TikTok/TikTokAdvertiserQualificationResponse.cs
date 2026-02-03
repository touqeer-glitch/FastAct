using System.Text.Json.Serialization;

namespace FastAct.Models.TikTok;

/// <summary>
/// Data part of response from GET open_api/v1.3/bc/advertiser/qualification/get/
/// Matches: https://business-api.tiktok.com/portal/docs?id=1770118680584194
/// </summary>
public class TikTokAdvertiserQualificationResponseData
{
    [JsonPropertyName("page_info")]
    public TikTokPageInfo? PageInfo { get; set; }

    [JsonPropertyName("qualifications")]
    public TikTokQualificationItem[] Qualifications { get; set; } = Array.Empty<TikTokQualificationItem>();
}

/// <summary>
/// Single qualification in advertiser/qualification/get response.
/// </summary>
public class TikTokQualificationItem
{
    [JsonPropertyName("qualification_id")]
    public string? QualificationId { get; set; }

    [JsonPropertyName("region_code")]
    public string? RegionCode { get; set; }

    [JsonPropertyName("linked_advertiser_count")]
    public int LinkedAdvertiserCount { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("owner_advertiser_id")]
    public string? OwnerAdvertiserId { get; set; }

    [JsonPropertyName("company_name")]
    public string? CompanyName { get; set; }
}
