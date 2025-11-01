using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using MarketPlaceBackend.Services.Interfaces;

namespace MarketPlaceBackend.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly IMessageService _messageService;
    private readonly ILogger<ChatHub> _logger;

    public ChatHub(IMessageService messageService, ILogger<ChatHub> logger)
    {
        _messageService = messageService;
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        var userId = GetUserId();
        _logger.LogInformation($"User {userId} connected to ChatHub");
        
        // Join a personal group to receive direct messages
        await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
        
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = GetUserId();
        _logger.LogInformation($"User {userId} disconnected from ChatHub");
        
        await base.OnDisconnectedAsync(exception);
    }

    public async Task SendMessage(int conversationId, string content)
    {
        var userId = GetUserId();
        
        try
        {
            var message = await _messageService.SendMessageAsync(conversationId, content, userId);
            
            // Get conversation to find the other user
            var conversation = await _messageService.GetConversationAsync(conversationId, userId);
            if (conversation == null)
            {
                await Clients.Caller.SendAsync("Error", "Conversación no encontrada");
                return;
            }

            var otherUserId = conversation.OtherUser.Id;
            var sender = GetUserFromContext();

            // Send to the other user only (not back to sender)
            var messageReceived = new
            {
                Id = message.Id,
                ConversationId = message.ConversationId,
                SenderId = message.SenderId,
                SenderUsername = sender,
                Content = message.Content,
                SentAt = message.SentAt
            };

            // Only send to the other user, not to the sender
            await Clients.Group($"user_{otherUserId}").SendAsync("ReceiveMessage", messageReceived);

            // Confirm to sender with full message details so they can add it to their UI
            await Clients.Caller.SendAsync("MessageSent", messageReceived);
        }
        catch (UnauthorizedAccessException ex)
        {
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message");
            await Clients.Caller.SendAsync("Error", "Error al enviar el mensaje");
        }
    }

    public async Task MarkAsRead(int messageId)
    {
        var userId = GetUserId();
        
        try
        {
            await _messageService.MarkMessageAsReadAsync(messageId, userId);
            
            // Notify other user if needed
            // This could be enhanced to notify the sender
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error marking message as read");
        }
    }

    public async Task JoinConversation(int conversationId)
    {
        var userId = GetUserId();
        
        // Verify user has access to conversation
        var conversation = await _messageService.GetConversationAsync(conversationId, userId);
        if (conversation != null)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"conversation_{conversationId}");
        }
    }

    public async Task LeaveConversation(int conversationId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"conversation_{conversationId}");
    }

    private int GetUserId()
    {
        var userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            throw new UnauthorizedAccessException("Usuario no autenticado");
        }
        return userId;
    }

    private string GetUserFromContext()
    {
        return Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? 
               Context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? 
               "Unknown";
    }
}

