using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MarketPlaceBackend.Models.DTOs.Messages;
using MarketPlaceBackend.Models.DTOs.Listings;
using MarketPlaceBackend.Models.Entities;
using MarketPlaceBackend.Repositories.Interfaces;
using MarketPlaceBackend.Services.Interfaces;

namespace MarketPlaceBackend.Services.Implementations;

public class MessageService : IMessageService
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IMessageRepository _messageRepository;
    private readonly IListingRepository _listingRepository;
    private readonly IMapper _mapper;

    public MessageService(
        IConversationRepository conversationRepository,
        IMessageRepository messageRepository,
        IListingRepository listingRepository,
        IMapper mapper)
    {
        _conversationRepository = conversationRepository;
        _messageRepository = messageRepository;
        _listingRepository = listingRepository;
        _mapper = mapper;
    }

    public async Task<List<ConversationDto>> GetConversationsAsync(int userId)
    {
        var conversations = await _conversationRepository.GetByUserIdAsync(userId);
        var conversationDtos = new List<ConversationDto>();

        foreach (var conversation in conversations)
        {
            var lastMessage = conversation.Messages.OrderByDescending(m => m.SentAt).FirstOrDefault();
            var unreadCount = await _messageRepository.GetUnreadCountAsync(conversation.Id, userId);
            
            var otherUser = conversation.BuyerId == userId ? conversation.Seller : conversation.Buyer;
            var primaryImage = conversation.Listing.Images.FirstOrDefault(img => img.IsPrimary);

            var dto = new ConversationDto
            {
                Id = conversation.Id,
                ListingId = conversation.ListingId,
                Listing = new ListingSummaryDto
                {
                    Id = conversation.Listing.Id,
                    Title = conversation.Listing.Title,
                    PrimaryImage = primaryImage?.ImageUrl
                },
                OtherUser = new UserSummaryDto
                {
                    Id = otherUser.Id,
                    Username = otherUser.Username,
                    ProfileImageUrl = otherUser.ProfileImageUrl
                },
                LastMessage = lastMessage != null ? _mapper.Map<MessageDto>(lastMessage) : null,
                UnreadCount = unreadCount,
                LastMessageAt = conversation.LastMessageAt,
                CreatedAt = conversation.CreatedAt
            };

            conversationDtos.Add(dto);
        }

        return conversationDtos;
    }

    public async Task<ConversationDetailDto?> GetConversationAsync(int conversationId, int userId)
    {
        var conversation = await _conversationRepository.GetByIdWithMessagesAsync(conversationId);
        
        if (conversation == null || !conversation.IsActive)
        {
            return null;
        }

        // Verify user is part of the conversation
        if (conversation.BuyerId != userId && conversation.SellerId != userId)
        {
            throw new UnauthorizedAccessException("No tienes acceso a esta conversación");
        }

        var otherUser = conversation.BuyerId == userId ? conversation.Seller : conversation.Buyer;
        var primaryImage = conversation.Listing.Images.FirstOrDefault(img => img.IsPrimary);

        // Mark messages as read
        await _messageRepository.MarkConversationAsReadAsync(conversationId, userId);
        await _messageRepository.SaveChangesAsync();

        // Update LastMessageAt
        conversation.LastMessageAt = DateTime.UtcNow;
        _conversationRepository.Update(conversation);
        await _conversationRepository.SaveChangesAsync();

        return new ConversationDetailDto
        {
            ConversationId = conversation.Id,
            ListingId = conversation.ListingId,
            Listing = new ListingSummaryDto
            {
                Id = conversation.Listing.Id,
                Title = conversation.Listing.Title,
                PrimaryImage = primaryImage?.ImageUrl
            },
            OtherUser = new UserSummaryDto
            {
                Id = otherUser.Id,
                Username = otherUser.Username,
                ProfileImageUrl = otherUser.ProfileImageUrl
            },
            Messages = _mapper.Map<List<MessageDto>>(conversation.Messages)
        };
    }

    public async Task<ConversationDto> CreateConversationAsync(CreateConversationDto dto, int userId)
    {
        var listing = await _listingRepository.GetByIdAsync(dto.ListingId);
        
        if (listing == null)
        {
            throw new ArgumentException("El anuncio no existe");
        }

        if (listing.UserId == userId)
        {
            throw new InvalidOperationException("No puedes iniciar una conversación sobre tu propio anuncio");
        }

        // Check if conversation already exists
        var existingConversation = await _conversationRepository.GetByListingAndUsersAsync(
            dto.ListingId, userId, listing.UserId);

        if (existingConversation != null)
        {
            // Send message to existing conversation
            var message = await SendMessageAsync(existingConversation.Id, dto.Message, userId);
            
            return await GetConversationDtoAsync(existingConversation.Id, userId);
        }

        // Create new conversation
        var conversation = new Conversation
        {
            ListingId = dto.ListingId,
            BuyerId = userId,
            SellerId = listing.UserId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        await _conversationRepository.AddAsync(conversation);
        await _conversationRepository.SaveChangesAsync();

        // Send initial message
        var initialMessage = new Message
        {
            ConversationId = conversation.Id,
            SenderId = userId,
            Content = dto.Message,
            SentAt = DateTime.UtcNow,
            IsRead = false
        };

        await _messageRepository.AddAsync(initialMessage);
        
        conversation.LastMessageAt = DateTime.UtcNow;
        _conversationRepository.Update(conversation);
        
        await _messageRepository.SaveChangesAsync();
        await _conversationRepository.SaveChangesAsync();

        return await GetConversationDtoAsync(conversation.Id, userId);
    }

    public async Task<MessageDto> SendMessageAsync(int conversationId, string content, int senderId)
    {
        var conversation = await _conversationRepository.GetByIdAsync(conversationId);
        
        if (conversation == null || !conversation.IsActive)
        {
            throw new ArgumentException("La conversación no existe o ha sido eliminada");
        }

        // Verify user is part of the conversation
        if (conversation.BuyerId != senderId && conversation.SellerId != senderId)
        {
            throw new UnauthorizedAccessException("No tienes acceso a esta conversación");
        }

        var message = new Message
        {
            ConversationId = conversationId,
            SenderId = senderId,
            Content = content,
            SentAt = DateTime.UtcNow,
            IsRead = false
        };

        await _messageRepository.AddAsync(message);
        
        conversation.LastMessageAt = DateTime.UtcNow;
        _conversationRepository.Update(conversation);
        
        await _messageRepository.SaveChangesAsync();
        await _conversationRepository.SaveChangesAsync();

        return _mapper.Map<MessageDto>(message);
    }

    public async Task MarkMessageAsReadAsync(int messageId, int userId)
    {
        await _messageRepository.MarkAsReadAsync(messageId, userId);
        await _messageRepository.SaveChangesAsync();
    }

    public async Task MarkConversationAsReadAsync(int conversationId, int userId)
    {
        await _messageRepository.MarkConversationAsReadAsync(conversationId, userId);
        await _messageRepository.SaveChangesAsync();

        var conversation = await _conversationRepository.GetByIdAsync(conversationId);
        if (conversation != null)
        {
            conversation.LastMessageAt = DateTime.UtcNow;
            _conversationRepository.Update(conversation);
            await _conversationRepository.SaveChangesAsync();
        }
    }

    public async Task<int> GetUnreadCountAsync(int userId)
    {
        var conversations = await _conversationRepository.GetByUserIdAsync(userId);
        int totalUnread = 0;

        foreach (var conversation in conversations)
        {
            totalUnread += await _messageRepository.GetUnreadCountAsync(conversation.Id, userId);
        }

        return totalUnread;
    }

    public async Task<bool> DeleteConversationAsync(int conversationId, int userId)
    {
        var conversation = await _conversationRepository.GetByIdAsync(conversationId);
        
        if (conversation == null)
        {
            return false;
        }

        // Verify user is part of the conversation
        if (conversation.BuyerId != userId && conversation.SellerId != userId)
        {
            throw new UnauthorizedAccessException("No tienes acceso a esta conversación");
        }

        // Soft delete - mark conversation as inactive
        conversation.IsActive = false;
        _conversationRepository.Update(conversation);
        await _conversationRepository.SaveChangesAsync();

        return true;
    }

    private async Task<ConversationDto> GetConversationDtoAsync(int conversationId, int userId)
    {
        var conversation = await _conversationRepository.GetByIdAsync(conversationId);
        if (conversation == null)
        {
            throw new ArgumentException("Conversación no encontrada");
        }

        var lastMessage = conversation.Messages.OrderByDescending(m => m.SentAt).FirstOrDefault();
        var unreadCount = await _messageRepository.GetUnreadCountAsync(conversation.Id, userId);
        var otherUser = conversation.BuyerId == userId ? conversation.Seller : conversation.Buyer;
        var primaryImage = conversation.Listing.Images.FirstOrDefault(img => img.IsPrimary);

        return new ConversationDto
        {
            Id = conversation.Id,
            ListingId = conversation.ListingId,
            Listing = new ListingSummaryDto
            {
                Id = conversation.Listing.Id,
                Title = conversation.Listing.Title,
                PrimaryImage = primaryImage?.ImageUrl
            },
            OtherUser = new UserSummaryDto
            {
                Id = otherUser.Id,
                Username = otherUser.Username,
                ProfileImageUrl = otherUser.ProfileImageUrl
            },
            LastMessage = lastMessage != null ? _mapper.Map<MessageDto>(lastMessage) : null,
            UnreadCount = unreadCount,
            LastMessageAt = conversation.LastMessageAt,
            CreatedAt = conversation.CreatedAt
        };
    }
}

