using System.Text.Json.Serialization;

namespace FastAct.Models.TikTok;

/// <summary>
/// Data part of response from POST open_api/v1.3/bc/create/. Returns bc_id; request_id is in the top-level response.
/// </summary>
public class TikTokBcCreateResponseData
{
    [JsonPropertyName("bc_id")]
    public string BcId { get; set; } = string.Empty;
}
