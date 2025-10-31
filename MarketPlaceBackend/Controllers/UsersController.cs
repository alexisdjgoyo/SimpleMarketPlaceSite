using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using MarketPlaceBackend.Models.DTOs.Users;
using MarketPlaceBackend.Repositories.Interfaces;
using MarketPlaceBackend.Services.Interfaces;

namespace MarketPlaceBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IListingRepository _listingRepository;
    private readonly IMapper _mapper;

    public UsersController(
        IUserRepository userRepository,
        IListingRepository listingRepository,
        IMapper mapper)
    {
        _userRepository = userRepository;
        _listingRepository = listingRepository;
        _mapper = mapper;
    }

    [HttpGet("dashboard/stats")]
    public async Task<ActionResult<UserStatsDto>> GetDashboardStats()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        var listingStats = await _listingRepository.GetUserListingStatsAsync(userId);

        var stats = new UserStatsDto
        {
            TotalListings = listingStats.TotalListings,
            ActiveListings = listingStats.ActiveListings,
            SoldListings = listingStats.SoldListings,
            AuctionListings = listingStats.AuctionListings,
            SaleListings = listingStats.SaleListings,
            TotalViews = listingStats.TotalViews,
            MemberSince = user.CreatedAt
        };

        return Ok(stats);
    }

    [HttpGet("profile")]
    public async Task<ActionResult<UserDto>> GetProfile()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        return Ok(_mapper.Map<UserDto>(user));
    }
}

