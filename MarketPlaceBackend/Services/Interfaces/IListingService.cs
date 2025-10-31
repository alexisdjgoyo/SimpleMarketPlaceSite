using MarketPlaceBackend.Models.DTOs.Common;
using MarketPlaceBackend.Models.DTOs.Listings;

namespace MarketPlaceBackend.Services.Interfaces;

public interface IListingService
{
    Task<PaginatedResponse<ListingDto>> GetListingsAsync(ListingQueryParams queryParams);
    Task<ListingDto?> GetByIdAsync(int id);
    Task<ListingDto> CreateAsync(CreateListingDto createDto, int userId);
    Task<ListingDto?> UpdateAsync(int listingId, UpdateListingDto updateDto, int userId);
    Task<bool> DeleteAsync(int listingId, int userId);
    Task<PaginatedResponse<ListingDto>> GetMyListingsAsync(int userId, string? status = null);
    Task IncrementViewCountAsync(int listingId);
}

