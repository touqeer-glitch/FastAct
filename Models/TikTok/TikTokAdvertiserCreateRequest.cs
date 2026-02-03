using System.Text.Json.Serialization;

namespace FastAct.Models.TikTok;

/// <summary>
/// Request body for POST open_api/v1.3/bc/advertiser/create/.
/// Supports: existing qualification (qualification_id), new verified (license_no, license_image_id, promotion_link), new unverified (promotion_link only).
/// </summary>
public class TikTokAdvertiserCreateRequest
{
    [JsonPropertyName("bc_id")]
    public string BcId { get; set; } = string.Empty;

    [JsonPropertyName("advertiser_info")]
    public TikTokAdvertiserInfo AdvertiserInfo { get; set; } = new();

    [JsonPropertyName("customer_info")]
    public TikTokCustomerInfo CustomerInfo { get; set; } = new();

    [JsonPropertyName("qualification_info")]
    public TikTokQualificationInfo QualificationInfo { get; set; } = new();
}

public class TikTokAdvertiserInfo
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = "USD";

    [JsonPropertyName("timezone")]
    public string Timezone { get; set; } = "Africa/Casablanca";
}

public class TikTokCustomerInfo
{
    [JsonPropertyName("company")]
    public string Company { get; set; } = string.Empty;

    [JsonPropertyName("industry")]
    public int Industry { get; set; } = 290410;

    [JsonPropertyName("registered_area")]
    public string RegisteredArea { get; set; } = "MA";
}

public class TikTokQualificationInfo
{
    [JsonPropertyName("qualification_id")]
    public string? QualificationId { get; set; }

    [JsonPropertyName("promotion_link")]
    public string? PromotionLink { get; set; }

    [JsonPropertyName("license_no")]
    public string? LicenseNo { get; set; }

    [JsonPropertyName("license_image_id")]
    public string? LicenseImageId { get; set; }
}
