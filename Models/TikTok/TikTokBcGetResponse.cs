using System.Text.Json.Serialization;

namespace FastAct.Models.TikTok;

/// <summary>
/// Data part of response from GET open_api/v1.3/bc/get/
/// Matches: https://business-api.tiktok.com/portal/docs?id=1737115687501826
/// </summary>
public class TikTokBcGetResponseData
{
    [JsonPropertyName("list")]
    public TikTokBcListItem[] List { get; set; } = Array.Empty<TikTokBcListItem>();

    [JsonPropertyName("page_info")]
    public TikTokPageInfo? PageInfo { get; set; }

    [JsonPropertyName("parent_bc")]
    public TikTokParentBc? ParentBc { get; set; }
}

/// <summary>
/// Each item in bc/get list: bc_info + ext_user_role + user_role
/// </summary>
public class TikTokBcListItem
{
    [JsonPropertyName("bc_info")]
    public TikTokBcInfo BcInfo { get; set; } = new();

    [JsonPropertyName("ext_user_role")]
    public TikTokExtUserRole? ExtUserRole { get; set; }

    [JsonPropertyName("user_role")]
    public string? UserRole { get; set; }
}

/// <summary>
/// bc_info object in bc/get response
/// </summary>
public class TikTokBcInfo
{
    [JsonPropertyName("bc_id")]
    public string BcId { get; set; } = string.Empty;

    [JsonPropertyName("company")]
    public string? Company { get; set; }

    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("organization_type")]
    public string? OrganizationType { get; set; }

    [JsonPropertyName("registered_area")]
    public string? RegisteredArea { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("timezone")]
    public string? Timezone { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }
}

public class TikTokExtUserRole
{
    [JsonPropertyName("finance_role")]
    public string? FinanceRole { get; set; }
}

public class TikTokParentBc
{
    [JsonPropertyName("bc_info")]
    public TikTokBcInfo? BcInfo { get; set; }
}

public class TikTokPageInfo
{
    [JsonPropertyName("page")]
    public int Page { get; set; }

    [JsonPropertyName("page_size")]
    public int PageSize { get; set; }

    [JsonPropertyName("total_number")]
    public int TotalNumber { get; set; }

    [JsonPropertyName("total_page")]
    public int TotalPage { get; set; }
}
