using Microsoft.EntityFrameworkCore;
using MarketPlaceBackend.Data;
using MarketPlaceBackend.Models.Entities;
using MarketPlaceBackend.Repositories.Interfaces;

namespace MarketPlaceBackend.Repositories.Implementations;

public class MessageRepository : IMessageRepository
{
    private readonly ApplicationDbContext _context;

    public MessageRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Message?> GetByIdAsync(int id)
    {
        return await _context.Messages
            .Include(m => m.Sender)
            .Include(m => m.Conversation)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<List<Message>> GetByConversationIdAsync(int conversationId)
    {
        return await _context.Messages
            .Include(m => m.Sender)
            .Where(m => m.ConversationId == conversationId)
            .OrderBy(m => m.SentAt)
            .ToListAsync();
    }

    public async Task<Message> AddAsync(Message message)
    {
        await _context.Messages.AddAsync(message);
        return message;
    }

    public void Update(Message message)
    {
        _context.Messages.Update(message);
    }

    public async Task<int> GetUnreadCountAsync(int conversationId, int userId)
    {
        return await _context.Messages
            .CountAsync(m => 
                m.ConversationId == conversationId && 
                m.SenderId != userId && 
                !m.IsRead);
    }

    public async Task MarkAsReadAsync(int messageId, int userId)
    {
        var message = await _context.Messages
            .FirstOrDefaultAsync(m => m.Id == messageId && m.SenderId != userId);

        if (message != null && !message.IsRead)
        {
            message.IsRead = true;
            message.ReadAt = DateTime.UtcNow;
            _context.Messages.Update(message);
        }
    }

    public async Task MarkConversationAsReadAsync(int conversationId, int userId)
    {
        var unreadMessages = await _context.Messages
            .Where(m => 
                m.ConversationId == conversationId && 
                m.SenderId != userId && 
                !m.IsRead)
            .ToListAsync();

        foreach (var message in unreadMessages)
        {
            message.IsRead = true;
            message.ReadAt = DateTime.UtcNow;
        }

        if (unreadMessages.Any())
        {
            _context.Messages.UpdateRange(unreadMessages);
        }
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}

