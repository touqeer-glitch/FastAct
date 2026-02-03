namespace FastAct.Models;

/// <summary>
/// Business Center verification/qualification info (from GET open_api/v1.3/bc/advertiser/qualification/get/).
/// Represents an existing verification within a Business Center.
/// </summary>
public class BusinessCenterVerificationInfo
{
    public string QualificationId { get; set; } = string.Empty;
    public string? RegionCode { get; set; }
    public int LinkedAdvertiserCount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? OwnerAdvertiserId { get; set; }
    public string? CompanyName { get; set; }
}
