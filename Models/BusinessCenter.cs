namespace FastAct.Models;

/// <summary>
/// Represents a Business Center (maps from TikTok bc/get bc_info + user_role).
/// BC ID is needed for subsequent steps (create ad account, Top Up).
/// </summary>
public class BusinessCenter
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Company { get; set; }
    public string? TimeZone { get; set; }
    public string? Currency { get; set; }
    public string? OrganizationType { get; set; }
    public string? RegisteredArea { get; set; }
    public string? Status { get; set; }
    public string? Type { get; set; }
    public string? UserRole { get; set; }
}
