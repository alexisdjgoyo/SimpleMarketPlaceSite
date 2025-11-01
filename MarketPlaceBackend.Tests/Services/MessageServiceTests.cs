using AutoMapper;
using FluentAssertions;
using MarketPlaceBackend.Models.DTOs.Messages;
using MarketPlaceBackend.Models.Entities;
using MarketPlaceBackend.Repositories.Interfaces;
using MarketPlaceBackend.Services.Implementations;
using MarketPlaceBackend.Tests.Helpers;
using Moq;
using Xunit;

namespace MarketPlaceBackend.Tests.Services;

public class MessageServiceTests
{
    private readonly Mock<IConversationRepository> _conversationRepoMock;
    private readonly Mock<IMessageRepository> _messageRepoMock;
    private readonly Mock<IListingRepository> _listingRepoMock;
    private readonly IMapper _mapper;
    private readonly MessageService _service;

    public MessageServiceTests()
    {
        _conversationRepoMock = new Mock<IConversationRepository>();
        _messageRepoMock = new Mock<IMessageRepository>();
        _listingRepoMock = new Mock<IListingRepository>();
        _mapper = TestHelpers.CreateMapper();
        
        _service = new MessageService(
            _conversationRepoMock.Object,
            _messageRepoMock.Object,
            _listingRepoMock.Object,
            _mapper
        );
    }

    [Fact]
    public async Task GetConversationsAsync_ShouldReturnConversationsForUser()
    {
        // Arrange
        var userId = 1;
        var conversation = TestHelpers.CreateTestConversation(buyerId: userId);
        var message = TestHelpers.CreateTestMessage(conversationId: conversation.Id);
        conversation.Messages.Add(message);

        _conversationRepoMock
            .Setup(r => r.GetByUserIdAsync(userId))
            .ReturnsAsync(new List<Conversation> { conversation });

        _messageRepoMock
            .Setup(r => r.GetUnreadCountAsync(conversation.Id, userId))
            .ReturnsAsync(1);

        // Act
        var result = await _service.GetConversationsAsync(userId);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result[0].Id.Should().Be(conversation.Id);
        result[0].OtherUser.Id.Should().Be(conversation.Seller.Id);
    }

