# WebSockets - Real-Time Messaging

## 🔌 SignalR

We use **SignalR** (ASP.NET Core) for real-time communication between client and server.

## 🏗️ Architecture

```
Client (Angular)                    Server (ASP.NET Core)
     │                                        │
     │──── WebSocket Connection ──────────────│
     │                                        │
     │    @microsoft/signalr                ChatHub
     │                                        │
     │───── SendMessage() ────────────────────│
     │                                        │
     │                              ┌─────────▼────────┐
     │                              │  MessageService  │
     │                              └─────────┬────────┘
     │                                        │
     │                              ┌─────────▼────────┐
     │                              │   Repository     │
     │                              └─────────┬────────┘
     │                                        │
     │                              ┌─────────▼────────┐
     │                              │    Database      │
     │                              └──────────────────┘
     │                                        │
     │◄──── ReceiveMessage() ─────────────────│
     │                                        │
```

## 🎯 Hub Endpoint

**Connection URL:**
```
ws://localhost:5000/hubs/chat
```

**With authentication:**
```typescript
const connection = new HubConnectionBuilder()
  .withUrl('http://localhost:5000/hubs/chat', {
    accessTokenFactory: () => token
  })
  .build();
```

---

## 🔧 Backend Implementation

### ChatHub.cs

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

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

    // Connect to hub
    public override async Task OnConnectedAsync()
    {
        var userId = GetUserId();
        _logger.LogInformation($"User {userId} connected to ChatHub");
        
        // Join a personal group to receive direct messages
        await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
        
        await base.OnConnectedAsync();
    }

    // Disconnect from hub
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = GetUserId();
        _logger.LogInformation($"User {userId} disconnected from ChatHub");
        
        await base.OnDisconnectedAsync(exception);
    }

    // Send message
    public async Task SendMessage(int conversationId, string content)
    {
        var userId = GetUserId();
        
        // Save message to database
        var message = await _messageService.SendMessageAsync(conversationId, userId, content);
        
        // Get recipient ID
        var recipientId = await _messageService.GetRecipientIdAsync(conversationId, userId);
        
        // Send to recipient
        await Clients.Group($"user_{recipientId}").SendAsync("ReceiveMessage", new
        {
            message.Id,
            message.ConversationId,
            message.SenderId,
            message.Content,
            message.SentAt,
            message.IsRead
        });
        
        // Confirm to sender
        await Clients.Caller.SendAsync("MessageSent", new
        {
            message.Id,
            message.ConversationId,
            message.SentAt
        });
    }

    // Mark message as read
    public async Task MarkAsRead(int messageId)
    {
        var userId = GetUserId();
        
        await _messageService.MarkAsReadAsync(messageId, userId);
        
        // Notify sender that their message was read
        var senderId = await _messageService.GetSenderIdAsync(messageId);
        
        await Clients.Group($"user_{senderId}").SendAsync("MessageRead", new
        {
            MessageId = messageId,
            ReadAt = DateTime.UtcNow
        });
    }

    // User is typing
    public async Task UserTyping(int conversationId)
    {
        var userId = GetUserId();
        var recipientId = await _messageService.GetRecipientIdAsync(conversationId, userId);
        
        await Clients.Group($"user_{recipientId}").SendAsync("UserTyping", new
        {
            ConversationId = conversationId,
            UserId = userId
        });
    }

    // User stopped typing
    public async Task UserStoppedTyping(int conversationId)
    {
        var userId = GetUserId();
        var recipientId = await _messageService.GetRecipientIdAsync(conversationId, userId);
        
        await Clients.Group($"user_{recipientId}").SendAsync("UserStoppedTyping", new
        {
            ConversationId = conversationId,
            UserId = userId
        });
    }

    // Helper: Get authenticated user ID
    private int GetUserId()
    {
        var userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }
}
```

### Configuration in Program.cs

```csharp
// Program.cs

// Add SignalR
builder.Services.AddSignalR();

// CORS (important for SignalR)
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", builder =>
    {
        builder
            .WithOrigins("http://localhost:4200") // Angular dev server
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials(); // Required for SignalR
    });
});

// After app.Build()
app.UseCors("CorsPolicy");

