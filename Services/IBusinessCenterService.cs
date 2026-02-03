using FastAct.Models;

namespace FastAct.Services;

/// <summary>
/// Service for business center operations (TikTok Business API):
/// 1. GET bc/get/ — list business centers
/// 2. POST bc/create/ or POST bc/partner/add/
/// 3. GET bc/advertiser/qualification/get/ — verification info
/// </summary>
public interface IBusinessCenterService
{
    /// <summary>GET open_api/v1.3/bc/get/ — list of business centers.</summary>
    Task<IReadOnlyList<BusinessCenter>> GetBusinessCentersAsync(CancellationToken cancellationToken = default);

    /// <summary>POST open_api/v1.3/bc/create/ — create a new business center.</summary>
    Task<BusinessCenter> CreateBusinessCenterAsync(CreateBusinessCenterRequest request, CancellationToken cancellationToken = default);

    /// <summary>POST open_api/v1.3/bc/partner/add/ — add BC as partner in agency BC.</summary>
    Task AddPartnerAsync(AddPartnerRequest request, CancellationToken cancellationToken = default);

    /// <summary>GET open_api/v1.3/bc/advertiser/qualification/get/?bc_id=...&page=...&page_size=... — verification/qualification info.</summary>
    Task<IReadOnlyList<BusinessCenterVerificationInfo>> GetVerificationInfoAsync(string bcId, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default);

    /// <summary>Run full flow: get list → create or add partner → get verification info.</summary>
    Task<BusinessCenterFlowResult> RunFlowAsync(CreateBusinessCenterRequest newBusinessCenterRequest, CancellationToken cancellationToken = default);

    /// <summary>POST open_api/v1.3/bc/asset/assign/ — assign ad account to user in BC. Uses user Access-Token.</summary>
    Task AssignAssetAsync(AssignAssetRequest request, CancellationToken cancellationToken = default);
}
