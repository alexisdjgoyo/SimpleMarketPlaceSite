using Microsoft.EntityFrameworkCore;
using MarketPlaceBackend.Data;
using MarketPlaceBackend.Models.DTOs.Listings;
using MarketPlaceBackend.Models.Entities;
using MarketPlaceBackend.Repositories.Interfaces;

namespace MarketPlaceBackend.Repositories.Implementations;

public class ListingRepository : IListingRepository
{
    private readonly ApplicationDbContext _context;

    public ListingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedResult<Listing>> GetListingsAsync(ListingQueryParams queryParams)
    {
        var query = _context.Listings
            .Include(l => l.User)
            .Include(l => l.Images.OrderBy(img => img.DisplayOrder))
            .Where(l => l.Status == ListingStatus.Active)
            .AsQueryable();

        // Apply filters
        if (!string.IsNullOrWhiteSpace(queryParams.Category))
        {
            query = query.Where(l => l.Category == queryParams.Category);
        }

        if (!string.IsNullOrWhiteSpace(queryParams.ListingType))
        {
            if (Enum.TryParse<ListingType>(queryParams.ListingType, out var listingType))
            {
                query = query.Where(l => l.ListingType == listingType);
            }
        }

        if (queryParams.MinPrice.HasValue)
        {
            query = query.Where(l => l.Price >= queryParams.MinPrice.Value);
        }

        if (queryParams.MaxPrice.HasValue)
        {
            query = query.Where(l => l.Price <= queryParams.MaxPrice.Value);
        }

        if (!string.IsNullOrWhiteSpace(queryParams.Search))
        {
            var searchLower = queryParams.Search.ToLower();
            query = query.Where(l => 
                l.Title.ToLower().Contains(searchLower) || 
                l.Description.ToLower().Contains(searchLower));
        }

        // Apply sorting
        query = queryParams.SortBy.ToLower() switch
        {
            "price" => queryParams.SortOrder.ToLower() == "asc"
                ? query.OrderBy(l => l.Price)
                : query.OrderByDescending(l => l.Price),
            "views" => queryParams.SortOrder.ToLower() == "asc"
                ? query.OrderBy(l => l.ViewCount)
                : query.OrderByDescending(l => l.ViewCount),
            _ => queryParams.SortOrder.ToLower() == "asc"
                ? query.OrderBy(l => l.CreatedAt)
                : query.OrderByDescending(l => l.CreatedAt)
        };

        // Get total count before pagination
        var totalCount = await query.CountAsync();

        // Apply pagination
        var skip = (queryParams.Page - 1) * queryParams.PageSize;
        var items = await query
            .Skip(skip)
            .Take(queryParams.PageSize)
            .ToListAsync();

        return new PaginatedResult<Listing>
        {
            Items = items,
            TotalCount = totalCount
        };
    }

    public async Task<Listing?> GetByIdAsync(int id)
    {
        return await _context.Listings
            .Include(l => l.User)
            .Include(l => l.Images.OrderBy(img => img.DisplayOrder))
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<Listing?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.Listings
            .Include(l => l.User)
            .Include(l => l.Images.OrderBy(img => img.DisplayOrder))
            .Include(l => l.Auction)
                .ThenInclude(a => a!.Bids.OrderByDescending(b => b.BidDate))
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<List<Listing>> GetByUserIdAsync(int userId)
    {
        return await _context.Listings
            .Include(l => l.Images)
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();
    }

    public async Task<PaginatedResult<Listing>> GetByUserIdAsync(int userId, int page, int pageSize, string? status = null)
    {
        var query = _context.Listings
            .Include(l => l.User)
            .Include(l => l.Images.OrderBy(img => img.DisplayOrder))
            .Where(l => l.UserId == userId && l.Status != ListingStatus.Deleted)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (Enum.TryParse<ListingStatus>(status, out var listingStatus))
            {
                query = query.Where(l => l.Status == listingStatus);
            }
        }

        var totalCount = await query.CountAsync();

        var skip = (page - 1) * pageSize;
        var items = await query
            .OrderByDescending(l => l.CreatedAt)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedResult<Listing>
        {
            Items = items,
            TotalCount = totalCount
        };
    }

    public async Task<Listing> AddAsync(Listing listing)
    {
        await _context.Listings.AddAsync(listing);
        return listing;
    }

    public void Update(Listing listing)
    {
        _context.Listings.Update(listing);
    }

    public void Delete(Listing listing)
    {
        _context.Listings.Remove(listing);
    }

    public async Task IncrementViewCountAsync(int listingId)
    {
        var listing = await _context.Listings.FindAsync(listingId);
        if (listing != null)
        {
            listing.ViewCount++;
            _context.Listings.Update(listing);
        }
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task<UserListingStats> GetUserListingStatsAsync(int userId)
    {
        var listings = await _context.Listings
            .Where(l => l.UserId == userId && l.Status != ListingStatus.Deleted)
            .ToListAsync();

        return new UserListingStats
        {
            TotalListings = listings.Count,
            ActiveListings = listings.Count(l => l.Status == ListingStatus.Active),
            SoldListings = listings.Count(l => l.Status == ListingStatus.Sold),
            AuctionListings = listings.Count(l => l.ListingType == ListingType.Auction),
            SaleListings = listings.Count(l => l.ListingType == ListingType.Sale),
            TotalViews = listings.Sum(l => l.ViewCount)
        };
    }
}