// Map hub
app.MapHub<ChatHub>("/hubs/chat");
```

---

## 🎨 Frontend Implementation (Angular)

### chat-signalr.service.ts

```typescript
import { Injectable, inject } from '@angular/core';
import { HubConnection, HubConnectionBuilder, HubConnectionState } from '@microsoft/signalr';
import { Subject, Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { AuthService } from '../core/services/auth.service';

export interface MessageReceived {
  id: number;
  conversationId: number;
  senderId: number;
  content: string;
  sentAt: string;
  isRead: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class ChatSignalRService {
  private authService = inject(AuthService);
  private hubConnection?: HubConnection;
  
  // Observables for events
  private messageReceivedSubject = new Subject<MessageReceived>();
  private messageSentSubject = new Subject<any>();
  private messageReadSubject = new Subject<any>();
  private userTypingSubject = new Subject<any>();
  private userStoppedTypingSubject = new Subject<any>();
  
  public messageReceived$ = this.messageReceivedSubject.asObservable();
  public messageSent$ = this.messageSentSubject.asObservable();
  public messageRead$ = this.messageReadSubject.asObservable();
  public userTyping$ = this.userTypingSubject.asObservable();
  public userStoppedTyping$ = this.userStoppedTypingSubject.asObservable();

  constructor() {}

  // Start connection
  public startConnection(): Promise<void> {
    const token = this.authService.getToken();
    
    if (!token) {
      console.error('No token available for SignalR connection');
      return Promise.reject('No token');
    }

    this.hubConnection = new HubConnectionBuilder()
      .withUrl(`${environment.apiUrl}/hubs/chat`, {
        accessTokenFactory: () => token
      })
      .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
      .build();

    this.registerHandlers();

    return this.hubConnection
      .start()
      .then(() => {
        console.log('✅ Connected to ChatHub');
      })
      .catch(err => {
        console.error('❌ Error connecting to ChatHub:', err);
        throw err;
      });
  }

  // Register event listeners
  private registerHandlers(): void {
    if (!this.hubConnection) return;

    // Message received
    this.hubConnection.on('ReceiveMessage', (message: MessageReceived) => {
      console.log('📨 Message received:', message);
      this.messageReceivedSubject.next(message);
    });

    // Message sent (confirmation)
    this.hubConnection.on('MessageSent', (data: any) => {
      console.log('✉️ Message sent confirmed:', data);
      this.messageSentSubject.next(data);
    });

    // Message read
    this.hubConnection.on('MessageRead', (data: any) => {
      console.log('👁️ Message read:', data);
      this.messageReadSubject.next(data);
    });

    // User typing
    this.hubConnection.on('UserTyping', (data: any) => {
      console.log('✍️ User typing:', data);
      this.userTypingSubject.next(data);
    });

    // User stopped typing
    this.hubConnection.on('UserStoppedTyping', (data: any) => {
      console.log('User stopped typing:', data);
      this.userStoppedTypingSubject.next(data);
    });

    // Reconnection
    this.hubConnection.onreconnecting(() => {
      console.log('🔄 Reconnecting to ChatHub...');
    });

    this.hubConnection.onreconnected(() => {
      console.log('✅ Reconnected to ChatHub');
    });

    this.hubConnection.onclose(() => {
      console.log('❌ Connection to ChatHub closed');
    });
  }

  // Send message
  public sendMessage(conversationId: number, content: string): Promise<void> {
    if (this.hubConnection?.state !== HubConnectionState.Connected) {
      return Promise.reject('Not connected to hub');
    }

    return this.hubConnection.invoke('SendMessage', conversationId, content);
  }

  // Mark as read
  public markAsRead(messageId: number): Promise<void> {
    if (this.hubConnection?.state !== HubConnectionState.Connected) {
      return Promise.reject('Not connected to hub');
    }

    return this.hubConnection.invoke('MarkAsRead', messageId);
  }

  // User typing
  public userTyping(conversationId: number): Promise<void> {
    if (this.hubConnection?.state !== HubConnectionState.Connected) {
      return Promise.reject('Not connected to hub');
    }

    return this.hubConnection.invoke('UserTyping', conversationId);
  }

  // User stopped typing
  public userStoppedTyping(conversationId: number): Promise<void> {
    if (this.hubConnection?.state !== HubConnectionState.Connected) {
      return Promise.reject('Not connected to hub');
    }

    return this.hubConnection.invoke('UserStoppedTyping', conversationId);
  }

  // Stop connection
  public stopConnection(): Promise<void> {
    if (!this.hubConnection) {
      return Promise.resolve();
    }

    return this.hubConnection
      .stop()
      .then(() => {
        console.log('Disconnected from ChatHub');
      });
  }

  // Connection state
  public isConnected(): boolean {
    return this.hubConnection?.state === HubConnectionState.Connected;
  }
}
```

### Usage in Component

```typescript
// chat-window.component.ts
import { Component, OnInit, OnDestroy, inject } from '@angular/core';
import { ChatSignalRService } from '../../services/chat-signalr.service';

@Component({
  selector: 'app-chat-window',
  templateUrl: './chat-window.component.html'
})
export class ChatWindowComponent implements OnInit, OnDestroy {
  private chatService = inject(ChatSignalRService);
  
  conversationId = 1;
  messages: any[] = [];
  messageContent = '';
  isTyping = false;

  async ngOnInit() {
    // Connect if not connected
    if (!this.chatService.isConnected()) {
      await this.chatService.startConnection();
    }

    // Subscribe to received messages
    this.chatService.messageReceived$.subscribe(message => {
      if (message.conversationId === this.conversationId) {
        this.messages.push(message);
        
        // Mark as read automatically
        this.chatService.markAsRead(message.id);
      }
    });

    // User typing
    this.chatService.userTyping$.subscribe(data => {
      if (data.conversationId === this.conversationId) {
        this.isTyping = true;
        
        // Hide after 3 seconds
        setTimeout(() => this.isTyping = false, 3000);
      }
    });
  }

  async sendMessage() {
    if (!this.messageContent.trim()) return;

    try {
      await this.chatService.sendMessage(this.conversationId, this.messageContent);
      
      // Add message locally (optimistic update)
      this.messages.push({
        content: this.messageContent,
        senderId: 'me',
        sentAt: new Date().toISOString()
      });
      
      this.messageContent = '';
    } catch (error) {
      console.error('Error sending message:', error);
    }
  }

  onTyping() {
    this.chatService.userTyping(this.conversationId);
  }

  ngOnDestroy() {
    // Don't disconnect here if you want to keep global connection
    // this.chatService.stopConnection();
  }
}
```

### Global Initialization

```typescript
// app.component.ts
import { Component, OnInit, inject } from '@angular/core';
import { AuthService } from './core/services/auth.service';
import { ChatSignalRService } from './core/services/chat-signalr.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html'
})
export class AppComponent implements OnInit {
  private authService = inject(AuthService);
  private chatService = inject(ChatSignalRService);

