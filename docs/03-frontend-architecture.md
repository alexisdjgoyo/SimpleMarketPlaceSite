# Frontend Architecture

## 🏗️ Angular 20 Architecture

The frontend follows a modular and scalable architecture based on Angular best practices.

## 📁 Folder Structure

```
MarketPlaceFrontEnd/src/
├── app/
│   ├── core/                     # Singleton module (global services)
│   │   ├── guards/              # Route guards
│   │   │   ├── auth.guard.ts
│   │   │   └── no-auth.guard.ts
│   │   │
│   │   ├── interceptors/        # HTTP interceptors
│   │   │   ├── auth.interceptor.ts
│   │   │   ├── error.interceptor.ts
│   │   │   └── loading.interceptor.ts
│   │   │
│   │   ├── services/            # Global services
│   │   │   ├── auth.service.ts
│   │   │   ├── storage.service.ts
│   │   │   ├── notification.service.ts
│   │   │   └── websocket.service.ts
│   │   │
│   │   └── models/              # Global models/interfaces
│   │       ├── user.model.ts
│   │       ├── api-response.model.ts
│   │       └── auth.model.ts
│   │
│   ├── shared/                   # Shared components/services
│   │   ├── components/
│   │   │   ├── navbar/
│   │   │   ├── footer/
│   │   │   ├── loading-spinner/
│   │   │   ├── confirm-dialog/
│   │   │   └── image-upload/
│   │   │
│   │   ├── pipes/               # Custom pipes
│   │   │   ├── time-ago.pipe.ts
│   │   │   ├── currency-format.pipe.ts
│   │   │   └── truncate.pipe.ts
│   │   │
│   │   ├── directives/          # Custom directives
│   │   │   └── lazy-load-image.directive.ts
│   │   │
│   │   └── validators/          # Custom validators
│   │       └── custom-validators.ts
│   │
│   ├── features/                 # Feature modules
│   │   ├── auth/                # Authentication
│   │   │   ├── components/
│   │   │   │   ├── login/
│   │   │   │   ├── register/
│   │   │   │   └── forgot-password/
│   │   │   ├── services/
│   │   │   │   └── auth-api.service.ts
│   │   │   └── auth-routing.module.ts
│   │   │
│   │   ├── listings/            # Listings
│   │   │   ├── components/
│   │   │   │   ├── listing-list/
│   │   │   │   ├── listing-detail/
│   │   │   │   ├── listing-form/
│   │   │   │   ├── listing-card/
│   │   │   │   └── listing-filter/
│   │   │   ├── services/
│   │   │   │   └── listing.service.ts
│   │   │   ├── models/
│   │   │   │   └── listing.model.ts
│   │   │   └── listings-routing.module.ts
│   │   │
│   │   ├── auctions/            # Auctions
│   │   │   ├── components/
│   │   │   │   ├── auction-list/
│   │   │   │   ├── auction-detail/
│   │   │   │   ├── bid-form/
│   │   │   │   └── bid-history/
│   │   │   ├── services/
│   │   │   │   └── auction.service.ts
│   │   │   ├── models/
│   │   │   │   └── auction.model.ts
│   │   │   └── auctions-routing.module.ts
│   │   │
│   │   ├── messages/            # Messaging
│   │   │   ├── components/
│   │   │   │   ├── chat-list/
│   │   │   │   ├── chat-window/
│   │   │   │   ├── message-item/
│   │   │   │   └── conversation-list/
│   │   │   ├── services/
│   │   │   │   ├── message.service.ts
│   │   │   │   └── chat-signalr.service.ts
│   │   │   ├── models/
│   │   │   │   └── message.model.ts
│   │   │   └── messages-routing.module.ts
│   │   │
│   │   ├── user/                # User profile
│   │   │   ├── components/
│   │   │   │   ├── profile/
│   │   │   │   ├── my-listings/
│   │   │   │   └── settings/
│   │   │   ├── services/
│   │   │   │   └── user.service.ts
│   │   │   └── user-routing.module.ts
│   │   │
│   │   └── home/                # Home page
│   │       ├── components/
│   │       │   └── home/
│   │       └── home-routing.module.ts
│   │
│   ├── layout/                   # App layouts
│   │   ├── main-layout/
│   │   ├── auth-layout/
│   │   └── empty-layout/
│   │
│   ├── app.component.ts
│   ├── app.component.html
│   ├── app.component.scss
│   ├── app.config.ts            # App configuration (Angular 20)
│   └── app.routes.ts            # Main routes
│
├── assets/                       # Static resources
│   ├── images/
│   ├── icons/
│   └── i18n/                    # Translations (future)
│
├── environments/                 # Environment configuration
│   ├── environment.ts
│   └── environment.prod.ts
│
├── styles/                       # Global styles
│   ├── _variables.scss
│   ├── _mixins.scss
│   ├── _typography.scss
│   └── styles.scss
│
├── index.html
├── main.ts
└── styles.scss
```

