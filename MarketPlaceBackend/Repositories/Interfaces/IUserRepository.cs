using MarketPlaceBackend.Models.Entities;

namespace MarketPlaceBackend.Repositories.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByUsernameAsync(string username);
    Task<bool> ExistsByEmailAsync(string email);
    Task<bool> ExistsByUsernameAsync(string username);
    Task<User> AddAsync(User user);
    void Update(User user);
    Task<int> SaveChangesAsync();
}

