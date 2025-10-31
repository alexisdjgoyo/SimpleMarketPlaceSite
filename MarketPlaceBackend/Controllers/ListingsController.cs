using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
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

    [Authorize]
    [HttpGet("my")]
    public async Task<ActionResult<Models.DTOs.Common.PaginatedResponse<ListingDto>>> GetMyListings(
        [FromQuery] string? status = null)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _listingService.GetMyListingsAsync(userId, status);
        return Ok(result);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ListingDto>> CreateListing([FromBody] CreateListingDto createDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors.Select(e => e.ErrorMessage))
                .ToList();
            return BadRequest(new { message = "Error de validación", errors });
        }

        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        
        try
        {
            var listing = await _listingService.CreateAsync(createDto, userId);
            return CreatedAtAction(nameof(GetListing), new { id = listing.Id }, listing);
        }
        catch (FluentValidation.ValidationException ex)
        {
            var errors = ex.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(new { message = "Error de validación", errors });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<ActionResult<ListingDto>> UpdateListing(int id, UpdateListingDto updateDto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        
        try
        {
            var listing = await _listingService.UpdateAsync(id, updateDto, userId);
            
            if (listing == null)
            {
                return NotFound(new { message = "Listing not found" });
            }

            return Ok(listing);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteListing(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        
        try
        {
            var deleted = await _listingService.DeleteAsync(id, userId);
            
            if (!deleted)
            {
                return NotFound(new { message = "Listing not found" });
            }

            return NoContent();
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

