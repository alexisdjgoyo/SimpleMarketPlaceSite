using MarketPlaceBackend.Models.DTOs.Listings;
using MarketPlaceBackend.Models.Entities;

namespace MarketPlaceBackend.Repositories.Interfaces;

public interface IListingRepository
{
    Task<PaginatedResult<Listing>> GetListingsAsync(ListingQueryParams queryParams);
    Task<Listing?> GetByIdAsync(int id);
    Task<Listing?> GetByIdWithDetailsAsync(int id);
    Task<List<Listing>> GetByUserIdAsync(int userId);
    Task<Listing> AddAsync(Listing listing);
    void Update(Listing listing);
    void Delete(Listing listing);
    Task IncrementViewCountAsync(int listingId);
    Task<int> SaveChangesAsync();
}

public class PaginatedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
}

