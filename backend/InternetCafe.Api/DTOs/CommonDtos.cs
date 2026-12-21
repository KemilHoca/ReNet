namespace InternetCafe.Api.DTOs;

/// <summary>Bütün hata yanıtlarının ortak biçimi.</summary>
public class ErrorResponse
{
    public string Message { get; set; } = "";
}

/// <summary>Sayfalanmış liste yanıtı.</summary>
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public long TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