    [Fact]
    public async Task GetConversationsAsync_ShouldReturnEmptyListWhenNoConversations()
    {
        // Arrange
        var userId = 1;
        _conversationRepoMock
            .Setup(r => r.GetByUserIdAsync(userId))
            .ReturnsAsync(new List<Conversation>());

        // Act
        var result = await _service.GetConversationsAsync(userId);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetConversationAsync_ShouldReturnConversationDetails()
    {
        // Arrange
        var conversationId = 1;
        var userId = 1;
        var conversation = TestHelpers.CreateTestConversation(id: conversationId, buyerId: userId);
        var message = TestHelpers.CreateTestMessage(conversationId: conversationId);
        conversation.Messages.Add(message);

        _conversationRepoMock
            .Setup(r => r.GetByIdWithMessagesAsync(conversationId))
            .ReturnsAsync(conversation);

        _messageRepoMock
            .Setup(r => r.MarkConversationAsReadAsync(conversationId, userId))
            .Returns(Task.CompletedTask);

        _messageRepoMock
            .Setup(r => r.SaveChangesAsync())
            .ReturnsAsync(1);

        _conversationRepoMock
            .Setup(r => r.GetByIdAsync(conversationId))
            .ReturnsAsync(conversation);

        _conversationRepoMock
            .Setup(r => r.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _service.GetConversationAsync(conversationId, userId);

        // Assert
        result.Should().NotBeNull();
        result!.ConversationId.Should().Be(conversationId);
        result.Messages.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetConversationAsync_ShouldReturnNullWhenConversationNotFound()
    {
        // Arrange
        var conversationId = 999;
        var userId = 1;
        
        _conversationRepoMock
            .Setup(r => r.GetByIdWithMessagesAsync(conversationId))
            .ReturnsAsync((Conversation?)null);

        // Act
        var result = await _service.GetConversationAsync(conversationId, userId);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetConversationAsync_ShouldThrowWhenUserNotAuthorized()
    {
        // Arrange
        var conversationId = 1;
        var userId = 1;
        var conversation = TestHelpers.CreateTestConversation(id: conversationId, buyerId: 2, sellerId: 3);

        _conversationRepoMock
            .Setup(r => r.GetByIdWithMessagesAsync(conversationId))
            .ReturnsAsync(conversation);

        // Act
        Func<Task> act = async () => await _service.GetConversationAsync(conversationId, userId);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("No tienes acceso a esta conversación");
    }

    [Fact]
    public async Task SendMessageAsync_ShouldCreateAndReturnMessage()
    {
        // Arrange
        var conversationId = 1;
        var senderId = 1;
        var content = "Test message";
        var conversation = TestHelpers.CreateTestConversation(id: conversationId, buyerId: senderId);

        _conversationRepoMock
            .Setup(r => r.GetByIdAsync(conversationId))
            .ReturnsAsync(conversation);

        _messageRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Message>()))
            .ReturnsAsync((Message m) => m);

        _messageRepoMock
            .Setup(r => r.SaveChangesAsync())
            .ReturnsAsync(1);

        _conversationRepoMock
            .Setup(r => r.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _service.SendMessageAsync(conversationId, content, senderId);

        // Assert
        result.Should().NotBeNull();
        result.Content.Should().Be(content);
        _messageRepoMock.Verify(r => r.AddAsync(It.IsAny<Message>()), Times.Once);
        _messageRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task SendMessageAsync_ShouldThrowWhenConversationNotFound()
    {
        // Arrange
        var conversationId = 999;
        var senderId = 1;
        var content = "Test message";

        _conversationRepoMock
            .Setup(r => r.GetByIdAsync(conversationId))
            .ReturnsAsync((Conversation?)null);

        // Act
        Func<Task> act = async () => await _service.SendMessageAsync(conversationId, content, senderId);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*conversación no existe*");
    }

    [Fact]
    public async Task DeleteConversationAsync_ShouldSoftDeleteConversation()
    {
        // Arrange
        var conversationId = 1;
        var userId = 1;
        var conversation = TestHelpers.CreateTestConversation(id: conversationId, buyerId: userId);

        _conversationRepoMock
            .Setup(r => r.GetByIdAsync(conversationId))
            .ReturnsAsync(conversation);

        _conversationRepoMock
            .Setup(r => r.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _service.DeleteConversationAsync(conversationId, userId);

        // Assert
        result.Should().BeTrue();
        conversation.IsActive.Should().BeFalse();
        _conversationRepoMock.Verify(r => r.Update(conversation), Times.Once);
        _conversationRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteConversationAsync_ShouldReturnFalseWhenNotFound()
    {
        // Arrange
        var conversationId = 999;
        var userId = 1;

        _conversationRepoMock
            .Setup(r => r.GetByIdAsync(conversationId))
            .ReturnsAsync((Conversation?)null);

        // Act
        var result = await _service.DeleteConversationAsync(conversationId, userId);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task GetUnreadCountAsync_ShouldReturnCorrectCount()
    {
        // Arrange
        var userId = 1;
        var conversation1 = TestHelpers.CreateTestConversation(buyerId: userId);
        var conversation2 = TestHelpers.CreateTestConversation(buyerId: userId);

        _conversationRepoMock
            .Setup(r => r.GetByUserIdAsync(userId))
            .ReturnsAsync(new List<Conversation> { conversation1, conversation2 });

        _messageRepoMock
            .Setup(r => r.GetUnreadCountAsync(conversation1.Id, userId))
            .ReturnsAsync(3);

        _messageRepoMock
            .Setup(r => r.GetUnreadCountAsync(conversation2.Id, userId))
            .ReturnsAsync(2);

        // Act
        var result = await _service.GetUnreadCountAsync(userId);

        // Assert
        result.Should().Be(5);
    }
}

