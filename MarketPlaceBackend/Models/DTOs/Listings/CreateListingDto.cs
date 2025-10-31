using MarketPlaceBackend.Models.Entities;

namespace MarketPlaceBackend.Models.DTOs.Listings;

public class CreateListingDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Condition { get; set; } = string.Empty;
    public string? Location { get; set; }
    public ListingType ListingType { get; set; }
    public List<CreateListingImageDto> Images { get; set; } = new();
}

public class CreateListingImageDto
{
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public int DisplayOrder { get; set; }
}

