using FastAct.Configuration;
using FastAct.Models;
using FastAct.Models.TikTok;
using Microsoft.Extensions.Options;

namespace FastAct.Services;

/// <summary>
/// Business center service that calls TikTok Business API.
/// Tokens are passed per request (obtained from other APIs before calling).
/// </summary>
public class BusinessCenterService : IBusinessCenterService
{
    private readonly ITikTokBusinessApiClient _tikTok;
    private readonly ILogger<BusinessCenterService> _logger;

    public BusinessCenterService(ITikTokBusinessApiClient tikTok, ILogger<BusinessCenterService> logger)
    {
        _tikTok = tikTok;
        _logger = logger;
    }

    public async Task<BusinessCenterListResponse> GetBusinessCentersAsync(string accessToken, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default)
    {
        var response = await _tikTok.GetBusinessCentersAsync(accessToken, page, pageSize, cancellationToken).ConfigureAwait(false);
        if (response.Code != 0 || response.Data?.List == null)
        {
            _logger.LogWarning("TikTok bc/get failed: Code={Code}, Message={Message}", response.Code, response.Message);
            return new BusinessCenterListResponse { List = Array.Empty<BusinessCenter>(), PageInfo = new PageInfo() };
        }
        var list = response.Data.List.Select(x => new BusinessCenter
        {
            Id = x.BcInfo.BcId,
            Name = x.BcInfo.Name ?? string.Empty,
            Company = x.BcInfo.Company,
            TimeZone = x.BcInfo.Timezone,
            Currency = x.BcInfo.Currency,
            OrganizationType = x.BcInfo.OrganizationType,
            RegisteredArea = x.BcInfo.RegisteredArea,
            Status = x.BcInfo.Status,
            Type = x.BcInfo.Type,
            UserRole = x.UserRole
        }).ToList();
        var pageInfo = response.Data.PageInfo;
        return new BusinessCenterListResponse
        {
            List = list,
            PageInfo = pageInfo != null
                ? new PageInfo { Page = pageInfo.Page, PageSize = pageInfo.PageSize, TotalNumber = pageInfo.TotalNumber, TotalPage = pageInfo.TotalPage }
                : new PageInfo()
        };
    }

    public async Task<BusinessCenter> CreateBusinessCenterAsync(string accessToken, CreateBusinessCenterRequest request, CancellationToken cancellationToken = default)
    {
        var body = new TikTokCreateBusinessCenterRequest
        {
            Type = request.Type,
            RegisteredArea = request.RegisteredArea,
            CompanyName = request.CompanyName,
            BcName = request.BcName,
            Timezone = request.Timezone,
            Currency = request.Currency,
            ContactInfo = new TikTokContactInfo
            {
                SecondaryIndustry = request.ContactInfo.SecondaryIndustry,
                Name = request.ContactInfo.Name,
                Email = request.ContactInfo.Email,
                Phone = request.ContactInfo.Phone,
                PhoneRegionCode = request.ContactInfo.PhoneRegionCode
            }
        };
        var response = await _tikTok.CreateBusinessCenterAsync(accessToken, body, cancellationToken).ConfigureAwait(false);
        if (response.Code != 0 || response.Data == null)
            throw new InvalidOperationException($"TikTok bc/create failed: Code={response.Code}, Message={response.Message}");
        return new BusinessCenter
        {
            Id = response.Data.BcId,
            Name = request.BcName,
            Company = request.CompanyName,
            TimeZone = request.Timezone,
            Currency = request.Currency,
            RegisteredArea = request.RegisteredArea,
            Type = request.Type
        };
    }

    public async Task AddPartnerAsync(string agencyAccessToken, AddPartnerRequest request, CancellationToken cancellationToken = default)
    {
        var body = new TikTokAddPartnerRequest
        {
            BcId = request.BcId,
            PartnerId = request.PartnerId,
            AssetType = request.AssetType,
            AssetIds = request.AssetIds,
            AdvertiserRole = request.AdvertiserRole
        };
        var response = await _tikTok.AddPartnerAsync(agencyAccessToken, body, cancellationToken).ConfigureAwait(false);
        if (response.Code != 0)
            throw new InvalidOperationException($"TikTok bc/partner/add failed: Code={response.Code}, Message={response.Message}");
    }

