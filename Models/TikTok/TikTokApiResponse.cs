using System.Text.Json.Serialization;

namespace FastAct.Models.TikTok;

/// <summary>
/// Common TikTok API response wrapper: { "code": 0, "message": "OK", "data": ... }
/// </summary>
public class TikTokApiResponse<T>
{
    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("data")]
    public T? Data { get; set; }
}