## 🔄 Component Architecture

### Component Types

1. **Smart Components (Container Components)**
   - Connected to services
   - Handle business logic
   - Manage local state
   - Location: Main feature folders

2. **Presentational Components (Dumb Components)**
   - Only receive data via @Input()
   - Emit events via @Output()
   - No service dependencies
   - Reusable
   - Location: shared/components or subcomponents

### Example: Smart Component
```typescript
// features/listings/components/listing-list/listing-list.component.ts
@Component({
  selector: 'app-listing-list',
  standalone: true, // Angular 20 standalone
  imports: [CommonModule, ListingCardComponent]
})
export class ListingListComponent implements OnInit {
  listings = signal<Listing[]>([]);
  loading = signal<boolean>(false);
  
  constructor(private listingService: ListingService) {}
  
  ngOnInit() {
    this.loadListings();
  }
  
  private loadListings() {
    this.loading.set(true);
    this.listingService.getAll().subscribe({
      next: (data) => this.listings.set(data),
      complete: () => this.loading.set(false)
    });
  }
}
```

### Example: Presentational Component
```typescript
// shared/components/listing-card/listing-card.component.ts
@Component({
  selector: 'app-listing-card',
  standalone: true
})
export class ListingCardComponent {
  @Input({ required: true }) listing!: Listing;
  @Output() cardClick = new EventEmitter<number>();
  
  onCardClick() {
    this.cardClick.emit(this.listing.id);
  }
}
```

## 🎯 State Management

### Recommended Options (in order)

1. **Signals (Angular 20 native)** ⭐ RECOMMENDED
   - Reactive state management
   - Better performance
   - Simple syntax

```typescript
export class UserService {
  private userSignal = signal<User | null>(null);
  
  // Read-only for components
  user = this.userSignal.asReadonly();
  
  setUser(user: User) {
    this.userSignal.set(user);
  }
}
```

2. **RxJS BehaviorSubject** (for complex cases)
```typescript
export class AuthService {
  private currentUserSubject = new BehaviorSubject<User | null>(null);
  currentUser$ = this.currentUserSubject.asObservable();
  
  setCurrentUser(user: User) {
    this.currentUserSubject.next(user);
  }
}
```

3. **NgRx** (only if project grows significantly - NOT initially)

### Recommended State for This Project

```typescript
// core/services/state.service.ts
@Injectable({ providedIn: 'root' })
export class StateService {
  // Authenticated user
  currentUser = signal<User | null>(null);
  
  // Global loading state
  isLoading = signal<boolean>(false);
  
  // Unread notifications
  unreadMessages = signal<number>(0);
}
```

## 🔐 Authentication

### AuthGuard
```typescript
export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  
  if (authService.isAuthenticated()) {
    return true;
  }
  
  return router.createUrlTree(['/auth/login']);
};
```

### AuthInterceptor
```typescript
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const token = authService.getToken();
  
  if (token) {
    req = req.clone({
      setHeaders: { Authorization: `Bearer ${token}` }
    });
  }
  
  return next(req);
};
```

## 🌐 HTTP Services

### Base Service Structure
```typescript
@Injectable({ providedIn: 'root' })
export class ListingService {
  private apiUrl = `${environment.apiUrl}/listings`;
  
  constructor(private http: HttpClient) {}
  
  getAll(): Observable<Listing[]> {
    return this.http.get<Listing[]>(this.apiUrl);
  }
  
  getById(id: number): Observable<Listing> {
    return this.http.get<Listing>(`${this.apiUrl}/${id}`);
  }
  
  create(listing: CreateListingDto): Observable<Listing> {
    return this.http.post<Listing>(this.apiUrl, listing);
  }
  
  update(id: number, listing: UpdateListingDto): Observable<Listing> {
    return this.http.put<Listing>(`${this.apiUrl}/${id}`, listing);
  }
  
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
```

## 🔌 WebSockets (SignalR)

