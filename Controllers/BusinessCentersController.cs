using FastAct.Models;
using FastAct.Services;
using Microsoft.AspNetCore.Mvc;

namespace FastAct.Controllers;

/// <summary>
/// API for TikTok Business Center operations.
/// Tokens are obtained from other APIs and passed per request via headers (Access-Token, Agency-Access-Token).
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
    /// 1. Get the list of Business Centers the user has access to (TikTok GET open_api/v1.3/bc/get/?page=1&amp;page_size=50).
    /// Pass Access-Token in header. BC ID from the response is needed for subsequent steps (create ad account, Top Up).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(BusinessCenterListResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<BusinessCenterListResponse>> GetBusinessCenters(
        [FromHeader(Name = "Access-Token")] string accessToken,
        [FromQuery] int page = 1,
        [FromQuery] int page_size = 50,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(accessToken))
            return Unauthorized("Access-Token header is required.");
        var response = await _businessCenterService.GetBusinessCentersAsync(accessToken, page, page_size, cancellationToken).ConfigureAwait(false);
        return Ok(response);
    }

    /// <summary>
    /// 2a. Create a new Business Center on behalf of the user (TikTok POST open_api/v1.3/bc/create/).
    /// The user whose Access-Token is used becomes admin of the new BC (no email invitation). Ad account access can be shared with this BC.
    /// Pass Access-Token. Body: type (SELF_SERVICE | SELF_SERVICE_AGENCY | NORMAL), registered_area, company_name, bc_name, timezone, currency, contact_info.
    /// For SELF_SERVICE/SELF_SERVICE_AGENCY: registered_area, company_name, currency and contact_info (name, email, phone, phone_region_code) required; secondary_industry required when type is SELF_SERVICE. Duplicate bc_name not supported; timezone cannot be changed after creation.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(BusinessCenter), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<BusinessCenter>> CreateBusinessCenter(
        [FromHeader(Name = "Access-Token")] string accessToken,
        [FromBody] CreateBusinessCenterRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(accessToken))
            return Unauthorized("Access-Token header is required.");
        if (request == null)
            return BadRequest("Request body is required.");
        var (isValid, errorMessage) = ValidateCreateBusinessCenterRequest(request);
        if (!isValid)
            return BadRequest(errorMessage);
        try
        {
            var bc = await _businessCenterService.CreateBusinessCenterAsync(accessToken, request, cancellationToken).ConfigureAwait(false);
            return CreatedAtAction(nameof(GetBusinessCenters), new { id = bc.Id }, bc);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    private static (bool isValid, string? errorMessage) ValidateCreateBusinessCenterRequest(CreateBusinessCenterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.BcName))
            return (false, "bc_name is required.");
        if (string.IsNullOrWhiteSpace(request.Timezone))
            return (false, "timezone is required.");
        var isSelfServiceType = string.Equals(request.Type, "SELF_SERVICE", StringComparison.OrdinalIgnoreCase)
            || string.Equals(request.Type, "SELF_SERVICE_AGENCY", StringComparison.OrdinalIgnoreCase);
        if (isSelfServiceType)
        {
            if (string.IsNullOrWhiteSpace(request.RegisteredArea))
                return (false, "registered_area is required when type is SELF_SERVICE or SELF_SERVICE_AGENCY.");
            if (string.IsNullOrWhiteSpace(request.CompanyName))
                return (false, "company_name is required when type is SELF_SERVICE or SELF_SERVICE_AGENCY.");
            if (string.IsNullOrWhiteSpace(request.Currency))
                return (false, "currency is required when type is SELF_SERVICE or SELF_SERVICE_AGENCY.");
            if (request.ContactInfo == null)
                return (false, "contact_info is required when type is SELF_SERVICE or SELF_SERVICE_AGENCY.");
            if (string.IsNullOrWhiteSpace(request.ContactInfo.Name))
                return (false, "contact_info.name is required when contact_info is passed.");
            if (string.IsNullOrWhiteSpace(request.ContactInfo.Email))
                return (false, "contact_info.email is required when contact_info is passed.");
            if (string.IsNullOrWhiteSpace(request.ContactInfo.Phone))
                return (false, "contact_info.phone is required when contact_info is passed.");
            if (string.IsNullOrWhiteSpace(request.ContactInfo.PhoneRegionCode))
                return (false, "contact_info.phone_region_code is required when contact_info is passed.");
            if (string.Equals(request.Type, "SELF_SERVICE", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(request.ContactInfo.SecondaryIndustry))
                return (false, "contact_info.secondary_industry is required when type is SELF_SERVICE and contact_info is passed.");
        }
        return (true, null);
    }

    /// <summary>
    /// 2b. Add new BC as partner in Agency BC and assign ad account (TikTok POST open_api/v1.3/bc/partner/add/).
    /// Use to add a partner and share the ad account (created in the previous step) with the newly established Business Center.
    /// Pass AGENCY access token in header: Agency-Access-Token. Body: bc_id (Agency BC ID), partner_id (Advertiser BC ID), asset_type (ADVERTISER), asset_ids (Ad Account IDs to share), advertiser_role (e.g. ADMIN).
    /// Note: Assets shared with a Partner BC cannot be further shared with any third BC.
    /// </summary>
    [HttpPost("partner")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> AddPartner(
        [FromHeader(Name = "Agency-Access-Token")] string agencyAccessToken,
        [FromBody] AddPartnerRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(agencyAccessToken))
            return Unauthorized("Agency-Access-Token header is required.");
        if (request == null || string.IsNullOrWhiteSpace(request.BcId) || string.IsNullOrWhiteSpace(request.PartnerId))
            return BadRequest("bc_id and partner_id are required.");
        try
        {
            await _businessCenterService.AddPartnerAsync(agencyAccessToken, request, cancellationToken).ConfigureAwait(false);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// 3. Get the list of Business Center Verification Info (TikTok GET open_api/v1.3/bc/advertiser/qualification/get/?bc_id=...&page=1&amp;page_size=50).
    /// Use to retrieve existing verifications within a Business Center. Pass AGENCY access token in header: Agency-Access-Token.
    /// </summary>
    [HttpGet("verification-info")]
    [ProducesResponseType(typeof(VerificationInfoListResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<VerificationInfoListResponse>> GetVerificationInfo(
        [FromHeader(Name = "Agency-Access-Token")] string agencyAccessToken,
        [FromQuery] string bc_id,
        [FromQuery] int page = 1,
        [FromQuery] int page_size = 50,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(agencyAccessToken))
            return Unauthorized("Agency-Access-Token header is required.");
        if (string.IsNullOrWhiteSpace(bc_id))
            return BadRequest("bc_id query parameter is required.");
        var response = await _businessCenterService.GetVerificationInfoAsync(agencyAccessToken, bc_id, page, page_size, cancellationToken).ConfigureAwait(false);
        return Ok(response);
    }

    /// <summary>
    /// Run full flow: (1) get list of BCs (2) if none → create new BC; if any → create new BC and add as partner in first agency BC (3) get verification info for the new/partner BC.
    /// Pass Access-Token (user) and Agency-Access-Token (used when adding partner and getting verification). Body: same as POST create (bc_name, company_name, contact_info, etc.).
    /// Result includes BusinessCenters, CreatedNew/AddedAsPartner, NewOrPartnerBusinessCenterId, VerificationInfo (existing verifications: qualification_id, status, region_code, etc.) and VerificationPageInfo.
    /// When AddedAsPartner is true, partner/add is called with empty asset_ids; call POST partner separately with ad account IDs to share assets with the new BC.
    /// </summary>
    [HttpPost("flow")]
    [ProducesResponseType(typeof(BusinessCenterFlowResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<BusinessCenterFlowResult>> RunFlow(
        [FromHeader(Name = "Access-Token")] string accessToken,
        [FromHeader(Name = "Agency-Access-Token")] string agencyAccessToken,
        [FromBody] CreateBusinessCenterRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(accessToken))
            return Unauthorized("Access-Token header is required.");
        if (string.IsNullOrWhiteSpace(agencyAccessToken))
            return Unauthorized("Agency-Access-Token header is required.");
        if (request == null)
            return BadRequest("Request body is required.");
        var (isValid, errorMessage) = ValidateCreateBusinessCenterRequest(request);
        if (!isValid)
            return BadRequest(errorMessage);
        try
        {
            var result = await _businessCenterService.RunFlowAsync(accessToken, agencyAccessToken, request, cancellationToken).ConfigureAwait(false);
            return Ok(result);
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
    public async Task<IActionResult> AssignAsset(
        [FromHeader(Name = "Access-Token")] string accessToken,
        [FromBody] AssignAssetRequest request, 
        CancellationToken cancellationToken)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.BcId) || string.IsNullOrWhiteSpace(request.UserId) || string.IsNullOrWhiteSpace(request.AssetId))
            return BadRequest("bc_id, user_id and asset_id are required.");
        try
        {
            await _businessCenterService.AssignAssetAsync(accessToken, request, cancellationToken).ConfigureAwait(false);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

}
