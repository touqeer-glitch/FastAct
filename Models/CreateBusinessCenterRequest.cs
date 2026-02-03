using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FastAct.Models;

/// <summary>
/// Request to create a new Business Center on behalf of the authenticated user (TikTok POST open_api/v1.3/bc/create/).
/// When created with the user's token, the user is automatically assigned as admin (no email invitation workflow).
/// Duplicate BC names are not supported. Timezone cannot be changed after creation.
/// From late March 2025, type NORMAL is deprecated; use SELF_SERVICE or SELF_SERVICE_AGENCY.
/// </summary>
public class CreateBusinessCenterRequest
{
    /// <summary>BC type: SELF_SERVICE (default), SELF_SERVICE_AGENCY, or NORMAL (deprecated). Required when using self-serve.</summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "SELF_SERVICE";

    /// <summary>Country/region code. Required when type is SELF_SERVICE or SELF_SERVICE_AGENCY. See Appendix-Location code.</summary>
    [JsonPropertyName("registered_area")]
    public string RegisteredArea { get; set; } = "AE";

    /// <summary>Company name. Required when type is SELF_SERVICE or SELF_SERVICE_AGENCY.</summary>
    [JsonPropertyName("company_name")]
    public string CompanyName { get; set; } = string.Empty;

    /// <summary>Business Center name. Required. Duplicate names are not supported.</summary>
    [JsonPropertyName("bc_name")]
    public string BcName { get; set; } = string.Empty;

    /// <summary>Time zone code (e.g. America/New_York, Asia/Dubai). Required. Cannot be changed after creation.</summary>
    [JsonPropertyName("timezone")]
    public string Timezone { get; set; } = "Asia/Dubai";

    /// <summary>Currency code. Required when type is SELF_SERVICE or SELF_SERVICE_AGENCY. See Appendix-Currency.</summary>
    [JsonPropertyName("currency")]
    public string Currency { get; set; } = "USD";

    /// <summary>Contact information. Valid and typically required when type is SELF_SERVICE or SELF_SERVICE_AGENCY.</summary>
    [JsonPropertyName("contact_info")]
    public ContactInfo ContactInfo { get; set; } = new();
}

/// <summary>
/// Contact info for BC create. When contact_info is passed: name, email, phone, phone_region_code are required.
/// secondary_industry is required when type is SELF_SERVICE. Use /tool/phone_region_code/ for region codes; see Tier 2 Industry IDs for secondary_industry.
/// </summary>
public class ContactInfo
{
    [JsonPropertyName("secondary_industry")]
    public string SecondaryIndustry { get; set; } = "290101";

    [JsonPropertyName("name")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("phone")]
    public string Phone { get; set; } = string.Empty;

    [JsonPropertyName("phone_region_code")]
    public string PhoneRegionCode { get; set; } = "AE";
}
