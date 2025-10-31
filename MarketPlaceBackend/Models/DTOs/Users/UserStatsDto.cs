namespace MarketPlaceBackend.Models.DTOs.Users;

public class UserStatsDto
{
    public int TotalListings { get; set; }
    public int ActiveListings { get; set; }
    public int SoldListings { get; set; }
    public int AuctionListings { get; set; }
    public int SaleListings { get; set; }
    public int TotalViews { get; set; }
    public DateTime MemberSince { get; set; }
}

