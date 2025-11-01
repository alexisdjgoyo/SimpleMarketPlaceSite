using FluentAssertions;
using MarketPlaceBackend.Data;
using MarketPlaceBackend.Models.Entities;
using MarketPlaceBackend.Repositories.Implementations;
using MarketPlaceBackend.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MarketPlaceBackend.Tests.Repositories;

public class ConversationRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly ConversationRepository _repository;

    public ConversationRepositoryTests()
    {
        _context = TestDbContext.CreateInMemoryContext();
        _repository = new ConversationRepository(_context);
        
        // Seed test data
        TestDbContext.SeedTestData(_context).Wait();
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnConversationWithIncludes()
    {
        // Act
        var conversation = await _repository.GetByIdAsync(1);

        // Assert
        conversation.Should().NotBeNull();
        conversation!.Id.Should().Be(1);
        conversation.Listing.Should().NotBeNull();
        conversation.Buyer.Should().NotBeNull();
        conversation.Seller.Should().NotBeNull();
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNullWhenNotFound()
    {
        // Act
        var conversation = await _repository.GetByIdAsync(999);

        // Assert
        conversation.Should().BeNull();
    }

    [Fact]
    public async Task GetByIdWithMessagesAsync_ShouldReturnConversationWithMessages()
    {
        // Act
        var conversation = await _repository.GetByIdWithMessagesAsync(1);

        // Assert
        conversation.Should().NotBeNull();
        conversation!.Messages.Should().NotBeNull();
        conversation.Messages.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByListingAndUsersAsync_ShouldReturnCorrectConversation()
    {
        // Act
        var conversation = await _repository.GetByListingAndUsersAsync(1, 2, 1);

        // Assert
        conversation.Should().NotBeNull();
        conversation!.ListingId.Should().Be(1);
        conversation.BuyerId.Should().Be(2);
        conversation.SellerId.Should().Be(1);
    }

    [Fact]
    public async Task GetByListingAndUsersAsync_ShouldReturnNullWhenNotFound()
    {
        // Act
        var conversation = await _repository.GetByListingAndUsersAsync(999, 999, 999);

        // Assert
        conversation.Should().BeNull();
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldReturnOnlyActiveConversationsForUser()
    {
        // Act
        var conversations = await _repository.GetByUserIdAsync(1);

        // Assert
        conversations.Should().NotBeNullOrEmpty();
        conversations.Should().AllSatisfy(c => 
            (c.BuyerId == 1 || c.SellerId == 1).Should().BeTrue());
        conversations.Should().AllSatisfy(c => c.IsActive.Should().BeTrue());
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldNotReturnInactiveConversations()
    {
        // Arrange - Deactivate a conversation
        var conversation = await _repository.GetByIdAsync(1);
        conversation!.IsActive = false;
        _repository.Update(conversation);
        await _repository.SaveChangesAsync();

        // Act
        var conversations = await _repository.GetByUserIdAsync(1);

        // Assert
        conversations.Should().NotContain(c => c.Id == 1);
    }

    [Fact]
    public async Task AddAsync_ShouldAddConversation()
    {
        // Arrange
        var buyer = TestHelpers.CreateTestUser(100);
        var seller = TestHelpers.CreateTestUser(101);
        var listing = TestHelpers.CreateTestListing(100, userId: 101);
        
        var conversation = new Conversation
        {
            ListingId = listing.Id,
            BuyerId = buyer.Id,
            SellerId = seller.Id,
            Listing = listing,
            Buyer = buyer,
            Seller = seller,
            IsActive = true
        };

        // Act
        var result = await _repository.AddAsync(conversation);
        var saveResult = await _repository.SaveChangesAsync();

        // Assert
        result.Should().NotBeNull();
        saveResult.Should().BeGreaterThan(0);
        
        var retrieved = await _repository.GetByIdAsync(conversation.Id);
        retrieved.Should().NotBeNull();
    }

    [Fact]
    public async Task Update_ShouldModifyConversation()
    {
        // Arrange
        var conversation = await _repository.GetByIdAsync(1);
        var originalActive = conversation!.IsActive;

        // Act
        conversation.IsActive = !originalActive;
        _repository.Update(conversation);
        await _repository.SaveChangesAsync();

        // Assert
        var updated = await _repository.GetByIdAsync(1);
        updated!.IsActive.Should().NotBe(originalActive);
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldReturnNumberOfChanges()
    {
        // Arrange
        var conversation = new Conversation
        {
            BuyerId = 1,
            SellerId = 2,
            ListingId = 3,
            IsActive = true
        };

        // Act
        await _repository.AddAsync(conversation);
        var result = await _repository.SaveChangesAsync();

        // Assert
        result.Should().BeGreaterThan(0);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}

