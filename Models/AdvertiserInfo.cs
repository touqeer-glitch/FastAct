using System.Text.Json.Serialization;

namespace FastAct.Models;

/// <summary>
/// Advertiser info/approval status from GET advertiser/info/
/// </summary>
public class AdvertiserInfo
{
    [JsonPropertyName("advertiser_id")]
    public string AdvertiserId { get; set; } = string.Empty;

    [JsonPropertyName("advertiser_name")]
    public string? AdvertiserName { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("approval_status")]
    public string? ApprovalStatus { get; set; }

    [JsonPropertyName("address")]
    public string? Address { get; set; }
}
