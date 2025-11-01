using MarketPlaceBackend.Models.DTOs.Messages;

namespace MarketPlaceBackend.Services.Interfaces;

public interface IMessageService
{
    Task<List<ConversationDto>> GetConversationsAsync(int userId);
    Task<ConversationDetailDto?> GetConversationAsync(int conversationId, int userId);
    Task<ConversationDto> CreateConversationAsync(CreateConversationDto dto, int userId);
    Task<MessageDto> SendMessageAsync(int conversationId, string content, int senderId);
    Task MarkMessageAsReadAsync(int messageId, int userId);
    Task MarkConversationAsReadAsync(int conversationId, int userId);
    Task<bool> DeleteConversationAsync(int conversationId, int userId);
    Task<int> GetUnreadCountAsync(int userId);
}

