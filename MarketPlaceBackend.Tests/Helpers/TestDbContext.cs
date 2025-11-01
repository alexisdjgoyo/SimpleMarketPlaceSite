using Microsoft.EntityFrameworkCore;
using MarketPlaceBackend.Data;
using MarketPlaceBackend.Models.Entities;

namespace MarketPlaceBackend.Tests.Helpers;

public static class TestDbContext
{
    public static ApplicationDbContext CreateInMemoryContext(string? dbName = null)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: dbName ?? Guid.NewGuid().ToString())
            .Options;

        var context = new ApplicationDbContext(options);
        context.Database.EnsureCreated();
        
        return context;
    }

    public static async Task SeedTestData(ApplicationDbContext context)
    {
        // Create test users
        var users = new List<User>
        {
            TestHelpers.CreateTestUser(1),
            TestHelpers.CreateTestUser(2),
            TestHelpers.CreateTestUser(3)
        };
        
        await context.Users.AddRangeAsync(users);
        await context.SaveChangesAsync();

        // Create test listings
        var listings = new List<Listing>
        {
            TestHelpers.CreateTestListing(1, userId: 1),
            TestHelpers.CreateTestListing(2, userId: 2),
            TestHelpers.CreateTestListing(3, userId: 3)
        };
        
        await context.Listings.AddRangeAsync(listings);
        await context.SaveChangesAsync();

        // Create test conversations
        var conversations = new List<Conversation>
        {
            new Conversation
            {
                Id = 1,
                ListingId = 1,
                BuyerId = 2,
                SellerId = 1,
                Listing = listings[0],
                Buyer = users[1],
                Seller = users[0],
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            },
            new Conversation
            {
                Id = 2,
                ListingId = 2,
                BuyerId = 1,
                SellerId = 2,
                Listing = listings[1],
                Buyer = users[0],
                Seller = users[1],
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-3)
            }
        };
        
        await context.Conversations.AddRangeAsync(conversations);
        await context.SaveChangesAsync();

        // Create test messages
        var messages = new List<Message>
        {
            new Message
            {
                Id = 1,
                ConversationId = 1,
                SenderId = 1,
                Content = "Test message 1",
                SentAt = DateTime.UtcNow.AddHours(-2),
                IsRead = false
            },
            new Message
            {
                Id = 2,
                ConversationId = 1,
                SenderId = 2,
                Content = "Test message 2",
                SentAt = DateTime.UtcNow.AddHours(-1),
                IsRead = false
            },
            new Message
            {
                Id = 3,
                ConversationId = 2,
                SenderId = 2,
                Content = "Test message 3",
                SentAt = DateTime.UtcNow.AddMinutes(-30),
                IsRead = true
            }
        };
        
        await context.Messages.AddRangeAsync(messages);
        await context.SaveChangesAsync();
    }
}

