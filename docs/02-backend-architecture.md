# Backend Architecture

## 🏗️ Clean Architecture Principles

The backend follows **Clean Architecture** principles with the following layers:

```
Presentation Layer (API/Controllers)
        ↓
Application Layer (Services/Use Cases)
        ↓
Domain Layer (Models/Entities)
        ↓
Infrastructure Layer (Data Access/External Services)
```

## 📁 Folder Structure

```
MarketPlaceBackend/
├── Controllers/              # API Controllers (Presentation Layer)
│   ├── AuthController.cs
│   ├── UsersController.cs
│   ├── ListingsController.cs
│   ├── MessagesController.cs
│   └── AuctionsController.cs
│
├── Models/                   # Domain models (Domain Layer)
│   ├── Entities/            # Domain entities
│   │   ├── User.cs
│   │   ├── Listing.cs
│   │   ├── Auction.cs
│   │   ├── Message.cs
│   │   ├── Conversation.cs
│   │   └── Bid.cs
│   │
│   └── DTOs/                # Data Transfer Objects
│       ├── Auth/
│       │   ├── LoginRequestDto.cs
│       │   ├── RegisterRequestDto.cs
│       │   └── AuthResponseDto.cs
│       ├── Users/
│       │   ├── UserDto.cs
│       │   └── UserProfileDto.cs
│       ├── Listings/
│       │   ├── CreateListingDto.cs
│       │   ├── UpdateListingDto.cs
│       │   └── ListingDto.cs
│       ├── Messages/
│       │   ├── SendMessageDto.cs
│       │   └── MessageDto.cs
│       └── Auctions/
│           ├── CreateAuctionDto.cs
│           ├── BidDto.cs
│           └── AuctionDto.cs
│
├── Services/                 # Business logic (Application Layer)
│   ├── Interfaces/          # Service contracts
│   │   ├── IAuthService.cs
│   │   ├── IUserService.cs
│   │   ├── IListingService.cs
│   │   ├── IMessageService.cs
│   │   ├── IAuctionService.cs
│   │   └── IFileService.cs
│   │
│   └── Implementations/     # Concrete implementations
│       ├── AuthService.cs
│       ├── UserService.cs
│       ├── ListingService.cs
│       ├── MessageService.cs
│       ├── AuctionService.cs
│       └── FileService.cs
│
├── Repositories/             # Data access (Infrastructure Layer)
│   ├── Interfaces/
│   │   ├── IUserRepository.cs
│   │   ├── IListingRepository.cs
│   │   ├── IMessageRepository.cs
│   │   ├── IAuctionRepository.cs
│   │   └── IUnitOfWork.cs
│   │
│   └── Implementations/
│       ├── UserRepository.cs
│       ├── ListingRepository.cs
│       ├── MessageRepository.cs
│       ├── AuctionRepository.cs
│       └── UnitOfWork.cs
│
├── Data/                     # Database configuration
│   ├── ApplicationDbContext.cs
│   ├── DbInitializer.cs
│   └── Migrations/
│
├── Hubs/                     # SignalR Hubs (WebSockets)
│   └── ChatHub.cs
│
├── Middleware/               # Custom middleware
│   ├── ErrorHandlingMiddleware.cs
│   └── JwtMiddleware.cs
│
├── Helpers/                  # Utilities and helpers
│   ├── MappingProfiles.cs   # AutoMapper profiles
│   ├── JwtHelper.cs
│   └── PasswordHelper.cs
│
├── Configuration/            # Configurations
│   ├── JwtSettings.cs
│   └── FileUploadSettings.cs
│
├── Validators/               # FluentValidation validators
│   ├── LoginRequestValidator.cs
│   ├── RegisterRequestValidator.cs
│   └── CreateListingValidator.cs
│
├── Program.cs               # Entry point
├── appsettings.json         # Configuration
└── appsettings.Development.json
```

## 🔄 Data Flow

### Request Flow (Read)
```
Client Request
    ↓
Controller (validates JWT)
    ↓
Service (business logic)
    ↓
Repository (data access)
    ↓
Database (SQLite)
    ↓
Entity → DTO (AutoMapper)
    ↓
JSON Response
```

