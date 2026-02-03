namespace FastAct.Models;

/// <summary>
/// Response for GET list of Business Center verification/qualification info: qualifications + page_info (per TikTok API).
/// </summary>
public class VerificationInfoListResponse
{
    public IReadOnlyList<BusinessCenterVerificationInfo> Qualifications { get; set; } = Array.Empty<BusinessCenterVerificationInfo>();
    public PageInfo PageInfo { get; set; } = new();
}
