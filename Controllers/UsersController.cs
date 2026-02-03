using FastAct.Models;
using FastAct.Services;
using Microsoft.AspNetCore.Mvc;

namespace FastAct.Controllers;

/// <summary>
/// API for TikTok User operations. Retrieve the User ID (GET open_api/v1.1/user/info/). Uses user Access-Token.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Retrieve the User ID (TikTok GET open_api/v1.1/user/info/). Uses user permanent auth code from config.
    /// Use this user_id when calling POST /api/BusinessCenters/asset/assign to assign an ad account to the user.
    /// </summary>
    [HttpGet("info")]
    [ProducesResponseType(typeof(UserInfo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserInfo>> GetUserInfo(CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userService.GetUserInfoAsync(cancellationToken).ConfigureAwait(false);
            return Ok(user);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
