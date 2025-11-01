using AutoMapper;
using MarketPlaceBackend.Models.DTOs.Listings;
using MarketPlaceBackend.Models.DTOs.Messages;
using MarketPlaceBackend.Models.DTOs.Users;
using MarketPlaceBackend.Models.Entities;

namespace MarketPlaceBackend.Helpers;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        // User mappings
        CreateMap<User, UserDto>();
        CreateMap<User, UserSummaryDto>();

        // Listing mappings
        CreateMap<Listing, ListingDto>()
            .ForMember(dest => dest.ListingType, opt => opt.MapFrom(src => src.ListingType.ToString()))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images.OrderBy(img => img.DisplayOrder)));

        CreateMap<ListingImage, ListingImageDto>();
        
        // Create/Update mappings (no reverse mapping needed for DTOs to Entities)
        
        // Message mappings
        CreateMap<Message, MessageDto>();
        CreateMap<User, UserSummaryDto>();
    }
}

