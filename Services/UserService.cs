using FastAct.Configuration;
using FastAct.Models;
using FastAct.Models.TikTok;
using Microsoft.Extensions.Options;

namespace FastAct.Services;

/// <summary>
/// User service: GET user/info/ — Retrieve the User ID. Uses AccessToken (user permanent auth code).
/// </summary>
public class UserService : IUserService
{
    private readonly ITikTokBusinessApiClient _tikTok;
    private readonly TikTokBusinessApiOptions _options;
    private readonly ILogger<UserService> _logger;

    public UserService(ITikTokBusinessApiClient tikTok, IOptions<TikTokBusinessApiOptions> options, ILogger<UserService> logger)
    {
        _tikTok = tikTok;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<UserInfo> GetUserInfoAsync(CancellationToken cancellationToken = default)
    {
        var response = await _tikTok.GetUserInfoAsync(_options.AccessToken, cancellationToken).ConfigureAwait(false);
        if (response.Code != 0 || response.Data == null)
            throw new InvalidOperationException($"TikTok user/info failed: Code={response.Code}, Message={response.Message}");
        var d = response.Data;
        var userId = d.UserId ?? d.OpenId ?? string.Empty;
        if (string.IsNullOrEmpty(userId))
            throw new InvalidOperationException("TikTok user/info did not return user_id or open_id.");
        return new UserInfo
        {
            UserId = userId,
            OpenId = d.OpenId,
            DisplayName = d.DisplayName
        };
    }
}
