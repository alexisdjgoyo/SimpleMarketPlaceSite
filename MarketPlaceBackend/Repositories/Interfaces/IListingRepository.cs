using MarketPlaceBackend.Models.DTOs.Listings;
using MarketPlaceBackend.Models.Entities;

namespace MarketPlaceBackend.Repositories.Interfaces;

public interface IListingRepository
{
    Task<PaginatedResult<Listing>> GetListingsAsync(ListingQueryParams queryParams);
    Task<Listing?> GetByIdAsync(int id);
    Task<Listing?> GetByIdWithDetailsAsync(int id);
    Task<List<Listing>> GetByUserIdAsync(int userId);
    Task<PaginatedResult<Listing>> GetByUserIdAsync(int userId, int page, int pageSize, string? status = null);
    Task<Listing> AddAsync(Listing listing);
    void Update(Listing listing);
    void Delete(Listing listing);
    Task IncrementViewCountAsync(int listingId);
    Task<int> SaveChangesAsync();
    Task<UserListingStats> GetUserListingStatsAsync(int userId);
}

public class UserListingStats
{
    public int TotalListings { get; set; }
    public int ActiveListings { get; set; }
    public int SoldListings { get; set; }
    public int AuctionListings { get; set; }
    public int SaleListings { get; set; }
    public int TotalViews { get; set; }
}

public class PaginatedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
}

