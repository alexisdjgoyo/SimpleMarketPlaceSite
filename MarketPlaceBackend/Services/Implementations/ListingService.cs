using AutoMapper;
using MarketPlaceBackend.Models.DTOs.Common;
using MarketPlaceBackend.Models.DTOs.Listings;
using MarketPlaceBackend.Repositories.Interfaces;
using MarketPlaceBackend.Services.Interfaces;

namespace MarketPlaceBackend.Services.Implementations;

public class ListingService : IListingService
{
    private readonly IListingRepository _listingRepository;
    private readonly IMapper _mapper;

    public ListingService(
        IListingRepository listingRepository,
        IMapper mapper)
    {
        _listingRepository = listingRepository;
        _mapper = mapper;
    }

    public async Task<PaginatedResponse<ListingDto>> GetListingsAsync(ListingQueryParams queryParams)
    {
        // Validate pagination parameters
        if (queryParams.Page < 1) queryParams.Page = 1;
        if (queryParams.PageSize < 1 || queryParams.PageSize > 100) 
            queryParams.PageSize = 20;

        var result = await _listingRepository.GetListingsAsync(queryParams);

        var listingDtos = _mapper.Map<List<ListingDto>>(result.Items);

        var totalPages = (int)Math.Ceiling(result.TotalCount / (double)queryParams.PageSize);

        return new PaginatedResponse<ListingDto>
        {
            Data = listingDtos,
            Pagination = new PaginationInfo
            {
                CurrentPage = queryParams.Page,
                PageSize = queryParams.PageSize,
                TotalPages = totalPages,
                TotalCount = result.TotalCount
            }
        };
    }

    public async Task<ListingDto?> GetByIdAsync(int id)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        
        if (listing == null)
        {
            return null;
        }

        // Increment view count asynchronously (fire and forget)
        _ = Task.Run(async () =>
        {
            try
            {
                await _listingRepository.IncrementViewCountAsync(id);
                await _listingRepository.SaveChangesAsync();
            }
            catch
            {
                // Ignore errors in view count increment
            }
        });

        return _mapper.Map<ListingDto>(listing);
    }

    public async Task IncrementViewCountAsync(int listingId)
    {
        await _listingRepository.IncrementViewCountAsync(listingId);
        await _listingRepository.SaveChangesAsync();
    }
}

