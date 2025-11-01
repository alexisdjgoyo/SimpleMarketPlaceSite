using Microsoft.EntityFrameworkCore;
using MarketPlaceBackend.Data;
using MarketPlaceBackend.Models.Entities;
using MarketPlaceBackend.Repositories.Interfaces;

namespace MarketPlaceBackend.Repositories.Implementations;

public class ConversationRepository : IConversationRepository
{
    private readonly ApplicationDbContext _context;

    public ConversationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Conversation?> GetByIdAsync(int id)
    {
        return await _context.Conversations
            .Include(c => c.Listing)
            .Include(c => c.Buyer)
            .Include(c => c.Seller)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Conversation?> GetByIdWithMessagesAsync(int id)
    {
        return await _context.Conversations
            .Include(c => c.Listing)
            .Include(c => c.Buyer)
            .Include(c => c.Seller)
            .Include(c => c.Messages.OrderBy(m => m.SentAt))
                .ThenInclude(m => m.Sender)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Conversation?> GetByListingAndUsersAsync(int listingId, int buyerId, int sellerId)
    {
        return await _context.Conversations
            .Include(c => c.Listing)
            .Include(c => c.Buyer)
            .Include(c => c.Seller)
            .FirstOrDefaultAsync(c => 
                c.ListingId == listingId && 
                c.BuyerId == buyerId && 
                c.SellerId == sellerId);
    }

    public async Task<List<Conversation>> GetByUserIdAsync(int userId)
    {
        return await _context.Conversations
            .Include(c => c.Listing)
                .ThenInclude(l => l.Images.Where(img => img.IsPrimary))
            .Include(c => c.Buyer)
            .Include(c => c.Seller)
            .Include(c => c.Messages.OrderByDescending(m => m.SentAt).Take(1))
            .Where(c => (c.BuyerId == userId || c.SellerId == userId) && c.IsActive)
            .OrderByDescending(c => c.LastMessageAt ?? c.CreatedAt)
            .ToListAsync();
    }

    public async Task<Conversation> AddAsync(Conversation conversation)
    {
        await _context.Conversations.AddAsync(conversation);
        return conversation;
    }

    public void Update(Conversation conversation)
    {
        _context.Conversations.Update(conversation);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}

