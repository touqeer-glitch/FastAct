using System.Text.Json.Serialization;

namespace FastAct.Models;

/// <summary>
/// Request to create a new business center.
/// Maps to TikTok POST open_api/v1.3/bc/create/ body.
/// </summary>
public class CreateBusinessCenterRequest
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
    public ContactInfo ContactInfo { get; set; } = new();
}

public class ContactInfo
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
