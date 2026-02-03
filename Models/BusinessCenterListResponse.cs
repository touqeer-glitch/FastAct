namespace FastAct.Models;

/// <summary>
/// Response for GET list of business centers: list + page_info (per TikTok bc/get API).
/// </summary>
public class BusinessCenterListResponse
{
    public IReadOnlyList<BusinessCenter> List { get; set; } = Array.Empty<BusinessCenter>();
    public PageInfo PageInfo { get; set; } = new();
}

public class PageInfo
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalNumber { get; set; }
    public int TotalPage { get; set; }
}