    public async Task<VerificationInfoListResponse> GetVerificationInfoAsync(string agencyAccessToken, string bcId, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default)
    {
        var response = await _tikTok.GetAdvertiserQualificationAsync(agencyAccessToken, bcId, page, pageSize, cancellationToken).ConfigureAwait(false);
        if (response.Code != 0 || response.Data?.Qualifications == null)
        {
            _logger.LogWarning("TikTok advertiser/qualification/get failed: Code={Code}, Message={Message}", response.Code, response.Message);
            return new VerificationInfoListResponse { Qualifications = Array.Empty<BusinessCenterVerificationInfo>(), PageInfo = new PageInfo() };
        }
        var qualifications = response.Data.Qualifications.Select(x => new BusinessCenterVerificationInfo
        {
            QualificationId = x.QualificationId ?? string.Empty,
            RegionCode = x.RegionCode,
            LinkedAdvertiserCount = x.LinkedAdvertiserCount,
            Status = x.Status ?? string.Empty,
            OwnerAdvertiserId = x.OwnerAdvertiserId,
            CompanyName = x.CompanyName
        }).ToList();
        var pageInfo = response.Data.PageInfo;
        return new VerificationInfoListResponse
        {
            Qualifications = qualifications,
            PageInfo = pageInfo != null
                ? new PageInfo { Page = pageInfo.Page, PageSize = pageInfo.PageSize, TotalNumber = pageInfo.TotalNumber, TotalPage = pageInfo.TotalPage }
                : new PageInfo()
        };
    }

    public async Task<BusinessCenterFlowResult> RunFlowAsync(string accessToken, string agencyAccessToken, CreateBusinessCenterRequest newBusinessCenterRequest, CancellationToken cancellationToken = default)
    {
        var bcResponse = await GetBusinessCentersAsync(accessToken, 1, 50, cancellationToken).ConfigureAwait(false);
        var businessCenters = bcResponse.List;
        var createdNew = false;
        var addedAsPartner = false;
        string? newOrPartnerId = null;

        if (businessCenters.Count == 0)
        {
            var newBc = await CreateBusinessCenterAsync(accessToken, newBusinessCenterRequest, cancellationToken).ConfigureAwait(false);
            createdNew = true;
            newOrPartnerId = newBc.Id;
        }
        else
        {
            var newBc = await CreateBusinessCenterAsync(accessToken, newBusinessCenterRequest, cancellationToken).ConfigureAwait(false);
            var agencyBcId = businessCenters[0].Id;
            await AddPartnerAsync(agencyAccessToken, new AddPartnerRequest
            {
                BcId = agencyBcId,
                PartnerId = newBc.Id,
                AssetType = "ADVERTISER",
                AssetIds = Array.Empty<string>(),
                AdvertiserRole = "ADMIN"
            }, cancellationToken).ConfigureAwait(false);
            addedAsPartner = true;
            newOrPartnerId = newBc.Id;
        }

        var verificationResponse = string.IsNullOrEmpty(newOrPartnerId)
            ? new VerificationInfoListResponse { Qualifications = Array.Empty<BusinessCenterVerificationInfo>(), PageInfo = new PageInfo() }
            : await GetVerificationInfoAsync(agencyAccessToken, newOrPartnerId, 1, 50, cancellationToken).ConfigureAwait(false);
        var updatedResponse = await GetBusinessCentersAsync(accessToken, 1, 50, cancellationToken).ConfigureAwait(false);

        return new BusinessCenterFlowResult
        {
            BusinessCenters = updatedResponse.List,
            CreatedNew = createdNew,
            AddedAsPartner = addedAsPartner,
            NewOrPartnerBusinessCenterId = newOrPartnerId,
            VerificationInfo = verificationResponse.Qualifications,
            VerificationPageInfo = verificationResponse.PageInfo
        };
    }

    public async Task AssignAssetAsync(string accessToken, AssignAssetRequest request, CancellationToken cancellationToken = default)
    {
        var body = new TikTokAssetAssignRequest
        {
            BcId = request.BcId,
            UserId = request.UserId,
            AssetType = request.AssetType,
            AssetId = request.AssetId,
            AdvertiserRole = request.AdvertiserRole
        };
        var response = await _tikTok.AssignAssetAsync(accessToken, body, cancellationToken).ConfigureAwait(false);
        if (response.Code != 0)
            throw new InvalidOperationException($"TikTok bc/asset/assign failed: Code={response.Code}, Message={response.Message}");
    }
}
