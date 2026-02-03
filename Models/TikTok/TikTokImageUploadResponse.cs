using System.Text.Json.Serialization;

namespace FastAct.Models.TikTok;

/// <summary>
/// Data part of response from POST open_api/v1.3/bc/image/upload/
/// </summary>
public class TikTokImageUploadResponseData
{
    [JsonPropertyName("image_id")]
    public string? ImageId { get; set; }
}
