using System.Text.Json.Serialization;

namespace FastAct.Models;

/// <summary>
/// User info from GET user/info/ (Retrieve the User ID).
/// </summary>
public class UserInfo
{
    [JsonPropertyName("user_id")]
    public string UserId { get; set; } = string.Empty;

    [JsonPropertyName("open_id")]
    public string? OpenId { get; set; }

    [JsonPropertyName("display_name")]
    public string? DisplayName { get; set; }
}
