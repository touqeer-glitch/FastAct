using FastAct.Models;
using FastAct.Services;
using Microsoft.AspNetCore.Mvc;

namespace FastAct.Controllers;

/// <summary>
/// API for TikTok Advertiser operations (flowchart: verified/unverified ad account, upload certificate, check approval, update).
/// 1. POST advertiser/create/ — create ad account (existing qualification: qualification_id; new verified: promotion_link, license_no, license_image_id; new unverified: promotion_link only). Uses Agency Access-Token.
/// 2. POST advertiser/upload-certificate/ — upload business certificate (multipart: bc_id, image_file). Uses Agency Access-Token.
/// 3. GET advertiser/info/ — check approval / get advertiser info. Uses Agency Access-Token.
/// 4. POST advertiser/update/ — update advertiser (name, address). Uses Agency Access-Token.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AdvertisersController : ControllerBase
{
    private readonly IAdvertiserService _advertiserService;
    private readonly ILogger<AdvertisersController> _logger;

    public AdvertisersController(IAdvertiserService advertiserService, ILogger<AdvertisersController> logger)
    {
        _advertiserService = advertiserService;
        _logger = logger;
    }

    /// <summary>
    /// Create a verified or unverified ad account (TikTok POST open_api/v1.3/bc/advertiser/create/).
    /// Existing qualification: set qualification_info.qualification_id.
    /// New verified: set qualification_info.promotion_link, license_no, license_image_id (use upload-certificate to get license_image_id).
    /// New unverified: set qualification_info.promotion_link only.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Advertiser), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Advertiser>> CreateAdvertiser([FromBody] CreateAdvertiserRequest request, CancellationToken cancellationToken)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.BcId))
            return BadRequest("bc_id is required.");
        if (request.AdvertiserInfo == null || string.IsNullOrWhiteSpace(request.AdvertiserInfo.Name))
            return BadRequest("advertiser_info.name is required.");
        if (request.CustomerInfo == null || string.IsNullOrWhiteSpace(request.CustomerInfo.Company))
            return BadRequest("customer_info.company is required.");
        var qi = request.QualificationInfo;
        if (qi == null)
            return BadRequest("qualification_info is required.");
        bool hasQualificationId = !string.IsNullOrWhiteSpace(qi.QualificationId);
        bool hasPromotionLink = !string.IsNullOrWhiteSpace(qi.PromotionLink);
        if (!hasQualificationId && !hasPromotionLink)
            return BadRequest("qualification_info must include qualification_id (existing) or promotion_link (new).");
        try
        {
            var advertiser = await _advertiserService.CreateAdvertiserAsync(request, cancellationToken).ConfigureAwait(false);
            return CreatedAtAction(nameof(GetAdvertiserInfo), new { advertiser_ids = new[] { advertiser.AdvertiserId } }, advertiser);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Upload business certificate (TikTok POST open_api/v1.3/bc/image/upload/). Multipart: bc_id, image_file.
    /// Returns image_id for use in create ad account (qualification_info.license_image_id).
    /// </summary>
    [HttpPost("upload-certificate")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ImageUploadResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ImageUploadResult>> UploadCertificate(
        [FromForm] string bc_id,
        [FromForm] IFormFile image_file,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(bc_id))
            return BadRequest("bc_id form field is required.");
        if (image_file == null || image_file.Length == 0)
            return BadRequest("image_file form field is required.");
        try
        {
            await using var stream = image_file.OpenReadStream();
            var result = await _advertiserService.UploadCertificateAsync(bc_id, stream, image_file.FileName, cancellationToken).ConfigureAwait(false);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Check for approval / get advertiser info (TikTok GET open_api/v1.3/advertiser/info/?advertiser_ids=...).
    /// </summary>
    [HttpGet("info")]
    [ProducesResponseType(typeof(IReadOnlyList<AdvertiserInfo>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<AdvertiserInfo>>> GetAdvertiserInfo(
        [FromQuery] string[]? advertiser_ids,
        CancellationToken cancellationToken = default)
    {
        var ids = advertiser_ids ?? Array.Empty<string>();
        if (ids.Length == 0)
            return BadRequest("advertiser_ids query parameter is required (e.g. ?advertiser_ids=id1&amp;advertiser_ids=id2).");
        var list = await _advertiserService.GetAdvertiserInfoAsync(ids, cancellationToken).ConfigureAwait(false);
        return Ok(list);
    }

    /// <summary>
    /// Update advertiser (TikTok POST open_api/v1.3/advertiser/update/). In case of update: advertiser_id, advertiser_name, address.
    /// </summary>
    [HttpPost("update")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateAdvertiser([FromBody] UpdateAdvertiserRequest request, CancellationToken cancellationToken)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.AdvertiserId))
            return BadRequest("advertiser_id is required.");
        try
        {
            await _advertiserService.UpdateAdvertiserAsync(request, cancellationToken).ConfigureAwait(false);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
