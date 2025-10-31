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

    public async Task<ListingDto> CreateAsync(CreateListingDto createDto, int userId)
    {
        var listing = new Models.Entities.Listing
        {
            UserId = userId,
            Title = createDto.Title,
            Description = createDto.Description,
            Price = createDto.Price,
            Category = createDto.Category,
            Condition = createDto.Condition,
            Location = createDto.Location,
            ListingType = createDto.ListingType,
            Status = Models.Entities.ListingStatus.Active,
            ViewCount = 0,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Add images
        foreach (var imageDto in createDto.Images.OrderBy(img => img.DisplayOrder))
        {
            listing.Images.Add(new Models.Entities.ListingImage
            {
                ImageUrl = imageDto.ImageUrl,
                IsPrimary = imageDto.IsPrimary,
                DisplayOrder = imageDto.DisplayOrder,
                CreatedAt = DateTime.UtcNow
            });
        }

        await _listingRepository.AddAsync(listing);
        await _listingRepository.SaveChangesAsync();

        // Reload with relations
        var createdListing = await _listingRepository.GetByIdAsync(listing.Id);
        return _mapper.Map<ListingDto>(createdListing!);
    }

    public async Task<ListingDto?> UpdateAsync(int listingId, UpdateListingDto updateDto, int userId)
    {
        var listing = await _listingRepository.GetByIdAsync(listingId);
        
        if (listing == null)
        {
            return null;
        }

        // Verify ownership
        if (listing.UserId != userId)
        {
            throw new UnauthorizedAccessException("No tienes permiso para editar este anuncio");
        }

        // Update properties
        listing.Title = updateDto.Title;
        listing.Description = updateDto.Description;
        listing.Price = updateDto.Price;
        listing.Category = updateDto.Category;
        listing.Condition = updateDto.Condition;
        listing.Location = updateDto.Location;
        listing.UpdatedAt = DateTime.UtcNow;

        _listingRepository.Update(listing);
        await _listingRepository.SaveChangesAsync();

        // Reload with relations
        var updatedListing = await _listingRepository.GetByIdAsync(listingId);
        return _mapper.Map<ListingDto>(updatedListing!);
    }

    public async Task<bool> DeleteAsync(int listingId, int userId)
    {
        var listing = await _listingRepository.GetByIdAsync(listingId);
        
        if (listing == null)
        {
            return false;
        }

        // Verify ownership
        if (listing.UserId != userId)
        {
            throw new UnauthorizedAccessException("No tienes permiso para eliminar este anuncio");
        }

        // Soft delete - mark as deleted instead of removing
        listing.Status = Models.Entities.ListingStatus.Deleted;
        listing.UpdatedAt = DateTime.UtcNow;
        _listingRepository.Update(listing);
        await _listingRepository.SaveChangesAsync();

        return true;
    }

    public async Task<PaginatedResponse<ListingDto>> GetMyListingsAsync(int userId, string? status = null)
    {
        const int defaultPageSize = 20;
        var result = await _listingRepository.GetByUserIdAsync(userId, 1, 100, status);

        var listingDtos = _mapper.Map<List<ListingDto>>(result.Items);

        return new PaginatedResponse<ListingDto>
        {
            Data = listingDtos,
            Pagination = new PaginationInfo
            {
                CurrentPage = 1,
                PageSize = defaultPageSize,
                TotalPages = (int)Math.Ceiling(result.TotalCount / (double)defaultPageSize),
                TotalCount = result.TotalCount
            }
        };
    }
}

