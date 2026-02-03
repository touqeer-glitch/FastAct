using System.Text.Json.Serialization;

namespace FastAct.Models.TikTok;

/// <summary>
/// Request body for POST open_api/v1.3/bc/partner/add/. Add partner and share ad account (asset_ids) with the partner BC. Response data is empty {}.
/// </summary>
public class TikTokAddPartnerRequest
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
