namespace MarketPlaceBackend.Models.DTOs.Listings;

public class ListingQueryParams
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Category { get; set; }
    public string? ListingType { get; set; } // "Sale" or "Auction"
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Search { get; set; }
    public string SortBy { get; set; } = "createdAt"; // "createdAt", "price", "views"
    public string SortOrder { get; set; } = "desc"; // "asc" or "desc"
}

