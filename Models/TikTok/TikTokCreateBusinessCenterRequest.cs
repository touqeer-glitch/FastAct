using System.Text.Json.Serialization;

namespace FastAct.Models.TikTok;

/// <summary>
/// Request body for POST open_api/v1.3/bc/create/.
/// type: SELF_SERVICE | SELF_SERVICE_AGENCY | NORMAL (deprecated). registered_area, company_name, currency required for SELF_SERVICE/SELF_SERVICE_AGENCY.
/// contact_info valid for SELF_SERVICE/SELF_SERVICE_AGENCY; secondary_industry required when type is SELF_SERVICE.
/// </summary>
public class TikTokCreateBusinessCenterRequest
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "SELF_SERVICE";

    [JsonPropertyName("registered_area")]
    public string RegisteredArea { get; set; } = "AE";

    [JsonPropertyName("company_name")]
    public string CompanyName { get; set; } = string.Empty;

    [JsonPropertyName("bc_name")]
    public string BcName { get; set; } = string.Empty;

    [JsonPropertyName("timezone")]
    public string Timezone { get; set; } = "Asia/Dubai";

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = "USD";

    [JsonPropertyName("contact_info")]
    public TikTokContactInfo ContactInfo { get; set; } = new();
}

public class TikTokContactInfo
{
    [JsonPropertyName("secondary_industry")]
    public string SecondaryIndustry { get; set; } = "290101";

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("phone")]
    public string Phone { get; set; } = string.Empty;

    [JsonPropertyName("phone_region_code")]
    public string PhoneRegionCode { get; set; } = "AE";
}
