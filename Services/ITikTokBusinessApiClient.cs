using FastAct.Models.TikTok;

namespace FastAct.Services;

/// <summary>
/// HTTP client for TikTok Business API (business-api.tiktok.com).
/// </summary>
public interface ITikTokBusinessApiClient
{
    /// <summary>
    /// GET open_api/v1.3/bc/get/?page=...&page_size=... with Access-Token.
    /// </summary>
    Task<TikTokApiResponse<TikTokBcGetResponseData>> GetBusinessCentersAsync(string accessToken, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default);

    /// <summary>
    /// POST open_api/v1.3/bc/create/ with Access-Token and JSON body.
    /// </summary>
    Task<TikTokApiResponse<TikTokBcCreateResponseData>> CreateBusinessCenterAsync(string accessToken, TikTokCreateBusinessCenterRequest body, CancellationToken cancellationToken = default);

    /// <summary>
    /// POST open_api/v1.3/bc/partner/add/ with Agency Access-Token and JSON body.
    /// </summary>
    Task<TikTokApiResponse<object>> AddPartnerAsync(string agencyAccessToken, TikTokAddPartnerRequest body, CancellationToken cancellationToken = default);

    /// <summary>
    /// GET open_api/v1.3/bc/advertiser/qualification/get/?bc_id=...&page=...&page_size=... with Agency Access-Token.
    /// </summary>
    Task<TikTokApiResponse<TikTokAdvertiserQualificationResponseData>> GetAdvertiserQualificationAsync(string agencyAccessToken, string bcId, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default);

    /// <summary>
    /// POST open_api/v1.3/bc/advertiser/create/ with Agency Access-Token and JSON body.
    /// </summary>
    Task<TikTokApiResponse<TikTokAdvertiserCreateResponseData>> CreateAdvertiserAsync(string agencyAccessToken, TikTokAdvertiserCreateRequest body, CancellationToken cancellationToken = default);

    /// <summary>
    /// POST open_api/v1.3/bc/image/upload/ with Agency Access-Token and multipart form (bc_id, image_file).
    /// </summary>
    Task<TikTokApiResponse<TikTokImageUploadResponseData>> UploadImageAsync(string agencyAccessToken, string bcId, Stream imageFile, string fileName, CancellationToken cancellationToken = default);

    /// <summary>
    /// GET open_api/v1.3/advertiser/info/?advertiser_ids=... with Agency Access-Token.
    /// </summary>
    Task<TikTokApiResponse<TikTokAdvertiserInfoResponseData>> GetAdvertiserInfoAsync(string agencyAccessToken, IReadOnlyList<string> advertiserIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// POST open_api/v1.3/advertiser/update/ with Access-Token and JSON body.
    /// </summary>
    Task<TikTokApiResponse<object>> UpdateAdvertiserAsync(string accessToken, TikTokAdvertiserUpdateRequest body, CancellationToken cancellationToken = default);

    /// <summary>
    /// GET open_api/v1.1/user/info/ with Access-Token (user permanent auth code). Retrieve the User ID.
    /// </summary>
    Task<TikTokApiResponse<TikTokUserInfoResponseData>> GetUserInfoAsync(string accessToken, CancellationToken cancellationToken = default);

    /// <summary>
    /// POST open_api/v1.3/bc/asset/assign/ with Access-Token (user permanent auth code). Assign the Ad account to user in BC.
    /// </summary>
    Task<TikTokApiResponse<object>> AssignAssetAsync(string accessToken, TikTokAssetAssignRequest body, CancellationToken cancellationToken = default);
}
