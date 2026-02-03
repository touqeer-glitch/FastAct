using System.Text.Json.Serialization;

namespace FastAct.Models.TikTok;

/// <summary>
/// Data part of response from GET open_api/v1.3/bc/get/
/// </summary>
public class TikTokBcGetResponseData
{
    [JsonPropertyName("list")]
    public TikTokBusinessCenterItem[] List { get; set; } = Array.Empty<TikTokBusinessCenterItem>();

    [JsonPropertyName("page_info")]
    public TikTokPageInfo? PageInfo { get; set; }
}

public class TikTokBusinessCenterItem
{
    [JsonPropertyName("bc_id")]
    public string BcId { get; set; } = string.Empty;

    [JsonPropertyName("bc_name")]
    public string? BcName { get; set; }

    [JsonPropertyName("timezone")]
    public string? Timezone { get; set; }

    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    [JsonPropertyName("company_name")]
    public string? CompanyName { get; set; }
}

public class TikTokPageInfo
{
    [JsonPropertyName("page")]
    public int Page { get; set; }

    [JsonPropertyName("page_size")]
    public int PageSize { get; set; }

    [JsonPropertyName("total_number")]
    public int TotalNumber { get; set; }
}
