using FastAct.Models;

namespace FastAct.Services;

/// <summary>
/// Service for user operations (TikTok Business API): GET user/info/ — Retrieve the User ID.
/// Uses user Access-Token.
/// </summary>
public interface IUserService
{
    /// <summary>GET open_api/v1.1/user/info/ — current user info (user_id).</summary>
    Task<UserInfo> GetUserInfoAsync(CancellationToken cancellationToken = default);
}
