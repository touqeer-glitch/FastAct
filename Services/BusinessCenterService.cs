using FastAct.Configuration;
using FastAct.Models;
using FastAct.Models.TikTok;
using Microsoft.Extensions.Options;

namespace FastAct.Services;

/// <summary>
/// Business center service that calls TikTok Business API (bc/get, bc/create, bc/partner/add, bc/advertiser/qualification/get).
/// Uses AccessToken for get/create and AgencyAccessToken for partner/add and qualification/get.
/// </summary>
public class BusinessCenterService : IBusinessCenterService
{
    private readonly ITikTokBusinessApiClient _tikTok;
    private readonly TikTokBusinessApiOptions _options;
    private readonly ILogger<BusinessCenterService> _logger;

    public BusinessCenterService(ITikTokBusinessApiClient tikTok, IOptions<TikTokBusinessApiOptions> options, ILogger<BusinessCenterService> logger)
    {
        _tikTok = tikTok;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<IReadOnlyList<BusinessCenter>> GetBusinessCentersAsync(CancellationToken cancellationToken = default)
    {
        var response = await _tikTok.GetBusinessCentersAsync(_options.AccessToken, cancellationToken).ConfigureAwait(false);
        if (response.Code != 0 || response.Data?.List == null)
        {
            _logger.LogWarning("TikTok bc/get failed: Code={Code}, Message={Message}", response.Code, response.Message);
            return Array.Empty<BusinessCenter>();
        }
        return response.Data.List.Select(x => new BusinessCenter
        {
            Id = x.BcId,
            Name = x.BcName ?? string.Empty,
            TimeZone = x.Timezone,
            Currency = x.Currency,
            CreatedAt = default
        }).ToList();
    }

    public async Task<BusinessCenter> CreateBusinessCenterAsync(CreateBusinessCenterRequest request, CancellationToken cancellationToken = default)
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
        var response = await _tikTok.CreateBusinessCenterAsync(_options.AccessToken, body, cancellationToken).ConfigureAwait(false);
        if (response.Code != 0 || response.Data == null)
            throw new InvalidOperationException($"TikTok bc/create failed: Code={response.Code}, Message={response.Message}");
        return new BusinessCenter
        {
            Id = response.Data.BcId,
            Name = request.BcName,
            TimeZone = request.Timezone,
            Currency = request.Currency,
            CreatedAt = DateTime.UtcNow
        };
    }

    public async Task AddPartnerAsync(AddPartnerRequest request, CancellationToken cancellationToken = default)
    {
        var body = new TikTokAddPartnerRequest
        {
            BcId = request.BcId,
            PartnerId = request.PartnerId,
            AssetType = request.AssetType,
            AssetIds = request.AssetIds,
            AdvertiserRole = request.AdvertiserRole
        };
        var response = await _tikTok.AddPartnerAsync(_options.AgencyAccessToken, body, cancellationToken).ConfigureAwait(false);
        if (response.Code != 0)
            throw new InvalidOperationException($"TikTok bc/partner/add failed: Code={response.Code}, Message={response.Message}");
    }

    public async Task<IReadOnlyList<BusinessCenterVerificationInfo>> GetVerificationInfoAsync(string bcId, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default)
    {
        var response = await _tikTok.GetAdvertiserQualificationAsync(_options.AgencyAccessToken, bcId, page, pageSize, cancellationToken).ConfigureAwait(false);
        if (response.Code != 0 || response.Data?.List == null)
        {
            _logger.LogWarning("TikTok advertiser/qualification/get failed: Code={Code}, Message={Message}", response.Code, response.Message);
            return Array.Empty<BusinessCenterVerificationInfo>();
        }
        return response.Data.List.Select(x => new BusinessCenterVerificationInfo
        {
            BusinessCenterId = x.BcId ?? bcId,
            VerificationStatus = x.QualificationStatus ?? string.Empty,
            VerificationType = x.QualificationType
        }).ToList();
    }

    public async Task<BusinessCenterFlowResult> RunFlowAsync(CreateBusinessCenterRequest newBusinessCenterRequest, CancellationToken cancellationToken = default)
    {
        var businessCenters = await GetBusinessCentersAsync(cancellationToken).ConfigureAwait(false);
        var createdNew = false;
        var addedAsPartner = false;
        string? newOrPartnerId = null;

        if (businessCenters.Count == 0)
        {
            var newBc = await CreateBusinessCenterAsync(newBusinessCenterRequest, cancellationToken).ConfigureAwait(false);
            createdNew = true;
            newOrPartnerId = newBc.Id;
        }
        else
        {
            var newBc = await CreateBusinessCenterAsync(newBusinessCenterRequest, cancellationToken).ConfigureAwait(false);
            var agencyBcId = businessCenters[0].Id;
            await AddPartnerAsync(new AddPartnerRequest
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

        var verificationInfo = string.IsNullOrEmpty(newOrPartnerId)
            ? Array.Empty<BusinessCenterVerificationInfo>()
            : await GetVerificationInfoAsync(newOrPartnerId, 1, 50, cancellationToken).ConfigureAwait(false);
        var updatedBusinessCenters = await GetBusinessCentersAsync(cancellationToken).ConfigureAwait(false);

        return new BusinessCenterFlowResult
        {
            BusinessCenters = updatedBusinessCenters,
            CreatedNew = createdNew,
            AddedAsPartner = addedAsPartner,
            NewOrPartnerBusinessCenterId = newOrPartnerId,
            VerificationInfo = verificationInfo
        };
    }

    public async Task AssignAssetAsync(AssignAssetRequest request, CancellationToken cancellationToken = default)
    {
        var body = new TikTokAssetAssignRequest
        {
            BcId = request.BcId,
            UserId = request.UserId,
            AssetType = request.AssetType,
            AssetId = request.AssetId,
            AdvertiserRole = request.AdvertiserRole
        };
        var response = await _tikTok.AssignAssetAsync(_options.AccessToken, body, cancellationToken).ConfigureAwait(false);
        if (response.Code != 0)
            throw new InvalidOperationException($"TikTok bc/asset/assign failed: Code={response.Code}, Message={response.Message}");
    }
}