### Chat Service
```typescript
@Injectable({ providedIn: 'root' })
export class ChatSignalRService {
  private hubConnection?: HubConnection;
  
  messages$ = new Subject<Message>();
  
  startConnection() {
    this.hubConnection = new HubConnectionBuilder()
      .withUrl(`${environment.apiUrl}/hubs/chat`, {
        accessTokenFactory: () => this.authService.getToken()!
      })
      .withAutomaticReconnect()
      .build();
    
    this.hubConnection.start().then(() => {
      this.registerHandlers();
    });
  }
  
  private registerHandlers() {
    this.hubConnection?.on('ReceiveMessage', (message: Message) => {
      this.messages$.next(message);
    });
  }
  
  sendMessage(message: SendMessageDto) {
    return this.hubConnection?.invoke('SendMessage', message);
  }
}
```

## 🎨 UI Framework

### Option 1: Angular Material ⭐ RECOMMENDED
```bash
ng add @angular/material
```

**Advantages:**
- Perfect Angular integration
- Accessible components
- Advanced theming
- Well documented

### Option 2: Bootstrap 5 + ng-bootstrap
```bash
npm install bootstrap @ng-bootstrap/ng-bootstrap
```

**Advantages:**
- Familiar design
- Quick prototyping
- Robust grid system

### Option 3: PrimeNG
**Advantages:**
- Many components
- Free and premium
- Good for dashboards

## 🛣️ Routing

### Route Structure
```typescript
// app.routes.ts
export const routes: Routes = [
  {
    path: '',
    component: MainLayoutComponent,
    children: [
      { path: '', redirectTo: 'home', pathMatch: 'full' },
      { 
        path: 'home', 
        loadComponent: () => import('./features/home/home.component')
      },
      { 
        path: 'listings',
        loadChildren: () => import('./features/listings/listings.routes'),
        canActivate: [authGuard]
      },
      { 
        path: 'auctions',
        loadChildren: () => import('./features/auctions/auctions.routes')
      },
      { 
        path: 'messages',
        loadChildren: () => import('./features/messages/messages.routes'),
        canActivate: [authGuard]
      },
      { 
        path: 'profile',
        loadChildren: () => import('./features/user/user.routes'),
        canActivate: [authGuard]
      }
    ]
  },
  {
    path: 'auth',
    component: AuthLayoutComponent,
    children: [
      {
        path: 'login',
        loadComponent: () => import('./features/auth/login/login.component'),
        canActivate: [noAuthGuard]
      },
      {
        path: 'register',
        loadComponent: () => import('./features/auth/register/register.component'),
        canActivate: [noAuthGuard]
      }
    ]
  },
  { path: '**', redirectTo: 'home' }
];
```

## 📱 Responsive Design

### Breakpoints
```scss
// styles/_variables.scss
$breakpoint-mobile: 576px;
$breakpoint-tablet: 768px;
$breakpoint-desktop: 992px;
$breakpoint-wide: 1200px;

// Mixins
@mixin mobile {
  @media (max-width: $breakpoint-mobile) { @content; }
}

@mixin tablet {
  @media (min-width: $breakpoint-tablet) { @content; }
}
```

## 🧪 Testing (Future)

```
src/app/features/listings/
├── components/
│   ├── listing-list/
│   │   ├── listing-list.component.ts
│   │   ├── listing-list.component.html
│   │   ├── listing-list.component.scss
│   │   └── listing-list.component.spec.ts  ← Unit tests
│   └── ...
└── services/
    ├── listing.service.ts
    └── listing.service.spec.ts  ← Unit tests
```

## 📦 Main Dependencies

```json
{
  "dependencies": {
    "@angular/animations": "^20.0.0",
    "@angular/common": "^20.0.0",
    "@angular/core": "^20.0.0",
    "@angular/forms": "^20.0.0",
    "@angular/platform-browser": "^20.0.0",
    "@angular/router": "^20.0.0",
    "@angular/material": "^20.0.0",
    "@microsoft/signalr": "^8.0.0",
    "rxjs": "^7.8.0"
  }
}
```

## 🎯 Best Practices

1. **Lazy Loading**: Load modules on demand
2. **OnPush Change Detection**: Optimize performance
3. **Standalone Components**: Use standalone components (Angular 20)
4. **Signals**: Prefer Signals over BehaviorSubject
5. **Async Pipe**: Use async pipe in templates
6. **TrackBy**: Use trackBy in *ngFor
7. **Unsubscribe**: Clean up subscriptions (takeUntilDestroyed)
