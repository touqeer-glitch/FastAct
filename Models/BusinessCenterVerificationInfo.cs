namespace FastAct.Models;

/// <summary>
/// Business Center verification information.
/// </summary>
public class BusinessCenterVerificationInfo
{
    public string BusinessCenterId { get; set; } = string.Empty;
    public string VerificationStatus { get; set; } = string.Empty;
    public DateTime? VerifiedAt { get; set; }
    public string? VerificationType { get; set; }
}
