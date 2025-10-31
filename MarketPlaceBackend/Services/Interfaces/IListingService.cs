using MarketPlaceBackend.Models.DTOs.Common;
using MarketPlaceBackend.Models.DTOs.Listings;

namespace MarketPlaceBackend.Services.Interfaces;

public interface IListingService
{
    Task<PaginatedResponse<ListingDto>> GetListingsAsync(ListingQueryParams queryParams);
    Task<ListingDto?> GetByIdAsync(int id);
    Task IncrementViewCountAsync(int listingId);
}

