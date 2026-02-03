using System.Text.Json.Serialization;

namespace FastAct.Models.TikTok;

/// <summary>
/// Data part of response from GET open_api/v1.1/user/info/
/// </summary>
public class TikTokUserInfoResponseData
{
    [JsonPropertyName("user_id")]
    public string? UserId { get; set; }

    [JsonPropertyName("open_id")]
    public string? OpenId { get; set; }

    [JsonPropertyName("display_name")]
    public string? DisplayName { get; set; }
}
