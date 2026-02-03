using System.Text.Json.Serialization;

namespace FastAct.Models;

/// <summary>
/// Request to add a business center as partner in an agency business center.
/// Maps to TikTok POST open_api/v1.3/bc/partner/add/ body.
/// </summary>
public class AddPartnerRequest
{
    [JsonPropertyName("bc_id")]
    public string BcId { get; set; } = string.Empty;

    [JsonPropertyName("partner_id")]
    public string PartnerId { get; set; } = string.Empty;

    [JsonPropertyName("asset_type")]
    public string AssetType { get; set; } = "ADVERTISER";

    [JsonPropertyName("asset_ids")]
    public string[] AssetIds { get; set; } = Array.Empty<string>();

    [JsonPropertyName("advertiser_role")]
    public string AdvertiserRole { get; set; } = "ADMIN";
}
