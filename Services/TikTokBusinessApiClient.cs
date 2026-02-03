using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FastAct.Configuration;
using FastAct.Models.TikTok;
using Microsoft.Extensions.Options;

namespace FastAct.Services;

/// <summary>
/// HTTP client for TikTok Business API.
/// Endpoints: bc/get, bc/create, bc/partner/add, bc/advertiser/qualification/get
/// </summary>
public class TikTokBusinessApiClient : ITikTokBusinessApiClient
{
    private readonly HttpClient _httpClient;
    private readonly TikTokBusinessApiOptions _options;
    private readonly ILogger<TikTokBusinessApiClient> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public TikTokBusinessApiClient(HttpClient httpClient, IOptions<TikTokBusinessApiOptions> options, ILogger<TikTokBusinessApiClient> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
        var baseUrl = _options.BaseUrl.TrimEnd('/');
        _httpClient.BaseAddress = new Uri(baseUrl + "/");
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<TikTokApiResponse<TikTokBcGetResponseData>> GetBusinessCentersAsync(string accessToken, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default)
    {
        var query = $"open_api/v1.3/bc/get/?page={page}&page_size={pageSize}";
        var request = new HttpRequestMessage(HttpMethod.Get, query);
        request.Headers.Add("Access-Token", accessToken);
        return await SendAsync<TikTokBcGetResponseData>(request, cancellationToken).ConfigureAwait(false);
    }

    public async Task<TikTokApiResponse<TikTokBcCreateResponseData>> CreateBusinessCenterAsync(string accessToken, TikTokCreateBusinessCenterRequest body, CancellationToken cancellationToken = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "open_api/v1.3/bc/create/");
        request.Headers.Add("Access-Token", accessToken);
        request.Content = new StringContent(JsonSerializer.Serialize(body, JsonOptions), Encoding.UTF8, "application/json");
        return await SendAsync<TikTokBcCreateResponseData>(request, cancellationToken).ConfigureAwait(false);
    }

    public async Task<TikTokApiResponse<object>> AddPartnerAsync(string agencyAccessToken, TikTokAddPartnerRequest body, CancellationToken cancellationToken = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "open_api/v1.3/bc/partner/add/");
        request.Headers.Add("Access-Token", agencyAccessToken);
        request.Content = new StringContent(JsonSerializer.Serialize(body, JsonOptions), Encoding.UTF8, "application/json");
        return await SendAsync<object>(request, cancellationToken).ConfigureAwait(false);
    }

    public async Task<TikTokApiResponse<TikTokAdvertiserQualificationResponseData>> GetAdvertiserQualificationAsync(string agencyAccessToken, string bcId, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default)
    {
        var query = $"open_api/v1.3/bc/advertiser/qualification/get/?bc_id={Uri.EscapeDataString(bcId)}&page={page}&page_size={pageSize}";
        var request = new HttpRequestMessage(HttpMethod.Get, query);
        request.Headers.Add("Access-Token", agencyAccessToken);
        return await SendAsync<TikTokAdvertiserQualificationResponseData>(request, cancellationToken).ConfigureAwait(false);
    }

    public async Task<TikTokApiResponse<TikTokAdvertiserCreateResponseData>> CreateAdvertiserAsync(string agencyAccessToken, TikTokAdvertiserCreateRequest body, CancellationToken cancellationToken = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "open_api/v1.3/bc/advertiser/create/");
        request.Headers.Add("Access-Token", agencyAccessToken);
        request.Content = new StringContent(JsonSerializer.Serialize(body, JsonOptions), Encoding.UTF8, "application/json");
        return await SendAsync<TikTokAdvertiserCreateResponseData>(request, cancellationToken).ConfigureAwait(false);
    }

    public async Task<TikTokApiResponse<TikTokImageUploadResponseData>> UploadImageAsync(string agencyAccessToken, string bcId, Stream imageFile, string fileName, CancellationToken cancellationToken = default)
    {
        var content = new MultipartFormDataContent();
        content.Add(new StringContent(bcId), "bc_id");
        content.Add(new StreamContent(imageFile), "image_file", fileName);
        var request = new HttpRequestMessage(HttpMethod.Post, "open_api/v1.3/bc/image/upload/")
        {
            Content = content
        };
        request.Headers.Add("Access-Token", agencyAccessToken);
        return await SendAsync<TikTokImageUploadResponseData>(request, cancellationToken).ConfigureAwait(false);
    }

    public async Task<TikTokApiResponse<TikTokAdvertiserInfoResponseData>> GetAdvertiserInfoAsync(string agencyAccessToken, IReadOnlyList<string> advertiserIds, CancellationToken cancellationToken = default)
    {
        var idsJson = JsonSerializer.Serialize(advertiserIds);
        var query = $"open_api/v1.3/advertiser/info/?advertiser_ids={Uri.EscapeDataString(idsJson)}";
        var request = new HttpRequestMessage(HttpMethod.Get, query);
        request.Headers.Add("Access-Token", agencyAccessToken);
        return await SendAsync<TikTokAdvertiserInfoResponseData>(request, cancellationToken).ConfigureAwait(false);
    }

    public async Task<TikTokApiResponse<object>> UpdateAdvertiserAsync(string accessToken, TikTokAdvertiserUpdateRequest body, CancellationToken cancellationToken = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "open_api/v1.3/advertiser/update/");
        request.Headers.Add("Access-Token", accessToken);
        request.Content = new StringContent(JsonSerializer.Serialize(body, JsonOptions), Encoding.UTF8, "application/json");
        return await SendAsync<object>(request, cancellationToken).ConfigureAwait(false);
    }

    public async Task<TikTokApiResponse<TikTokUserInfoResponseData>> GetUserInfoAsync(string accessToken, CancellationToken cancellationToken = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "open_api/v1.1/user/info/");
        request.Headers.Add("Access-Token", accessToken);
        return await SendAsync<TikTokUserInfoResponseData>(request, cancellationToken).ConfigureAwait(false);
    }

    public async Task<TikTokApiResponse<object>> AssignAssetAsync(string accessToken, TikTokAssetAssignRequest body, CancellationToken cancellationToken = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "open_api/v1.3/bc/asset/assign/");
        request.Headers.Add("Access-Token", accessToken);
        request.Content = new StringContent(JsonSerializer.Serialize(body, JsonOptions), Encoding.UTF8, "application/json");
        return await SendAsync<object>(request, cancellationToken).ConfigureAwait(false);
    }

    private async Task<TikTokApiResponse<T>> SendAsync<T>(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("TikTok API error {StatusCode}: {Body}", response.StatusCode, body);
            return new TikTokApiResponse<T> { Code = (int)response.StatusCode, Message = body };
        }

        var parsed = JsonSerializer.Deserialize<TikTokApiResponse<T>>(body, JsonOptions);
        if (parsed == null)
            return new TikTokApiResponse<T> { Code = -1, Message = "Failed to parse response" };
        return parsed;
    }
}
