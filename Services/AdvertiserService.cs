using FastAct.Configuration;
using FastAct.Models;
using FastAct.Models.TikTok;
using Microsoft.Extensions.Options;

namespace FastAct.Services;

/// <summary>
/// Advertiser service: create ad account, upload certificate, get info (approval), update advertiser.
/// Uses Agency Access-Token for create, upload, info; Access-Token for update (per flowchart).
/// </summary>
public class AdvertiserService : IAdvertiserService
{
    private readonly ITikTokBusinessApiClient _tikTok;
    private readonly TikTokBusinessApiOptions _options;
    private readonly ILogger<AdvertiserService> _logger;

    public AdvertiserService(ITikTokBusinessApiClient tikTok, IOptions<TikTokBusinessApiOptions> options, ILogger<AdvertiserService> logger)
    {
        _tikTok = tikTok;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<Advertiser> CreateAdvertiserAsync(CreateAdvertiserRequest request, CancellationToken cancellationToken = default)
    {
        var body = new TikTokAdvertiserCreateRequest
        {
            BcId = request.BcId,
            AdvertiserInfo = new TikTokAdvertiserInfo
            {
                Name = request.AdvertiserInfo.Name,
                Currency = request.AdvertiserInfo.Currency,
                Timezone = request.AdvertiserInfo.Timezone
            },
            CustomerInfo = new TikTokCustomerInfo
            {
                Company = request.CustomerInfo.Company,
                Industry = request.CustomerInfo.Industry,
                RegisteredArea = request.CustomerInfo.RegisteredArea
            },
            QualificationInfo = new TikTokQualificationInfo
            {
                QualificationId = request.QualificationInfo.QualificationId,
                PromotionLink = request.QualificationInfo.PromotionLink,
                LicenseNo = request.QualificationInfo.LicenseNo,
                LicenseImageId = request.QualificationInfo.LicenseImageId
            }
        };
        var response = await _tikTok.CreateAdvertiserAsync(_options.AgencyAccessToken, body, cancellationToken).ConfigureAwait(false);
        if (response.Code != 0 || response.Data?.AdvertiserId == null)
            throw new InvalidOperationException($"TikTok bc/advertiser/create failed: Code={response.Code}, Message={response.Message}");
        return new Advertiser { AdvertiserId = response.Data.AdvertiserId };
    }

    public async Task<ImageUploadResult> UploadCertificateAsync(string bcId, Stream imageFile, string fileName, CancellationToken cancellationToken = default)
    {
        var response = await _tikTok.UploadImageAsync(_options.AgencyAccessToken, bcId, imageFile, fileName, cancellationToken).ConfigureAwait(false);
        if (response.Code != 0 || response.Data?.ImageId == null)
            throw new InvalidOperationException($"TikTok bc/image/upload failed: Code={response.Code}, Message={response.Message}");
        return new ImageUploadResult { ImageId = response.Data.ImageId };
    }

    public async Task<IReadOnlyList<AdvertiserInfo>> GetAdvertiserInfoAsync(IReadOnlyList<string> advertiserIds, CancellationToken cancellationToken = default)
    {
        if (advertiserIds == null || advertiserIds.Count == 0)
            return Array.Empty<AdvertiserInfo>();
        var response = await _tikTok.GetAdvertiserInfoAsync(_options.AgencyAccessToken, advertiserIds, cancellationToken).ConfigureAwait(false);
        if (response.Code != 0 || response.Data?.List == null)
        {
            _logger.LogWarning("TikTok advertiser/info failed: Code={Code}, Message={Message}", response.Code, response.Message);
            return Array.Empty<AdvertiserInfo>();
        }
        return response.Data.List.Select(x => new AdvertiserInfo
        {
            AdvertiserId = x.AdvertiserId ?? string.Empty,
            AdvertiserName = x.AdvertiserName,
            Status = x.Status,
            ApprovalStatus = x.ApprovalStatus,
            Address = x.Address
        }).ToList();
    }

    public async Task UpdateAdvertiserAsync(UpdateAdvertiserRequest request, CancellationToken cancellationToken = default)
    {
        var body = new TikTokAdvertiserUpdateRequest
        {
            AdvertiserId = request.AdvertiserId,
            AdvertiserName = request.AdvertiserName,
            Address = request.Address
        };
        var response = await _tikTok.UpdateAdvertiserAsync(_options.AgencyAccessToken, body, cancellationToken).ConfigureAwait(false);
        if (response.Code != 0)
            throw new InvalidOperationException($"TikTok advertiser/update failed: Code={response.Code}, Message={response.Message}");
    }
}
