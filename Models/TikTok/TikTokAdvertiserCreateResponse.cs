using System.Text.Json.Serialization;

namespace FastAct.Models.TikTok;

/// <summary>
/// Data part of response from POST open_api/v1.3/bc/advertiser/create/
/// </summary>
public class TikTokAdvertiserCreateResponseData
{
    [JsonPropertyName("advertiser_id")]
    public string? AdvertiserId { get; set; }
}
