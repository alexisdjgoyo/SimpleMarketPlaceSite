using AutoMapper;
using MarketPlaceBackend.Models.DTOs.Users;
using MarketPlaceBackend.Models.Entities;

namespace MarketPlaceBackend.Helpers;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<User, UserDto>();
    }
}

