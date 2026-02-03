using System.Text.Json.Serialization;

namespace FastAct.Models;

/// <summary>
/// Request to add a partner and share the ad account with the newly established Business Center (TikTok POST open_api/v1.3/bc/partner/add/).
/// Use this after creating an ad account: add the new BC as partner and share that ad account with it.
/// Note: Assets shared with a Partner BC cannot be further shared with any third Business Center.
/// </summary>
public class AddPartnerRequest
{
    /// <summary>Agency Business Center ID.</summary>
    [JsonPropertyName("bc_id")]
    public string BcId { get; set; } = string.Empty;

    /// <summary>Advertiser / Partner Business Center ID (the newly established BC to add as partner).</summary>
    [JsonPropertyName("partner_id")]
    public string PartnerId { get; set; } = string.Empty;

    /// <summary>Asset type. Use ADVERTISER for ad account sharing.</summary>
    [JsonPropertyName("asset_type")]
    public string AssetType { get; set; } = "ADVERTISER";

    /// <summary>Ad Account IDs (from the previous step) to share with the partner BC.</summary>
    [JsonPropertyName("asset_ids")]
    public string[] AssetIds { get; set; } = Array.Empty<string>();

    /// <summary>Role for the advertiser in the shared asset, e.g. ADMIN.</summary>
    [JsonPropertyName("advertiser_role")]
    public string AdvertiserRole { get; set; } = "ADMIN";
}
