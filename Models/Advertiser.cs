using System.Text.Json.Serialization;

namespace FastAct.Models;

/// <summary>
/// Ad account created by POST bc/advertiser/create/
/// </summary>
public class Advertiser
{
    [JsonPropertyName("advertiser_id")]
    public string AdvertiserId { get; set; } = string.Empty;
}