  async ngOnInit() {
    // If user is authenticated, connect to SignalR
    if (this.authService.isAuthenticated()) {
      try {
        await this.chatService.startConnection();
      } catch (error) {
        console.error('Failed to connect to SignalR:', error);
      }
    }

    // Listen to authentication changes
    this.authService.currentUser$.subscribe(user => {
      if (user && !this.chatService.isConnected()) {
        this.chatService.startConnection();
      } else if (!user && this.chatService.isConnected()) {
        this.chatService.stopConnection();
      }
    });
  }
}
```

---

## 📊 Hub Events

### From Client to Server

| Method | Parameters | Description |
|--------|-----------|-------------|
| `SendMessage` | `conversationId: int, content: string` | Send a message |
| `MarkAsRead` | `messageId: int` | Mark message as read |
| `UserTyping` | `conversationId: int` | Notify that user is typing |
| `UserStoppedTyping` | `conversationId: int` | Notify that user stopped typing |

### From Server to Client

| Event | Data | Description |
|--------|-------|-------------|
| `ReceiveMessage` | `MessageReceived` | New message received |
| `MessageSent` | `{ id, conversationId, sentAt }` | Send confirmation |
| `MessageRead` | `{ messageId, readAt }` | Message was read |
| `UserTyping` | `{ conversationId, userId }` | User is typing |
| `UserStoppedTyping` | `{ conversationId, userId }` | User stopped typing |

---

## 🔐 Security

1. **Required authentication**: All Hub methods require `[Authorize]`
2. **Membership validation**: Verify user belongs to conversation
3. **Don't expose sensitive IDs**: Only return necessary information
4. **Rate limiting**: Limit number of messages per minute

---

## 🧪 Testing

### Test connection with Postman/Insomnia

WebSockets cannot be tested directly, but you can use:
- **Browser Console**:
```javascript
const connection = new signalR.HubConnectionBuilder()
  .withUrl('http://localhost:5000/hubs/chat')
  .build();

connection.start().then(() => {
  console.log('Connected!');
});
```

---

## 🚀 Future Improvements

1. **Presence**: Online/offline user indicator
2. **Push notifications**: Notifications when not connected
3. **Advanced typing indicators**: Show user name
4. **Multimedia messages**: Support for images/files
5. **Smart reconnection**: Recover lost messages during disconnection
6. **Group chat**: Group chat for multiple users
