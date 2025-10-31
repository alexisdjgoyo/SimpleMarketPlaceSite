namespace MarketPlaceBackend.Models.Entities;

public class Auction
{
    public int Id { get; set; }
    public int ListingId { get; set; }
    public decimal StartingPrice { get; set; }
    public decimal CurrentPrice { get; set; }
    public decimal? ReservePrice { get; set; }
    public decimal BidIncrement { get; set; } = 1.00m;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int? WinningBidId { get; set; }
    public int BidCount { get; set; } = 0;
    public AuctionStatus Status { get; set; } = AuctionStatus.Active;
    
    // Navigation
    public Listing Listing { get; set; } = null!;
    public ICollection<Bid> Bids { get; set; } = new List<Bid>();
    public Bid? WinningBid { get; set; }
}

public enum AuctionStatus
{
    Active,
    Ended,
    Cancelled
}

