using System.Text.Json.Serialization;

namespace FastAct.Models;

/// <summary>
/// Result of POST bc/image/upload/ (business certificate upload).
/// </summary>
public class ImageUploadResult
{
    [JsonPropertyName("image_id")]
    public string ImageId { get; set; } = string.Empty;
}
