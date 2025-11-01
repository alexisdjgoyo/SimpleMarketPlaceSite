import { Component, ChangeDetectionStrategy, ChangeDetectorRef, computed, inject, signal, OnInit, OnDestroy } from '@angular/core';
import { RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { Subject, takeUntil } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';
import { MessageService } from '../../../core/services/message.service';
import { ChatSignalRService } from '../../../core/services/chat-signalr.service';

@Component({
  selector: 'app-navbar',
  imports: [CommonModule, RouterModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './navbar.html',
  styleUrl: './navbar.css'
})
export class NavbarComponent implements OnInit, OnDestroy {
  private authService = inject(AuthService);
  private messageService = inject(MessageService);
  private chatService = inject(ChatSignalRService);
  private cdr = inject(ChangeDetectorRef);
  private destroy$ = new Subject<void>();
  
  isAuthenticated = computed(() => this.authService.isAuthenticated());
  currentUser = this.authService.currentUser;
  unreadCount = signal<number>(0);
  showNotification = signal<boolean>(false);

  ngOnInit(): void {
    // Load unread count if authenticated
    if (this.authService.isAuthenticated()) {
      this.loadUnreadCount();
      
      // Listen for new messages
      this.chatService.messageReceived$
        .pipe(takeUntil(this.destroy$))
        .subscribe(() => {
          this.loadUnreadCount();
          this.showNotificationBadge();
        });
    }
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadUnreadCount(): void {
    this.messageService.getUnreadCount().subscribe({
      next: (response) => {
        this.unreadCount.set(response.count);
        this.cdr.markForCheck();
      },
      error: (err) => {
        console.error('Error loading unread count:', err);
      }
    });
  }
  
  showNotificationBadge(): void {
    this.showNotification.set(true);
    this.cdr.markForCheck();
    // Hide notification after 5 seconds
    setTimeout(() => {
      this.showNotification.set(false);
      this.cdr.markForCheck();
    }, 5000);
  }
  
  dismissNotification(): void {
    this.showNotification.set(false);
    this.cdr.markForCheck();
  }
  
  logout(): void {
    this.authService.logout();
    this.unreadCount.set(0);
    this.showNotification.set(false);
  }
}

