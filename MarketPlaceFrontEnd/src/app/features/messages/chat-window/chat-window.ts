import { Component, ChangeDetectionStrategy, ChangeDetectorRef, signal, inject, OnInit, OnDestroy, ViewChild, ElementRef, AfterViewChecked } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, ActivatedRoute, RouterModule } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Subject, takeUntil } from 'rxjs';
import { MessageService } from '../../../core/services/message.service';
import { ChatSignalRService } from '../../../core/services/chat-signalr.service';
import { AuthService } from '../../../core/services/auth.service';
import { ConversationDetail, Message, MessageReceived } from '../../../core/models/message.model';
import { NavbarComponent } from '../../../shared/components/navbar/navbar';

@Component({
  selector: 'app-chat-window',
  imports: [CommonModule, ReactiveFormsModule, RouterModule, NavbarComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './chat-window.html',
  styleUrl: './chat-window.css'
})
export class ChatWindowComponent implements OnInit, OnDestroy, AfterViewChecked {
  private messageService = inject(MessageService);
  private chatService = inject(ChatSignalRService);
  private authService = inject(AuthService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private fb = inject(FormBuilder);
  private cdr = inject(ChangeDetectorRef);
  private destroy$ = new Subject<void>();

  @ViewChild('messagesContainer', { static: false }) messagesContainer?: ElementRef;

  conversation = signal<ConversationDetail | null>(null);
  messages = signal<Message[]>([]);
  messageForm: FormGroup;
  loading = signal<boolean>(false);
  sending = signal<boolean>(false);
  error = signal<string | null>(null);
  conversationId = signal<number | null>(null);
  private shouldScrollToBottom = false;

  constructor() {
    this.messageForm = this.fb.group({
      content: ['', [Validators.required, Validators.maxLength(1000)]]
    });
  }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.conversationId.set(parseInt(id, 10));
      this.loadConversation(parseInt(id, 10));
      this.setupSignalRListeners();
    } else {
      this.error.set('ID de conversación no válido');
    }
  }

  ngOnDestroy(): void {
    const conversationId = this.conversationId();
    if (conversationId) {
      this.chatService.leaveConversation(conversationId);
    }
    this.destroy$.next();
    this.destroy$.complete();
  }

  ngAfterViewChecked(): void {
    if (this.shouldScrollToBottom) {
      // Use setTimeout to ensure DOM is fully rendered
      setTimeout(() => {
        if (this.messagesContainer?.nativeElement) {
          this.scrollToBottom();
        }
        this.shouldScrollToBottom = false;
      }, 50);
    }
  }
  
  // Trigger change detection after messages update
  private updateMessagesAndScroll(updateFn: (msgs: Message[]) => Message[]): void {
    this.messages.update(updateFn);
    this.shouldScrollToBottom = true;
    this.cdr.markForCheck();
  }

  setupSignalRListeners(): void {
    // Listen for new messages from other users
    this.chatService.messageReceived$
      .pipe(takeUntil(this.destroy$))
      .subscribe((message: MessageReceived) => {
        const convId = this.conversationId();
        if (message.conversationId === convId) {
          const newMessage: Message = {
            id: message.id,
            conversationId: message.conversationId,
            senderId: message.senderId,
            content: message.content,
            sentAt: message.sentAt,
            isRead: false
          };
          this.updateMessagesAndScroll((msgs: Message[]) => {
            // Check if message already exists to avoid duplicates
            if (!msgs.find(m => m.id === newMessage.id)) {
              return [...msgs, newMessage];
            }
            return msgs;
          });
        }
      });

    // Listen for confirmation of our own sent messages
    this.chatService.messageSent$
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: MessageReceived) => {
        const convId = this.conversationId();
        if (data.conversationId === convId) {
          // Add our own message to the UI immediately
          const newMessage: Message = {
            id: data.id,
            conversationId: data.conversationId,
            senderId: data.senderId,
            content: data.content,
            sentAt: data.sentAt,
            isRead: false
          };
          this.updateMessagesAndScroll((msgs: Message[]) => {
            // Check if message already exists to avoid duplicates
            if (!msgs.find(m => m.id === newMessage.id)) {
              return [...msgs, newMessage];
            }
            return msgs;
          });
        }
      });

    // Ensure SignalR is connected
    if (!this.chatService.isConnected()) {
      this.chatService.startConnection().catch((err: any) => {
        console.error('Failed to connect to SignalR:', err);
      });
    }
  }

  loadConversation(id: number): void {
    this.loading.set(true);
    this.error.set(null);

    this.messageService.getConversation(id).subscribe({
      next: (conversation: ConversationDetail) => {
        this.conversation.set(conversation);
        this.messages.set(conversation.messages);
        this.loading.set(false);
        this.cdr.markForCheck();

        // Join conversation group
        this.chatService.joinConversation(id);
        
        // Connect to SignalR if not connected
        if (!this.chatService.isConnected()) {
          this.chatService.startConnection().catch(err => {
            console.error('Failed to connect to SignalR:', err);
          });
        }
        
        // Scroll to bottom after messages are loaded
        this.scrollAfterLoad();
      },
      error: (err: any) => {
        const errorMessage = err.error?.message || 'Error al cargar la conversación';
        this.error.set(errorMessage);
        this.loading.set(false);
        this.cdr.markForCheck();
        
        // Redirect to conversations list if conversation not found
        if (err.status === 404) {
          setTimeout(() => {
            this.router.navigate(['/messages']);
          }, 2000);
        }
      }
    });
  }

  onSubmit(): void {
    if (this.messageForm.invalid || this.sending()) {
      return;
    }

    const conversationId = this.conversationId();
    if (!conversationId) return;

    const content = this.messageForm.value.content.trim();
    if (!content) return;

    this.sending.set(true);

    // Try SignalR first (it persists to DB automatically)
    this.chatService.sendMessage(conversationId, content).then(() => {
      // Message sent and persisted via SignalR
      // The message will be added via MessageSent event
      this.messageForm.reset();
      this.sending.set(false);
    }).catch((err: any) => {
      console.error('Error sending message via SignalR, falling back to REST:', err);
      // Fallback to REST only if SignalR fails
      this.messageService.sendMessage(conversationId, { content }).subscribe({
        next: (message: Message) => {
          this.updateMessagesAndScroll((msgs: Message[]) => [...msgs, message]);
          this.messageForm.reset();
          this.sending.set(false);
        },
        error: (err: any) => {
          this.error.set(err.error?.message || 'Error al enviar el mensaje');
          this.sending.set(false);
        }
      });
    });
  }

  scrollToBottom(): void {
    if (this.messagesContainer?.nativeElement) {
      try {
        const element = this.messagesContainer.nativeElement;
        element.scrollTop = element.scrollHeight;
      } catch (error) {
        console.error('Error scrolling to bottom:', error);
      }
    }
  }
  
  // Manually trigger scroll after messages are loaded
  scrollAfterLoad(): void {
    // Use longer delay to ensure DOM is fully rendered
    setTimeout(() => {
      this.scrollToBottom();
    }, 200);
  }

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    const now = new Date();
    const isToday = date.toDateString() === now.toDateString();
    
    if (isToday) {
      return new Intl.DateTimeFormat('es-ES', {
        hour: '2-digit',
        minute: '2-digit'
      }).format(date);
    }
    
    return new Intl.DateTimeFormat('es-ES', {
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    }).format(date);
  }

  isMyMessage(message: Message): boolean {
    const currentUser = this.authService.getCurrentUser();
    return currentUser ? message.senderId === currentUser.id : false;
  }

  goBack(): void {
    this.router.navigate(['/messages']);
  }
}

