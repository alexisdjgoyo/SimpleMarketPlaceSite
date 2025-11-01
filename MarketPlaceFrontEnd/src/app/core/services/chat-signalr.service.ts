import { Injectable, inject, signal } from '@angular/core';
import { HubConnection, HubConnectionBuilder, HubConnectionState } from '@microsoft/signalr';
import { Subject, Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from './auth.service';
import { MessageReceived } from '../models/message.model';

@Injectable({
  providedIn: 'root'
})
export class ChatSignalRService {
  private authService = inject(AuthService);
  private hubConnection?: HubConnection;
  
  // Connection state
  private connectionState = signal<HubConnectionState>(HubConnectionState.Disconnected);
  public readonly connectionState$ = signal(this.connectionState());
  
  // Observables for events
  private messageReceivedSubject = new Subject<MessageReceived>();
  private messageSentSubject = new Subject<any>();
  private messageReadSubject = new Subject<any>();
  
  public messageReceived$: Observable<MessageReceived> = this.messageReceivedSubject.asObservable();
  public messageSent$: Observable<any> = this.messageSentSubject.asObservable();
  public messageRead$: Observable<any> = this.messageReadSubject.asObservable();

  // Start connection
  public startConnection(): Promise<void> {
    const token = this.authService.getToken();
    
    if (!token) {
      console.error('No token available for SignalR connection');
      return Promise.reject('No token');
    }

    if (this.hubConnection?.state === HubConnectionState.Connected) {
      return Promise.resolve();
    }

    // SignalR automatically converts http/https to ws/wss
    const hubUrl = environment.apiUrl.replace('/api', '');
    this.hubConnection = new HubConnectionBuilder()
      .withUrl(`${hubUrl}/hubs/chat`, {
        accessTokenFactory: () => token
      })
      .withAutomaticReconnect({
        nextRetryDelayInMilliseconds: retryContext => {
          if (retryContext.previousRetryCount === 0) return 0;
          if (retryContext.previousRetryCount === 1) return 2000;
          if (retryContext.previousRetryCount === 2) return 5000;
          if (retryContext.previousRetryCount === 3) return 10000;
          return 30000;
        }
      })
      .build();

    this.registerHandlers();

    return this.hubConnection
      .start()
      .then(() => {
        console.log('✅ Connected to ChatHub');
        this.connectionState.set(HubConnectionState.Connected);
      })
      .catch(err => {
        console.error('❌ Error connecting to ChatHub:', err);
        this.connectionState.set(HubConnectionState.Disconnected);
        throw err;
      });
  }

  // Register event listeners
  private registerHandlers(): void {
    if (!this.hubConnection) return;

    this.hubConnection.on('ReceiveMessage', (data: MessageReceived) => {
      this.messageReceivedSubject.next(data);
    });

    this.hubConnection.on('MessageSent', (data: any) => {
      this.messageSentSubject.next(data);
    });

    this.hubConnection.on('MessageRead', (data: any) => {
      this.messageReadSubject.next(data);
    });

    this.hubConnection.onreconnecting(() => {
      console.log('🔄 Reconnecting to ChatHub...');
      this.connectionState.set(HubConnectionState.Reconnecting);
    });

    this.hubConnection.onreconnected(() => {
      console.log('✅ Reconnected to ChatHub');
      this.connectionState.set(HubConnectionState.Connected);
    });

    this.hubConnection.onclose(() => {
      console.log('❌ Disconnected from ChatHub');
      this.connectionState.set(HubConnectionState.Disconnected);
    });
  }

  // Send message
  public async sendMessage(conversationId: number, content: string): Promise<void> {
    if (!this.hubConnection || this.hubConnection.state !== HubConnectionState.Connected) {
      throw new Error('Hub connection is not active');
    }

    try {
      await this.hubConnection.invoke('SendMessage', conversationId, content);
    } catch (error) {
      console.error('Error sending message:', error);
      throw error;
    }
  }

  // Mark message as read
  public async markAsRead(messageId: number): Promise<void> {
    if (!this.hubConnection || this.hubConnection.state !== HubConnectionState.Connected) {
      return;
    }

    try {
      await this.hubConnection.invoke('MarkAsRead', messageId);
    } catch (error) {
      console.error('Error marking message as read:', error);
    }
  }

  // Join conversation group
  public async joinConversation(conversationId: number): Promise<void> {
    if (!this.hubConnection || this.hubConnection.state !== HubConnectionState.Connected) {
      return;
    }

    try {
      await this.hubConnection.invoke('JoinConversation', conversationId);
    } catch (error) {
      console.error('Error joining conversation:', error);
    }
  }

  // Leave conversation group
  public async leaveConversation(conversationId: number): Promise<void> {
    if (!this.hubConnection || this.hubConnection.state !== HubConnectionState.Connected) {
      return;
    }

    try {
      await this.hubConnection.invoke('LeaveConversation', conversationId);
    } catch (error) {
      console.error('Error leaving conversation:', error);
    }
  }

  // Stop connection
  public async stopConnection(): Promise<void> {
    if (this.hubConnection) {
      await this.hubConnection.stop();
      this.hubConnection = undefined;
      this.connectionState.set(HubConnectionState.Disconnected);
      console.log('Disconnected from ChatHub');
    }
  }

  // Check if connected
  public isConnected(): boolean {
    return this.hubConnection?.state === HubConnectionState.Connected;
  }

  // Get connection state
  public getConnectionState(): HubConnectionState {
    return this.connectionState();
  }
}

