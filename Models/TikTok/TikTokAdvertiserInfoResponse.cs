using System.Text.Json.Serialization;

namespace FastAct.Models.TikTok;

/// <summary>
/// Data part of response from GET open_api/v1.3/advertiser/info/
/// </summary>
public class TikTokAdvertiserInfoResponseData
{
    [JsonPropertyName("list")]
    public List<TikTokAdvertiserInfoItem>? List { get; set; }
}

public class TikTokAdvertiserInfoItem
{
    [JsonPropertyName("advertiser_id")]
    public string? AdvertiserId { get; set; }

    [JsonPropertyName("advertiser_name")]
    public string? AdvertiserName { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("approval_status")]
    public string? ApprovalStatus { get; set; }

    [JsonPropertyName("address")]
    public string? Address { get; set; }
}
