import { Injectable, inject, effect } from '@angular/core';
import { AuthService } from './auth.service';
import { ChatSignalRService } from './chat-signalr.service';

@Injectable({
  providedIn: 'root'
})
export class AppInitService {
  private authService = inject(AuthService);
  private chatService = inject(ChatSignalRService);

  constructor() {
    // Listen to authentication changes using effect
    effect(() => {
      const user = this.authService.currentUser();
      if (user && !this.chatService.isConnected()) {
        this.chatService.startConnection().catch((err: any) => {
          console.error('Failed to connect to SignalR:', err);
        });
      } else if (!user && this.chatService.isConnected()) {
        this.chatService.stopConnection();
      }
    });
  }

  async init(): Promise<void> {
    // Connect to SignalR if user is authenticated
    if (this.authService.isAuthenticated()) {
      try {
        await this.chatService.startConnection();
        console.log('SignalR connected on app init');
      } catch (error) {
        console.error('Failed to connect to SignalR on init:', error);
      }
    }
  }
}

