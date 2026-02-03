using FastAct.Models;

namespace FastAct.Services;

/// <summary>
/// Service for business center operations (TikTok Business API).
/// Tokens are passed per request (obtained from other APIs before calling).
/// </summary>
public interface IBusinessCenterService
{
    /// <summary>GET open_api/v1.3/bc/get/?page=...&page_size=... — list of business centers + page_info. Uses accessToken.</summary>
    Task<BusinessCenterListResponse> GetBusinessCentersAsync(string accessToken, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default);

    /// <summary>POST open_api/v1.3/bc/create/ — create a new business center. Uses accessToken (user).</summary>
    Task<BusinessCenter> CreateBusinessCenterAsync(string accessToken, CreateBusinessCenterRequest request, CancellationToken cancellationToken = default);

    /// <summary>POST open_api/v1.3/bc/partner/add/ — add BC as partner in agency BC. Uses agencyAccessToken.</summary>
    Task AddPartnerAsync(string agencyAccessToken, AddPartnerRequest request, CancellationToken cancellationToken = default);

    /// <summary>GET open_api/v1.3/bc/advertiser/qualification/get/?bc_id=... — existing verifications within a BC + page_info. Uses agencyAccessToken.</summary>
    Task<VerificationInfoListResponse> GetVerificationInfoAsync(string agencyAccessToken, string bcId, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default);

    /// <summary>Run full flow: get list → create or add partner → get verification info. Uses accessToken (user) and agencyAccessToken.</summary>
    Task<BusinessCenterFlowResult> RunFlowAsync(string accessToken, string agencyAccessToken, CreateBusinessCenterRequest newBusinessCenterRequest, CancellationToken cancellationToken = default);

    /// <summary>POST open_api/v1.3/bc/asset/assign/ — assign ad account to user in BC. Uses user Access-Token.</summary>
    Task AssignAssetAsync(string accessToken, AssignAssetRequest request, CancellationToken cancellationToken = default);
}
