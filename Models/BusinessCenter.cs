namespace FastAct.Models;

/// <summary>
/// Represents a Business Center (e.g. TikTok Business Center).
/// </summary>
public class BusinessCenter
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? TimeZone { get; set; }
    public string? Currency { get; set; }
    public DateTime CreatedAt { get; set; }
}
