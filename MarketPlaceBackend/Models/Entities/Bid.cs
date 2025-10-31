namespace MarketPlaceBackend.Models.Entities;

public class Bid
{
    public int Id { get; set; }
    public int AuctionId { get; set; }
    public int UserId { get; set; }
    public decimal Amount { get; set; }
    public DateTime BidDate { get; set; } = DateTime.UtcNow;
    public bool IsWinning { get; set; } = false;
    
    // Navigation
    public Auction Auction { get; set; } = null!;
    public User User { get; set; } = null!;
}

