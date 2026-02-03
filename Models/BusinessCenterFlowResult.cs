namespace FastAct.Models;

/// <summary>
/// Result of the full business center flow: get list → create new BC (or create + add as partner) → get verification info.
/// VerificationInfo = existing verifications within the new/partner BC (qualification_id, status, region_code, etc.).
/// When AddedAsPartner is true, partner/add was called with empty asset_ids; call POST partner separately with ad account IDs to share assets.
/// </summary>
public class BusinessCenterFlowResult
{
    public IReadOnlyList<BusinessCenter> BusinessCenters { get; set; } = Array.Empty<BusinessCenter>();
    public bool CreatedNew { get; set; }
    public bool AddedAsPartner { get; set; }
    public string? NewOrPartnerBusinessCenterId { get; set; }
    public IReadOnlyList<BusinessCenterVerificationInfo> VerificationInfo { get; set; } = Array.Empty<BusinessCenterVerificationInfo>();
    /// <summary>Pagination for VerificationInfo (page 1, page_size 50).</summary>
    public PageInfo? VerificationPageInfo { get; set; }
}
