using System.Text.Json.Serialization;

namespace FastAct.Models.TikTok;

/// <summary>
/// Request body for POST open_api/v1.3/bc/asset/assign/
/// </summary>
public class TikTokAssetAssignRequest
{
    [JsonPropertyName("bc_id")]
    public string BcId { get; set; } = string.Empty;

    [JsonPropertyName("user_id")]
    public string UserId { get; set; } = string.Empty;

    [JsonPropertyName("asset_type")]
    public string AssetType { get; set; } = "ADVERTISER";

    [JsonPropertyName("asset_id")]
    public string AssetId { get; set; } = string.Empty;

    [JsonPropertyName("advertiser_role")]
    public string AdvertiserRole { get; set; } = "ADMIN";
}
