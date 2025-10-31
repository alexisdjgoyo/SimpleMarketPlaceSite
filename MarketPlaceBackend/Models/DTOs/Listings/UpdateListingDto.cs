namespace MarketPlaceBackend.Models.DTOs.Listings;

public class UpdateListingDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Condition { get; set; } = string.Empty;
    public string? Location { get; set; }
}