### Command Flow (Write)
```
Client Request + DTO
    ↓
Controller (validates DTO with FluentValidation)
    ↓
Service (business logic)
    ↓
Repository (persistence)
    ↓
UnitOfWork.SaveChanges()
    ↓
Response (DTO)
```

## 🎯 Responsibilities by Layer

### 1. Controllers (Presentation)
- Receive HTTP requests
- Validate input data (basic)
- Call appropriate services
- Return HTTP responses
- Handle HTTP status codes

**Example:**
```csharp
[ApiController]
[Route("api/[controller]")]
public class ListingsController : ControllerBase
{
    private readonly IListingService _listingService;
    
    [HttpGet]
    public async Task<ActionResult<List<ListingDto>>> GetAllListings()
    {
        var listings = await _listingService.GetAllAsync();
        return Ok(listings);
    }
}
```

### 2. Services (Application)
- Business logic
- Coordination between repositories
- Complex validations
- Data transformation (Entity ↔ DTO)
- Operation orchestration

**Responsibilities:**
- DO NOT access database directly (use repositories)
- DO NOT return entities (use DTOs)
- DO contain complex business logic
- DO handle multiple transactions

### 3. Repositories (Infrastructure)
- Direct database access
- LINQ queries
- Basic CRUD operations
- NO business logic
- Return entities (not DTOs)

**Repository Pattern:**
```csharp
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<List<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
}
```

### 4. Models/Entities (Domain)
- Business object representation
- Properties and relationships
- No logic (or minimal domain logic)
- EF Core annotations

### 5. DTOs (Data Transfer)
- API contracts
- Data validations (Attributes)
- No business logic
- Simplified versions of entities

## 🔐 Authentication and Authorization

### JWT (JSON Web Tokens)
```
Login
  ↓
AuthService validates credentials
  ↓
JwtHelper generates token
  ↓
Token → Client
  ↓
Client includes token in headers (Authorization: Bearer <token>)
  ↓
Middleware validates token
  ↓
Access to protected resources
```

### Configuration in Controllers
```csharp
[Authorize]  // Requires authentication
[HttpGet("profile")]
public async Task<ActionResult<UserDto>> GetProfile()
{
    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    // ...
}
```

## 📦 Main Dependencies

### NuGet Packages
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.*" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.*" />
<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.0.*" />
<PackageReference Include="Microsoft.AspNetCore.SignalR" Version="8.0.*" />
<PackageReference Include="AutoMapper.Extensions.Microsoft.DependencyInjection" Version="12.0.*" />
<PackageReference Include="FluentValidation.AspNetCore" Version="11.3.*" />
<PackageReference Include="BCrypt.Net-Next" Version="4.0.*" />
<PackageReference Include="Swashbuckle.AspNetCore" Version="6.5.*" />
```

## 🔧 Service Configuration (Program.cs)

### Dependency Injection
```csharp
// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IListingRepository, ListingRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IListingService, ListingService>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

// JWT Authentication
builder.Services.AddAuthentication(/* JWT config */);

// SignalR
builder.Services.AddSignalR();

// CORS
builder.Services.AddCors(/* CORS config */);
```

## 🎨 Design Patterns Used

1. **Repository Pattern**: Data access abstraction
2. **Unit of Work**: Transaction management
3. **Dependency Injection**: Inversion of control
4. **DTO Pattern**: Contract separation
5. **Service Layer**: Centralized business logic
6. **Factory Pattern**: Complex object creation (if needed)

## 🧪 Testing (Future)

```
MarketPlaceBackend.Tests/
├── UnitTests/
│   ├── Services/
│   └── Validators/
├── IntegrationTests/
│   ├── Controllers/
│   └── Repositories/
└── TestHelpers/
```

## 📝 Code Conventions

- **Async/Await**: All I/O methods are asynchronous
- **Naming**: PascalCase for public, camelCase for private
- **Interfaces**: "I" prefix (IUserService)
- **DTOs**: "Dto" suffix (UserDto)
- **Repositories**: "Repository" suffix
- **Services**: "Service" suffix
