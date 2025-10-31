# Code Standards and Conventions

## 🎯 General Principles

1. **KISS (Keep It Simple, Stupid)**: Simple and straightforward code
2. **DRY (Don't Repeat Yourself)**: Don't duplicate logic
3. **SOLID**: Object-oriented design principles
4. **Clean Code**: Readable and maintainable code
5. **Separation of Concerns**: Each class/function with one responsibility

---

## 🔷 Backend (C# / ASP.NET Core)

### Naming Conventions

#### Classes and Methods
```csharp
// ✅ CORRECT - PascalCase
public class UserService { }
public class ListingRepository { }

public async Task<User> GetUserByIdAsync(int id) { }
public void UpdateListingStatus(int id, string status) { }

// ❌ INCORRECT
public class userService { }
public async Task<User> getUserById(int id) { }
```

#### Variables and Parameters
```csharp
// ✅ CORRECT - camelCase for private, PascalCase for public
private readonly IUserRepository _userRepository; // Private with _
public string FirstName { get; set; }
public int UserId { get; set; }

int userId = 1;
string emailAddress = "test@example.com";

// ❌ INCORRECT
private readonly IUserRepository userRepository; // Missing _
public string first_name { get; set; } // Don't use snake_case
```

#### Interfaces
```csharp
// ✅ CORRECT - "I" prefix
public interface IUserService { }
public interface IListingRepository { }

// ❌ INCORRECT
public interface UserService { }
```

#### DTOs
```csharp
// ✅ CORRECT - "Dto" suffix
public class UserDto { }
public class CreateListingDto { }
public class LoginRequestDto { }

// ❌ INCORRECT
public class User { } // For DTOs specifically
public class CreateListing { }
```

### Class Structure

```csharp
public class UserService : IUserService
{
    // 1. Private fields
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<UserService> _logger;

    // 2. Constructor
    public UserService(
        IUserRepository userRepository,
        IMapper mapper,
        ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _logger = logger;
    }

    // 3. Public methods
    public async Task<UserDto> GetUserByIdAsync(int id)
    {
        // ...
    }

    public async Task<UserDto> UpdateUserAsync(int id, UpdateUserDto dto)
    {
        // ...
    }

    // 4. Private/helper methods
    private void ValidateUser(User user)
    {
        // ...
    }
}
```

### Async/Await

```csharp
// ✅ CORRECT
public async Task<List<Listing>> GetAllListingsAsync()
{
    return await _repository.GetAllAsync();
}

public async Task<Listing> CreateListingAsync(CreateListingDto dto)
{
    var listing = _mapper.Map<Listing>(dto);
    await _repository.AddAsync(listing);
    await _unitOfWork.SaveChangesAsync();
    return listing;
}

// ❌ INCORRECT - Don't use .Result or .Wait()
public List<Listing> GetAllListings()
{
    return _repository.GetAllAsync().Result; // ❌ Blocks thread
}
```

### Error Handling

```csharp
// ✅ CORRECT - Use custom exceptions
public async Task<User> GetUserByIdAsync(int id)
{
    var user = await _repository.GetByIdAsync(id);
    
    if (user == null)
    {
        throw new NotFoundException($"User with ID {id} not found");
    }
    
    return user;
}

// ✅ CORRECT - Try-catch in controllers
[HttpPost]
public async Task<ActionResult<ListingDto>> CreateListing(CreateListingDto dto)
{
    try
    {
        var listing = await _listingService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetListing), new { id = listing.Id }, listing);
    }
    catch (ValidationException ex)
    {
        return BadRequest(new { error = ex.Message });
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error creating listing");
        return StatusCode(500, new { error = "Internal server error" });
    }
}
```

### Logging

```csharp
// ✅ CORRECT
_logger.LogInformation("User {UserId} logged in at {Time}", userId, DateTime.UtcNow);
_logger.LogWarning("Invalid login attempt for email {Email}", email);
_logger.LogError(ex, "Error processing payment for order {OrderId}", orderId);

// ❌ INCORRECT - String concatenation
_logger.LogInformation("User " + userId + " logged in"); // ❌
```

### Validations

```csharp
// ✅ CORRECT - Use FluentValidation
public class CreateListingDtoValidator : AbstractValidator<CreateListingDto>
{
    public CreateListingDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than 0");

        RuleFor(x => x.Category)
            .NotEmpty()
            .Must(BeValidCategory).WithMessage("Invalid category");
    }

    private bool BeValidCategory(string category)
    {
        return ProductCategories.GetAll().Contains(category);
    }
}
```

### Repository Pattern

```csharp
// ✅ CORRECT
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<List<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
}

public class UserRepository : IRepository<User>, IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    // ... more specific methods
}
```

### Entity Framework

```csharp
// ✅ CORRECT - Use AsNoTracking for read-only queries
public async Task<List<Listing>> GetAllListingsAsync()
{
    return await _context.Listings
        .AsNoTracking()
        .Include(l => l.Images)
        .Include(l => l.User)
        .Where(l => l.Status == ListingStatus.Active)
        .OrderByDescending(l => l.CreatedAt)
        .ToListAsync();
}

// ✅ CORRECT - Projections for performance
public async Task<List<ListingDto>> GetAllListingDtosAsync()
{
    return await _context.Listings
        .Where(l => l.Status == ListingStatus.Active)
        .Select(l => new ListingDto
        {
            Id = l.Id,
            Title = l.Title,
            Price = l.Price,
            // ... only necessary fields
        })
        .ToListAsync();
}
```

---

## 🔶 Frontend (TypeScript / Angular)

### Naming Conventions

#### Files
```
// ✅ CORRECT - kebab-case
user.service.ts
listing-card.component.ts
auth.guard.ts
listing-list.component.html

// ❌ INCORRECT
UserService.ts
listingCard.component.ts
```

#### Classes and Components
```typescript
// ✅ CORRECT - PascalCase
export class UserService { }
export class ListingCardComponent { }
export class AuthGuard { }

// ❌ INCORRECT
export class userService { }
export class listing_card { }
```

#### Variables and Functions
```typescript
// ✅ CORRECT - camelCase
const userId = 1;
let currentUser: User | null = null;

function getUserById(id: number): Observable<User> {
  return this.http.get<User>(`/api/users/${id}`);
}

// ❌ INCORRECT
const UserId = 1;
const user_id = 1;
function GetUserById(id: number) { }
```

#### Constants
```typescript
// ✅ CORRECT - UPPER_SNAKE_CASE
const API_URL = 'http://localhost:5000/api';
const MAX_FILE_SIZE = 5 * 1024 * 1024; // 5MB

// ❌ INCORRECT
const apiUrl = 'http://localhost:5000/api';
const maxFileSize = 5242880;
```

### Component Structure

```typescript
@Component({
  selector: 'app-listing-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './listing-card.component.html',
  styleUrl: './listing-card.component.scss'
})
export class ListingCardComponent implements OnInit, OnDestroy {
  // 1. Inputs/Outputs
  @Input({ required: true }) listing!: Listing;
  @Output() cardClick = new EventEmitter<number>();

  // 2. Signals/State
  isLoading = signal<boolean>(false);
  error = signal<string | null>(null);

  // 3. Services (injection)
  private listingService = inject(ListingService);
  private router = inject(Router);

  // 4. Constructor (only if necessary)
  constructor() {}

  // 5. Lifecycle hooks
  ngOnInit() {
    this.loadData();
  }

  ngOnDestroy() {
    // Cleanup
  }

  // 6. Public methods
  onCardClick() {
    this.cardClick.emit(this.listing.id);
  }

  // 7. Private methods
  private loadData() {
    // ...
  }
}
```

### Signals (Angular 20)

```typescript
// ✅ CORRECT - Use signals for reactive state
export class UserProfileComponent {
  user = signal<User | null>(null);
  isLoading = signal<boolean>(false);
  
  // Computed signals
  fullName = computed(() => {
    const user = this.user();
    return user ? `${user.firstName} ${user.lastName}` : '';
  });

  updateUser(userData: Partial<User>) {
    this.user.update(current => ({ ...current, ...userData }));
  }
}
```

### Services

```typescript
// ✅ CORRECT
@Injectable({
  providedIn: 'root'
})
export class ListingService {
  private apiUrl = `${environment.apiUrl}/listings`;
  private http = inject(HttpClient);

  getAll(): Observable<Listing[]> {
    return this.http.get<Listing[]>(this.apiUrl).pipe(
      catchError(this.handleError)
    );
  }

  getById(id: number): Observable<Listing> {
    return this.http.get<Listing>(`${this.apiUrl}/${id}`).pipe(
      catchError(this.handleError)
    );
  }

  create(listing: CreateListingDto): Observable<Listing> {
    return this.http.post<Listing>(this.apiUrl, listing).pipe(
      catchError(this.handleError)
    );
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    console.error('Error occurred:', error);
    return throwError(() => new Error('Something went wrong'));
  }
}
```

### RxJS

```typescript
// ✅ CORRECT - Use async pipe and unsubscribe
@Component({
  template: `
    <div *ngFor="let listing of listings$ | async">
      {{ listing.title }}
    </div>
  `
})
export class ListingListComponent {
  listings$ = this.listingService.getAll();

  constructor(private listingService: ListingService) {}
}

// ✅ CORRECT - takeUntilDestroyed (Angular 16+)
export class MyComponent implements OnInit {
  private destroyRef = inject(DestroyRef);

  ngOnInit() {
    this.myService.data$
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(data => {
        // ...
      });
  }
}

// ❌ INCORRECT - Memory leak
export class MyComponent implements OnInit {
  ngOnInit() {
    this.myService.data$.subscribe(data => {
      // ❌ Never unsubscribes
    });
  }
}
```

### Templates

```html
<!-- ✅ CORRECT - Use async pipe -->
<div *ngIf="user$ | async as user">
  <h1>{{ user.firstName }} {{ user.lastName }}</h1>
</div>

<!-- ✅ CORRECT - trackBy in *ngFor -->
<div *ngFor="let listing of listings; trackBy: trackByListingId">
  {{ listing.title }}
</div>

<!-- ✅ CORRECT - OnPush with signals -->
<div>{{ user().firstName }}</div>

<!-- ❌ INCORRECT - Calling functions in template -->
<div>{{ getFullName() }}</div> <!-- ❌ Executes on every change detection -->

<!-- ✅ CORRECT - Use computed or pipe -->
<div>{{ fullName() }}</div> <!-- Signal computed -->
```

### Reactive Forms

```typescript
// ✅ CORRECT
export class CreateListingComponent implements OnInit {
  form = new FormGroup({
    title: new FormControl('', [Validators.required, Validators.maxLength(200)]),
    description: new FormControl('', [Validators.required]),
    price: new FormControl<number | null>(null, [Validators.required, Validators.min(0)]),
    category: new FormControl('', [Validators.required])
  });

  onSubmit() {
    if (this.form.valid) {
      const listing = this.form.value as CreateListingDto;
      this.listingService.create(listing).subscribe({
        next: (created) => {
          this.router.navigate(['/listings', created.id]);
        },
        error: (err) => {
          console.error('Error creating listing:', err);
        }
      });
    }
  }

  get title() {
    return this.form.get('title');
  }
}
```

---

## 📝 Comments and Documentation

### Backend

```csharp
// ✅ CORRECT - XML Documentation
/// <summary>
/// Gets a listing by its ID.
/// </summary>
/// <param name="id">Listing ID</param>
/// <returns>The requested listing</returns>
/// <exception cref="NotFoundException">If listing doesn't exist</exception>
public async Task<Listing> GetByIdAsync(int id)
{
    // ...
}

// ✅ CORRECT - Useful comments
// Check if user is the owner of the listing
if (listing.UserId != currentUserId)
{
    throw new ForbiddenException("You don't own this listing");
}

// ❌ INCORRECT - Obvious comments
// Increment by 1
counter++; // ❌ Code already says this
```

### Frontend

```typescript
// ✅ CORRECT - JSDoc
/**
 * Gets all active listings
 * @returns Observable with list of listings
 */
getActiveListings(): Observable<Listing[]> {
  return this.http.get<Listing[]>(`${this.apiUrl}?status=Active`);
}

// ✅ CORRECT - Comments for complex logic
// Calculate remaining time in auction considering timezone
const timeRemaining = this.calculateTimeRemaining(auction.endDate);
```

---

## 🧪 Testing

### Backend

```csharp
// ✅ CORRECT - Naming: MethodName_Scenario_ExpectedResult
[Fact]
public async Task GetUserById_WithValidId_ReturnsUser()
{
    // Arrange
    var userId = 1;

    // Act
    var user = await _userService.GetByIdAsync(userId);

    // Assert
    Assert.NotNull(user);
    Assert.Equal(userId, user.Id);
}

[Fact]
public async Task CreateListing_WithInvalidPrice_ThrowsValidationException()
{
    // Arrange
    var dto = new CreateListingDto { Price = -10 };

    // Act & Assert
    await Assert.ThrowsAsync<ValidationException>(
        () => _listingService.CreateAsync(dto)
    );
}
```

### Frontend

```typescript
// ✅ CORRECT
describe('ListingService', () => {
  it('should fetch all listings', () => {
    const mockListings: Listing[] = [/* ... */];
    
    service.getAll().subscribe(listings => {
      expect(listings).toEqual(mockListings);
    });
    
    const req = httpMock.expectOne(`${apiUrl}/listings`);
    expect(req.request.method).toBe('GET');
    req.flush(mockListings);
  });
});
```

---

## 🎨 Import Organization

### Backend

```csharp
// ✅ CORRECT - Order: System, Microsoft, Third-party, Project
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using MarketPlaceBackend.Models;
using MarketPlaceBackend.Services;
```

### Frontend

```typescript
// ✅ CORRECT - Order: Angular, Third-party, App
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';

import { Observable } from 'rxjs';

import { Listing } from '../../models/listing.model';
import { ListingService } from '../../services/listing.service';
```

---

## 📏 Formatting

### General
- **Indentation**: 4 spaces (C#), 2 spaces (TypeScript/HTML)
- **Maximum lines**: 120 characters
- **Braces**: C# style (new line), TypeScript (same line)

### Use tools
- **Backend**: EditorConfig + StyleCop
- **Frontend**: ESLint + Prettier

---

## ✅ Checklist Before Commit

- [ ] Code properly formatted
- [ ] No linter errors
- [ ] No console.log() or debugging code
- [ ] Descriptive names
- [ ] Useful comments (not obvious)
- [ ] Organized imports
- [ ] Tests pass (if they exist)
- [ ] No commented code (remove it)
