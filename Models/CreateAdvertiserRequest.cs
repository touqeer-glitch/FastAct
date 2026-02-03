using System.Text.Json.Serialization;

namespace FastAct.Models;

/// <summary>
/// Request to create an ad account (TikTok POST open_api/v1.3/bc/advertiser/create/).
/// Existing qualification: set QualificationId. New verified: set PromotionLink, LicenseNo, LicenseImageId. New unverified: set PromotionLink only.
/// </summary>
public class CreateAdvertiserRequest
{
    [JsonPropertyName("bc_id")]
    public string BcId { get; set; } = string.Empty;

    [JsonPropertyName("advertiser_info")]
    public AdvertiserInfoRequest AdvertiserInfo { get; set; } = new();

    [JsonPropertyName("customer_info")]
    public CustomerInfoRequest CustomerInfo { get; set; } = new();

    [JsonPropertyName("qualification_info")]
    public QualificationInfoRequest QualificationInfo { get; set; } = new();
}

public class AdvertiserInfoRequest
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = "USD";

    [JsonPropertyName("timezone")]
    public string Timezone { get; set; } = "Africa/Casablanca";
}

public class CustomerInfoRequest
{
    [JsonPropertyName("company")]
    public string Company { get; set; } = string.Empty;

    [JsonPropertyName("industry")]
    public int Industry { get; set; } = 290410;

    [JsonPropertyName("registered_area")]
    public string RegisteredArea { get; set; } = "MA";
}

public class QualificationInfoRequest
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
