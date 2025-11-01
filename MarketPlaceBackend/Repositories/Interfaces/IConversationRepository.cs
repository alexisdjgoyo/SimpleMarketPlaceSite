using MarketPlaceBackend.Models.Entities;

namespace MarketPlaceBackend.Repositories.Interfaces;

public interface IConversationRepository
{
    Task<Conversation?> GetByIdAsync(int id);
    Task<Conversation?> GetByIdWithMessagesAsync(int id);
    Task<Conversation?> GetByListingAndUsersAsync(int listingId, int buyerId, int sellerId);
    Task<List<Conversation>> GetByUserIdAsync(int userId);
    Task<Conversation> AddAsync(Conversation conversation);
    void Update(Conversation conversation);
    Task<int> SaveChangesAsync();
}

