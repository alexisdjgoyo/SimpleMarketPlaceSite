using MarketPlaceBackend.Models.Entities;

namespace MarketPlaceBackend.Repositories.Interfaces;

public interface IMessageRepository
{
    Task<Message?> GetByIdAsync(int id);
    Task<List<Message>> GetByConversationIdAsync(int conversationId);
    Task<Message> AddAsync(Message message);
    void Update(Message message);
    Task<int> GetUnreadCountAsync(int conversationId, int userId);
    Task MarkAsReadAsync(int messageId, int userId);
    Task MarkConversationAsReadAsync(int conversationId, int userId);
    Task<int> SaveChangesAsync();
}

