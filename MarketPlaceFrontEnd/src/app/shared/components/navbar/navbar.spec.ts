import { ComponentFixture, TestBed, fakeAsync, tick } from '@angular/core/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { Router, ActivatedRoute } from '@angular/router';
import { Subject } from 'rxjs';
import { NavbarComponent } from './navbar';
import { AuthService } from '../../../core/services/auth.service';
import { MessageService } from '../../../core/services/message.service';
import { ChatSignalRService } from '../../../core/services/chat-signalr.service';

describe('NavbarComponent', () => {
  let component: NavbarComponent;
  let fixture: ComponentFixture<NavbarComponent>;
  let authService: jasmine.SpyObj<AuthService>;
  let messageService: jasmine.SpyObj<MessageService>;
  let chatService: jasmine.SpyObj<ChatSignalRService>;
  let router: jasmine.SpyObj<Router>;
  let messageReceivedSubject: Subject<any>;

  beforeEach(async () => {
    messageReceivedSubject = new Subject();

    const authServiceSpy = jasmine.createSpyObj('AuthService', ['isAuthenticated', 'getCurrentUser', 'logout'], {
      currentUser: jasmine.createSpy().and.returnValue({ id: 1, email: 'test@test.com', username: 'testuser', firstName: 'Test', lastName: 'User', createdAt: new Date().toISOString() })
    });

    const messageServiceSpy = jasmine.createSpyObj('MessageService', ['getUnreadCount']);
    const chatServiceSpy = jasmine.createSpyObj('ChatSignalRService', ['startConnection'], {
      messageReceived$: messageReceivedSubject.asObservable()
    });
    const routerSpy = jasmine.createSpyObj('Router', ['navigate']);
    const activatedRouteSpy = jasmine.createSpyObj('ActivatedRoute', [], { snapshot: { paramMap: new Map() } });

    await TestBed.configureTestingModule({
      imports: [NavbarComponent, HttpClientTestingModule],
      providers: [
        { provide: AuthService, useValue: authServiceSpy },
        { provide: MessageService, useValue: messageServiceSpy },
        { provide: ChatSignalRService, useValue: chatServiceSpy },
        { provide: Router, useValue: routerSpy },
        { provide: ActivatedRoute, useValue: activatedRouteSpy }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(NavbarComponent);
    component = fixture.componentInstance;
    authService = TestBed.inject(AuthService) as jasmine.SpyObj<AuthService>;
    messageService = TestBed.inject(MessageService) as jasmine.SpyObj<MessageService>;
    chatService = TestBed.inject(ChatSignalRService) as jasmine.SpyObj<ChatSignalRService>;
    router = TestBed.inject(Router) as jasmine.SpyObj<Router>;
  });

  afterEach(() => {
    messageReceivedSubject.complete();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  describe('ngOnInit', () => {
    it('should load unread count when authenticated', () => {
      // Arrange
      authService.isAuthenticated.and.returnValue(true);
      messageService.getUnreadCount.and.returnValue({ subscribe: (callback: any) => {
        callback({ count: 5 });
      } } as any);

      // Act
      component.ngOnInit();
      fixture.detectChanges();

      // Assert
      expect(messageService.getUnreadCount).toHaveBeenCalled();
      expect(component.unreadCount()).toBe(5);
    });

    it('should not load unread count when not authenticated', () => {
      // Arrange
      authService.isAuthenticated.and.returnValue(false);

      // Act
      component.ngOnInit();

      // Assert
      expect(messageService.getUnreadCount).not.toHaveBeenCalled();
    });

    it('should listen for new messages when authenticated', (done) => {
      // Arrange
      authService.isAuthenticated.and.returnValue(true);
      messageService.getUnreadCount.and.returnValue({ 
        subscribe: (callback: any) => {
          callback({ count: 0 });
          done();
        } 
      } as any);

      // Act
      component.ngOnInit();
      
      // Simulate receiving a message
      messageReceivedSubject.next({});
    });
  });

  describe('ngOnDestroy', () => {
    it('should complete destroy subject', () => {
      // Arrange
      const destroySpy = spyOn(component['destroy$'], 'complete');
      const destroyNextSpy = spyOn(component['destroy$'], 'next');

      // Act
      component.ngOnDestroy();

      // Assert
      expect(destroyNextSpy).toHaveBeenCalled();
      expect(destroySpy).toHaveBeenCalled();
    });
  });

  describe('showNotificationBadge', () => {
    it('should show notification and hide after 5 seconds', fakeAsync(() => {
      // Act
      component.showNotificationBadge();
      fixture.detectChanges();

      // Assert - notification should be shown
      expect(component.showNotification()).toBe(true);

      // Move time forward 5 seconds
      tick(5000);
      fixture.detectChanges();

      // Assert - notification should be hidden
      expect(component.showNotification()).toBe(false);
    }));
  });

  describe('dismissNotification', () => {
    it('should hide notification', () => {
      // Arrange
      component.showNotification.set(true);

      // Act
      component.dismissNotification();

      // Assert
      expect(component.showNotification()).toBe(false);
    });
  });

  describe('logout', () => {
    it('should call authService logout and clear counters', () => {
      // Arrange
      component.unreadCount.set(5);
      component.showNotification.set(true);
      authService.logout.and.stub();

      // Act
      component.logout();

      // Assert
      expect(authService.logout).toHaveBeenCalled();
      expect(component.unreadCount()).toBe(0);
      expect(component.showNotification()).toBe(false);
    });
  });

  describe('loadUnreadCount', () => {
    it('should update unread count from service', () => {
      // Arrange
      messageService.getUnreadCount.and.returnValue({
        subscribe: (callback: any) => {
          callback({ count: 10 });
        }
      } as any);

      // Act
      component.loadUnreadCount();
      fixture.detectChanges();

      // Assert
      expect(component.unreadCount()).toBe(10);
    });

    it('should handle errors gracefully', () => {
      // Arrange
      const consoleErrorSpy = spyOn(console, 'error');
      messageService.getUnreadCount.and.returnValue({
        subscribe: (success: any, error: any) => {
          error({ message: 'Test error' });
        }
      } as any);

      // Act
      component.loadUnreadCount();

      // Assert
      expect(consoleErrorSpy).toHaveBeenCalled();
    });
  });

  describe('computed properties', () => {
    it('should compute isAuthenticated from authService', () => {
      // Arrange
      authService.isAuthenticated.and.returnValue(true);

      // Act
      const result = component.isAuthenticated();

      // Assert
      expect(result).toBe(true);
      expect(authService.isAuthenticated).toHaveBeenCalled();
    });
  });
});

