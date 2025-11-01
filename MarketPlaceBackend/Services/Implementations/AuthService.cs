using AutoMapper;
using MarketPlaceBackend.Exceptions;
using MarketPlaceBackend.Helpers;
using MarketPlaceBackend.Models.DTOs.Auth;
using MarketPlaceBackend.Models.DTOs.Users;
using MarketPlaceBackend.Models.Entities;
using MarketPlaceBackend.Repositories.Interfaces;
using MarketPlaceBackend.Services.Interfaces;

namespace MarketPlaceBackend.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly JwtHelper _jwtHelper;
    private readonly IMapper _mapper;

    public AuthService(
        IUserRepository userRepository,
        JwtHelper jwtHelper,
        IMapper mapper)
    {
        _userRepository = userRepository;
        _jwtHelper = jwtHelper;
        _mapper = mapper;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        // Validate if email already exists
        if (await _userRepository.ExistsByEmailAsync(request.Email))
        {
            throw new ConflictException("Email already exists");
        }

        // Validate if username already exists
        if (await _userRepository.ExistsByUsernameAsync(request.Username))
        {
            throw new ConflictException("Username already exists");
        }

        // Create user
        var user = new User
        {
            Email = request.Email,
            Username = request.Username,
            PasswordHash = PasswordHelper.HashPassword(request.Password),
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        // Generate token
        var token = _jwtHelper.GenerateToken(user);

        return new AuthResponseDto
        {
            Token = token,
            User = _mapper.Map<UserDto>(user)
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        // Find user by email
        var user = await _userRepository.GetByEmailAsync(request.Email);

        if (user == null)
        {
            throw new UnauthorizedException("Invalid credentials");
        }

        // Verify password
        if (!PasswordHelper.VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid credentials");
        }

        // Verify if user is active
        if (!user.IsActive)
        {
            throw new UnauthorizedException("Account is disabled");
        }

        // Update last login date
        user.LastLoginAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;
        _userRepository.Update(user);
        await _userRepository.SaveChangesAsync();

        // Generate token
        var token = _jwtHelper.GenerateToken(user);

        return new AuthResponseDto
        {
            Token = token,
            User = _mapper.Map<UserDto>(user)
        };
    }

    public async Task<UserDto> GetUserByIdAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        
        if (user == null)
        {
            throw new UnauthorizedException("User not found");
        }

        return _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> UpdateUserAsync(int userId, UpdateUserDto updateDto)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        
        if (user == null)
        {
            throw new UnauthorizedException("User not found");
        }

        // Check if username is being changed and if new username already exists
        if (user.Username != updateDto.Username && await _userRepository.ExistsByUsernameAsync(updateDto.Username))
        {
            throw new ConflictException("El nombre de usuario ya está en uso");
        }

        // Update properties
        user.Username = updateDto.Username;
        user.FirstName = updateDto.FirstName;
        user.LastName = updateDto.LastName;
        user.PhoneNumber = updateDto.PhoneNumber;
        user.ProfileImageUrl = updateDto.ProfileImageUrl;
        user.UpdatedAt = DateTime.UtcNow;

        _userRepository.Update(user);
        await _userRepository.SaveChangesAsync();

        return _mapper.Map<UserDto>(user);
    }
}

