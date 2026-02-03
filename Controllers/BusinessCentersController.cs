using FastAct.Models;
using FastAct.Services;
using Microsoft.AspNetCore.Mvc;

namespace FastAct.Controllers;

/// <summary>
/// API for TikTok Business Center operations.
/// 1. GET bc/get/ — list business centers (Access-Token: user permanent auth code)
/// 2. POST bc/create/ — create BC (Access-Token: user permanent auth code)
/// 3. POST bc/partner/add/ — add partner (Access-Token: agency permanent auth token)
/// 4. GET bc/advertiser/qualification/get/?bc_id=... — verification info (Access-Token: agency token)
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class BusinessCentersController : ControllerBase
{
    private readonly IBusinessCenterService _businessCenterService;
    private readonly ILogger<BusinessCentersController> _logger;

    public BusinessCentersController(IBusinessCenterService businessCenterService, ILogger<BusinessCentersController> logger)
    {
        _businessCenterService = businessCenterService;
        _logger = logger;
    }

    /// <summary>
    /// 1. Get the list of business centers (TikTok GET open_api/v1.3/bc/get/).
    /// Uses Access-Token from config (user_permanent_auth_code).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<BusinessCenter>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<BusinessCenter>>> GetBusinessCenters(CancellationToken cancellationToken)
    {
        var list = await _businessCenterService.GetBusinessCentersAsync(cancellationToken).ConfigureAwait(false);
        return Ok(list);
    }

    /// <summary>
    /// 2a. Create a new business center (TikTok POST open_api/v1.3/bc/create/).
    /// Body matches TikTok: type, registered_area, company_name, bc_name, timezone, currency, contact_info.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(BusinessCenter), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BusinessCenter>> CreateBusinessCenter([FromBody] CreateBusinessCenterRequest request, CancellationToken cancellationToken)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.BcName) || string.IsNullOrWhiteSpace(request.CompanyName))
            return BadRequest("bc_name and company_name are required.");
        if (request.ContactInfo == null || string.IsNullOrWhiteSpace(request.ContactInfo.Email) || string.IsNullOrWhiteSpace(request.ContactInfo.Name))
            return BadRequest("contact_info.name and contact_info.email are required.");
        try
        {
            var bc = await _businessCenterService.CreateBusinessCenterAsync(request, cancellationToken).ConfigureAwait(false);
            return CreatedAtAction(nameof(GetBusinessCenters), new { id = bc.Id }, bc);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// 2b. Add new business center as partner in agency business center (TikTok POST open_api/v1.3/bc/partner/add/).
    /// Body: bc_id (Agency BC ID), partner_id (Advertiser BC ID), asset_type, asset_ids, advertiser_role.
    /// Uses Agency Access-Token from config.
    /// </summary>
    [HttpPost("partner")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddPartner([FromBody] AddPartnerRequest request, CancellationToken cancellationToken)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.BcId) || string.IsNullOrWhiteSpace(request.PartnerId))
            return BadRequest("bc_id and partner_id are required.");
        try
        {
            await _businessCenterService.AddPartnerAsync(request, cancellationToken).ConfigureAwait(false);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Assign the Ad account to a user in the business center (TikTok POST open_api/v1.3/bc/asset/assign/).
    /// Body: bc_id, user_id (from GET /api/Users/info), asset_type (ADVERTISER), asset_id (Ad Account ID), advertiser_role (ADMIN).
    /// Uses user Access-Token from config.
    /// </summary>
    [HttpPost("asset/assign")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AssignAsset([FromBody] AssignAssetRequest request, CancellationToken cancellationToken)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.BcId) || string.IsNullOrWhiteSpace(request.UserId) || string.IsNullOrWhiteSpace(request.AssetId))
            return BadRequest("bc_id, user_id and asset_id are required.");
        try
        {
            await _businessCenterService.AssignAssetAsync(request, cancellationToken).ConfigureAwait(false);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// 3. Get the list of Business Center Verification Info (TikTok GET open_api/v1.3/bc/advertiser/qualification/get/?bc_id=...&page=1&page_size=50).
    /// Uses Agency Access-Token from config.
    /// </summary>
    [HttpGet("verification-info")]
    [ProducesResponseType(typeof(IReadOnlyList<BusinessCenterVerificationInfo>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<BusinessCenterVerificationInfo>>> GetVerificationInfo(
        [FromQuery] string bc_id,
        [FromQuery] int page = 1,
        [FromQuery] int page_size = 50,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(bc_id))
            return BadRequest("bc_id query parameter is required.");
        var list = await _businessCenterService.GetVerificationInfoAsync(bc_id, page, page_size, cancellationToken).ConfigureAwait(false);
        return Ok(list);
    }

    /// <summary>
    /// Run full flow: get list → if none create new BC, else create and add as partner → get verification info.
    /// </summary>
    [HttpPost("flow")]
    [ProducesResponseType(typeof(BusinessCenterFlowResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BusinessCenterFlowResult>> RunFlow([FromBody] CreateBusinessCenterRequest request, CancellationToken cancellationToken)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.BcName) || string.IsNullOrWhiteSpace(request.CompanyName))
            return BadRequest("bc_name and company_name are required.");
        if (request.ContactInfo == null || string.IsNullOrWhiteSpace(request.ContactInfo.Email) || string.IsNullOrWhiteSpace(request.ContactInfo.Name))
            return BadRequest("contact_info.name and contact_info.email are required.");
        try
        {
            var result = await _businessCenterService.RunFlowAsync(request, cancellationToken).ConfigureAwait(false);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
