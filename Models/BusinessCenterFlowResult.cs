namespace FastAct.Models;

/// <summary>
/// Result of the full business center flow: list → create or add partner → verification info.
/// </summary>
public class BusinessCenterFlowResult
{
    public IReadOnlyList<BusinessCenter> BusinessCenters { get; set; } = Array.Empty<BusinessCenter>();
    public bool CreatedNew { get; set; }
    public bool AddedAsPartner { get; set; }
    public string? NewOrPartnerBusinessCenterId { get; set; }
    public IReadOnlyList<BusinessCenterVerificationInfo> VerificationInfo { get; set; } = Array.Empty<BusinessCenterVerificationInfo>();
}
