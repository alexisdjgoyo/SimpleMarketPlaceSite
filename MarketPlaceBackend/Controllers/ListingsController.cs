using Microsoft.AspNetCore.Mvc;
using MarketPlaceBackend.Models.DTOs.Listings;
using MarketPlaceBackend.Services.Interfaces;

namespace MarketPlaceBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ListingsController : ControllerBase
{
    private readonly IListingService _listingService;

    public ListingsController(IListingService listingService)
    {
        _listingService = listingService;
    }

    [HttpGet]
    public async Task<ActionResult<Models.DTOs.Common.PaginatedResponse<ListingDto>>> GetListings(
        [FromQuery] ListingQueryParams queryParams)
    {
        var result = await _listingService.GetListingsAsync(queryParams);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ListingDto>> GetListing(int id)
    {
        var listing = await _listingService.GetByIdAsync(id);
        
        if (listing == null)
        {
            return NotFound(new { message = "Listing not found" });
        }

        return Ok(listing);
    }
}

