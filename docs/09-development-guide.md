# Step-by-Step Development Guide

## 🎯 Objective

This guide will take you through the complete development process of the SimpleMarketPlace project, from initial setup to deployment.

---

## 📋 Development Phases

### ✅ Phase 0: Initial Setup

#### Backend

1. **Create ASP.NET Core project**
```bash
cd MarketPlaceBackend
dotnet new webapi -n MarketPlaceBackend
```

2. **Install NuGet packages**
```bash
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package Microsoft.AspNetCore.SignalR
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection
dotnet add package FluentValidation.AspNetCore
dotnet add package BCrypt.Net-Next
dotnet add package Swashbuckle.AspNetCore
```

3. **Create folder structure**
```bash
mkdir -p Controllers Models/Entities Models/DTOs Services/Interfaces Services/Implementations
mkdir -p Repositories/Interfaces Repositories/Implementations Data Hubs Middleware
mkdir -p Helpers Configuration Validators
```

4. **Configure appsettings.json**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=marketplace.db"
  },
  "JwtSettings": {
    "Secret": "YOUR_VERY_LONG_AND_SECURE_SECRET_KEY_AT_LEAST_32_CHARACTERS",
    "Issuer": "MarketPlaceAPI",
    "Audience": "MarketPlaceClient",
    "ExpirationMinutes": 1440
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

#### Frontend

1. **Create Angular 20 project**
```bash
cd MarketPlaceFrontEnd
ng new MarketPlaceFrontEnd --standalone --routing --style=scss
```

2. **Install dependencies**
```bash
npm install @angular/material @angular/cdk
npm install @microsoft/signalr
npm install @angular/animations
```

3. **Configure environment**
```typescript
// src/environments/environment.ts
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5000/api'
};
```

4. **Create folder structure**
```bash
cd src/app
mkdir -p core/services core/guards core/interceptors core/models
mkdir -p shared/components shared/pipes shared/directives
mkdir -p features/auth features/listings features/auctions features/messages features/user
mkdir -p layout
```

---

### ✅ Phase 1: Implement Authentication

#### Backend

**Step 1.1: Create User model**
- File: `Models/Entities/User.cs`
- Reference: See `04-data-model.md`

**Step 1.2: Create authentication DTOs**
- `Models/DTOs/Auth/LoginRequestDto.cs`
- `Models/DTOs/Auth/RegisterRequestDto.cs`
- `Models/DTOs/Auth/AuthResponseDto.cs`

**Step 1.3: Configure DbContext**
- File: `Data/ApplicationDbContext.cs`
```csharp
public class ApplicationDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }
        
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // See 04-data-model.md for complete configuration
    }
}
```

**Step 1.4: Create initial migration**
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

**Step 1.5: Create JwtHelper and PasswordHelper**
- File: `Helpers/JwtHelper.cs` (See `07-authentication.md`)
- File: `Helpers/PasswordHelper.cs`

**Step 1.6: Create UserRepository**
- Interface: `Repositories/Interfaces/IUserRepository.cs`
- Implementation: `Repositories/Implementations/UserRepository.cs`

**Step 1.7: Create AuthService**
- Interface: `Services/Interfaces/IAuthService.cs`
- Implementation: `Services/Implementations/AuthService.cs`

**Step 1.8: Create AuthController**
- File: `Controllers/AuthController.cs`
- Endpoints: POST /register, POST /login

**Step 1.9: Configure JWT in Program.cs**
```csharp
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.AddScoped<JwtHelper>();
builder.Services.AddAuthentication(/* ... */);
builder.Services.AddAuthorization();
```

**Step 1.10: Test endpoints with Postman/Thunder Client**

#### Frontend

**Step 2.1: Create models**
- `core/models/auth.model.ts`
- `core/models/user.model.ts`

**Step 2.2: Create AuthService**
- `core/services/auth.service.ts`

**Step 2.3: Create AuthInterceptor**
- `core/interceptors/auth.interceptor.ts`

**Step 2.4: Create Guards**
- `core/guards/auth.guard.ts`
- `core/guards/no-auth.guard.ts`

**Step 2.5: Create Login component**
```bash
ng generate component features/auth/components/login --standalone
```

**Step 2.6: Create Register component**
```bash
ng generate component features/auth/components/register --standalone
```

**Step 2.7: Configure routes**
```typescript
export const routes: Routes = [
  { 
    path: 'auth/login', 
    loadComponent: () => import('./features/auth/login/login.component'),
    canActivate: [noAuthGuard]
  },
  { 
    path: 'auth/register', 
    loadComponent: () => import('./features/auth/register/register.component'),
    canActivate: [noAuthGuard]
  }
];
```

**Step 2.8: Test login/register**

---

### ✅ Phase 2: Listings CRUD

#### Backend

**Step 3.1: Create Listing model**
- `Models/Entities/Listing.cs`
- `Models/Entities/ListingImage.cs`

**Step 3.2: Create DTOs**
- `Models/DTOs/Listings/CreateListingDto.cs`
- `Models/DTOs/Listings/UpdateListingDto.cs`
- `Models/DTOs/Listings/ListingDto.cs`

**Step 3.3: Update DbContext**
```csharp
public DbSet<Listing> Listings { get; set; }
public DbSet<ListingImage> ListingImages { get; set; }
```

**Step 3.4: Create migration**
```bash
dotnet ef migrations add AddListings
dotnet ef database update
```

**Step 3.5: Create ListingRepository**
- Interface and implementation

**Step 3.6: Create ListingService**
- Methods: GetAll, GetById, Create, Update, Delete

**Step 3.7: Create ListingsController**
```csharp
[ApiController]
[Route("api/[controller]")]
public class ListingsController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ListingDto>>> GetAll() { }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<ListingDto>> GetById(int id) { }
    
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ListingDto>> Create(CreateListingDto dto) { }
    
    [Authorize]
    [HttpPut("{id}")]
    public async Task<ActionResult<ListingDto>> Update(int id, UpdateListingDto dto) { }
    
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) { }
}
```

**Step 3.8: Configure AutoMapper**
```csharp
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Listing, ListingDto>();
        CreateMap<CreateListingDto, Listing>();
        // ...
    }
}
```

#### Frontend

**Step 4.1: Create model**
- `features/listings/models/listing.model.ts`

**Step 4.2: Create ListingService**
```bash
ng generate service features/listings/services/listing
```

**Step 4.3: Create components**
```bash
ng generate component features/listings/components/listing-list --standalone
ng generate component features/listings/components/listing-detail --standalone
ng generate component features/listings/components/listing-form --standalone
ng generate component features/listings/components/listing-card --standalone
```

**Step 4.4: Implement listing-list**
- Display listings grid
- Pagination
- Basic filters

**Step 4.5: Implement listing-detail**
- Show complete details
- Images (carousel)
- Contact seller button

**Step 4.6: Implement listing-form**
- Reactive form
- Validations
- Image upload

**Step 4.7: Configure routes**
```typescript
{
  path: 'listings',
  children: [
    { path: '', component: ListingListComponent },
    { path: 'new', component: ListingFormComponent, canActivate: [authGuard] },
    { path: ':id', component: ListingDetailComponent },
    { path: ':id/edit', component: ListingFormComponent, canActivate: [authGuard] }
  ]
}
```

---

### ✅ Phase 3: Auction System

#### Backend

**Step 5.1: Create models**
- `Models/Entities/Auction.cs`
- `Models/Entities/Bid.cs`

**Step 5.2: Create DTOs**
- `Models/DTOs/Auctions/CreateAuctionDto.cs`
- `Models/DTOs/Auctions/AuctionDto.cs`
- `Models/DTOs/Auctions/BidDto.cs`

**Step 5.3: Migration**
```bash
dotnet ef migrations add AddAuctions
dotnet ef database update
```

**Step 5.4: Create repositories**
- `IAuctionRepository` / `AuctionRepository`
- `IBidRepository` / `BidRepository`

**Step 5.5: Create services**
- `IAuctionService` / `AuctionService`
  - Bid validation logic
  - Check auction time
  - Determine winner

**Step 5.6: Create AuctionsController**
```csharp
[HttpGet]
public async Task<ActionResult<List<AuctionDto>>> GetAll() { }

[HttpGet("{id}")]
public async Task<ActionResult<AuctionDto>> GetById(int id) { }

[Authorize]
[HttpPost]
public async Task<ActionResult<AuctionDto>> Create(CreateAuctionDto dto) { }

[Authorize]
[HttpPost("{id}/bids")]
public async Task<ActionResult<BidDto>> PlaceBid(int id, BidDto dto) { }
```

**Step 5.7: Background service to close auctions**
```csharp
public class AuctionExpirationService : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await CheckExpiredAuctions();
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}
```

#### Frontend

**Step 6.1: Create models and services**
- Similar to Listings

**Step 6.2: Create components**
```bash
ng generate component features/auctions/components/auction-list --standalone
ng generate component features/auctions/components/auction-detail --standalone
ng generate component features/auctions/components/bid-form --standalone
```

**Step 6.3: Implement countdown timer**
- Show remaining time
- Update in real-time

**Step 6.4: Implement bid form**
- Validate minimum amount
- Show current price + increment

---

### ✅ Phase 4: Real-Time Messaging

#### Backend

**Step 7.1: Create models**
- `Models/Entities/Conversation.cs`
- `Models/Entities/Message.cs`

**Step 7.2: Migration**
```bash
dotnet ef migrations add AddMessaging
dotnet ef database update
```

**Step 7.3: Create repositories and services**
- `IMessageRepository` / `MessageRepository`
- `IMessageService` / `MessageService`

**Step 7.4: Create MessagesController (REST)**
```csharp
[Authorize]
[HttpGet("conversations")]
public async Task<ActionResult<List<ConversationDto>>> GetConversations() { }

[Authorize]
[HttpGet("conversations/{id}")]
public async Task<ActionResult<ConversationDto>> GetConversation(int id) { }

[Authorize]
[HttpPost("conversations")]
public async Task<ActionResult<ConversationDto>> CreateConversation(CreateConversationDto dto) { }
```

**Step 7.5: Create ChatHub (SignalR)**
- `Hubs/ChatHub.cs` (See `06-websockets.md`)

**Step 7.6: Configure SignalR in Program.cs**
```csharp
builder.Services.AddSignalR();
app.MapHub<ChatHub>("/hubs/chat");
```

#### Frontend

**Step 8.1: Create ChatSignalRService**
- `features/messages/services/chat-signalr.service.ts`

**Step 8.2: Create components**
```bash
ng generate component features/messages/components/chat-list --standalone
ng generate component features/messages/components/chat-window --standalone
ng generate component features/messages/components/conversation-list --standalone
```

**Step 8.3: Implement real-time chat**
- Connect to SignalR on login
- Send/receive messages
- "Typing..." indicator
- Mark as read

**Step 8.4: Integrate with listings**
- "Contact seller" button in listing-detail
- Open chat with seller

---

### ✅ Phase 5: User Profile

#### Backend

**Step 9.1: Create UsersController**
```csharp
[Authorize]
[HttpGet("profile")]
public async Task<ActionResult<UserDto>> GetProfile() { }

[Authorize]
[HttpPut("profile")]
public async Task<ActionResult<UserDto>> UpdateProfile(UpdateUserDto dto) { }

[HttpGet("{id}")]
public async Task<ActionResult<PublicUserDto>> GetPublicProfile(int id) { }
```

#### Frontend

**Step 10.1: Create components**
```bash
ng generate component features/user/components/profile --standalone
ng generate component features/user/components/my-listings --standalone
ng generate component features/user/components/settings --standalone
```

**Step 10.2: Implement profile**
- Display user information
- Edit profile
- View my listings
- View my bids

---

### ✅ Phase 6: File Upload

#### Backend

**Step 11.1: Create FileService**
```csharp
public interface IFileService
{
    Task<string> SaveImageAsync(IFormFile file);
    Task DeleteImageAsync(string fileName);
}
```

**Step 11.2: Create FilesController**
```csharp
[Authorize]
[HttpPost("upload")]
public async Task<ActionResult<FileUploadDto>> Upload(IFormFile file)
{
    var url = await _fileService.SaveImageAsync(file);
    return Ok(new { url });
}
```

**Step 11.3: Configure storage**
- Local: save to `wwwroot/uploads`
- Future: Azure Blob Storage / AWS S3

#### Frontend

**Step 12.1: Create upload component**
```bash
ng generate component shared/components/image-upload --standalone
```

**Step 12.2: Implement drag & drop**
- Image preview
- Size/type validation
- Multiple images

---

### ✅ Phase 7: UI/UX Improvements

**Step 13.1: Implement navbar**
- Logo
- Navigation menu
- Search bar
- Login/register or profile buttons

**Step 13.2: Implement advanced filters**
- By category
- Price range
- Sorting

**Step 13.3: Implement search**
- Search bar
- Real-time filtering

**Step 13.4: Responsive design**
- Mobile-first
- Breakpoints

**Step 13.5: Loading states**
- Spinners
- Skeletons

**Step 13.6: Error handling**
- Toasts/Snackbars
- Friendly error messages

---

### ✅ Phase 8: Testing

#### Backend

**Step 14.1: Service unit tests**
```bash
dotnet new xunit -n MarketPlaceBackend.Tests
dotnet add package Moq
dotnet add package FluentAssertions
```

**Step 14.2: Integration tests**

#### Frontend

**Step 15.1: Component unit tests**
```bash
ng test
```

**Step 15.2: E2E tests (Playwright)**
```bash
npm init playwright@latest
```

---

### ✅ Phase 9: Optimization

**Step 16.1: Pagination (Backend)**
- Implement PagedResult<T>
- Limit/offset in queries

**Step 16.2: Caching (Backend)**
- Redis or in-memory cache for popular listings

**Step 16.3: Lazy loading (Frontend)**
- Lazy-loaded modules
- Lazy-loaded images

**Step 16.4: Bundle optimization**
```bash
ng build --configuration production
```

---

## 🎯 Daily Checklist

Before ending each development session:

- [ ] Code committed with descriptive message
- [ ] No compilation errors
- [ ] No linter warnings
- [ ] Documentation updated (if necessary)
- [ ] Endpoints tested (Backend)
- [ ] UI visually tested (Frontend)

---

## 💡 Development Tips

1. **Incremental development**: Implement one complete feature (Backend + Frontend) before moving to the next
2. **Frequent commits**: Make small and descriptive commits
3. **Constant testing**: Test each change before continuing
4. **Check documentation**: Always verify `docs/` before implementing
5. **Ask AI for help**: Mention relevant document when you need help

---

## 🐛 Common Troubleshooting

### Backend

**Error: Cannot create database**
```bash
dotnet ef database drop
dotnet ef database update
```

**Error: JWT validation fails**
- Verify Secret is the same in generation and validation
- Verify token hasn't expired

### Frontend

**Error: CORS**
- Verify CORS configuration in backend
- Verify `AllowCredentials()` is configured for SignalR

**Error: SignalR doesn't connect**
- Verify token is being sent correctly
- Verify hub endpoint is correct

---

## 📚 Document Reading Order

For each phase, read these documents in order:

1. **Phase 1 (Auth)**: `07-authentication.md`, `08-conventions.md`
2. **Phase 2 (Listings)**: `02-backend-architecture.md`, `03-frontend-architecture.md`, `04-data-model.md`, `05-api-endpoints.md`
3. **Phase 3 (Auctions)**: `04-data-model.md`, `05-api-endpoints.md`
4. **Phase 4 (Messaging)**: `06-websockets.md`, `04-data-model.md`
5. **Phase 5+**: Consult as needed
