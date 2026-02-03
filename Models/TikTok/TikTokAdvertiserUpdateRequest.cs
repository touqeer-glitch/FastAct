using System.Text.Json.Serialization;

namespace FastAct.Models.TikTok;

/// <summary>
/// Request body for POST open_api/v1.3/advertiser/update/
/// </summary>
public class TikTokAdvertiserUpdateRequest
{
    [JsonPropertyName("advertiser_id")]
    public string AdvertiserId { get; set; } = string.Empty;

    [JsonPropertyName("advertiser_name")]
    public string? AdvertiserName { get; set; }

    [JsonPropertyName("address")]
    public string? Address { get; set; }
}
