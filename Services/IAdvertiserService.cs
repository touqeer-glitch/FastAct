using FastAct.Models;

namespace FastAct.Services;

/// <summary>
/// Service for advertiser operations (TikTok Business API):
/// bc/advertiser/create/, bc/image/upload/, advertiser/info/, advertiser/update/
/// </summary>
public interface IAdvertiserService
{
    /// <summary>POST open_api/v1.3/bc/advertiser/create/ — create ad account (verified with qualification_id, or new verified/unverified with qualification_info).</summary>
    Task<Advertiser> CreateAdvertiserAsync(CreateAdvertiserRequest request, CancellationToken cancellationToken = default);

    /// <summary>POST open_api/v1.3/bc/image/upload/ — upload business certificate (multipart: bc_id, image_file).</summary>
    Task<ImageUploadResult> UploadCertificateAsync(string bcId, Stream imageFile, string fileName, CancellationToken cancellationToken = default);

    /// <summary>GET open_api/v1.3/advertiser/info/ — check approval / get advertiser info.</summary>
    Task<IReadOnlyList<AdvertiserInfo>> GetAdvertiserInfoAsync(IReadOnlyList<string> advertiserIds, CancellationToken cancellationToken = default);

    /// <summary>POST open_api/v1.3/advertiser/update/ — update advertiser (name, address).</summary>
    Task UpdateAdvertiserAsync(UpdateAdvertiserRequest request, CancellationToken cancellationToken = default);
}
