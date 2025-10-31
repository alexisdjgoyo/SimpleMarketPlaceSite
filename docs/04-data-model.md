# Data Model

## 🗄️ Database Schema

Database: **SQLite** (development) - Migratable to PostgreSQL/SQL Server (production)

## 📊 Entity Diagram

```
┌─────────────┐         ┌──────────────┐         ┌──────────────┐
│    User     │────────<│   Listing    │>────────│   Auction    │
│             │    1:N  │              │   1:1   │              │
└─────────────┘         └──────────────┘         └──────────────┘
      │                        │                         │
      │                        │                         │
      │ 1:N                    │                         │ 1:N
      │                        │                         │
      ▼                        │                         ▼
┌─────────────┐               │                  ┌──────────────┐
│Conversation │               │                  │     Bid      │
│             │               │                  │              │
└─────────────┘               │                  └──────────────┘
      │                        │
      │ 1:N                    │ N:M
      │                        │
      ▼                        ▼
┌─────────────┐         ┌──────────────┐
│   Message   │         │ListingImage  │
│             │         │              │
└─────────────┘         └──────────────┘
```

## 📋 Detailed Entities

### 1. User

Stores system user information.

```sql
CREATE TABLE Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Email VARCHAR(255) NOT NULL UNIQUE,
    Username VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100) NOT NULL,
    PhoneNumber VARCHAR(20) NULL,
    ProfileImageUrl VARCHAR(500) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    LastLoginAt DATETIME NULL,
    IsActive BOOLEAN NOT NULL DEFAULT 1,
    IsEmailVerified BOOLEAN NOT NULL DEFAULT 0
);
```

**C# Model:**
```csharp
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? ProfileImageUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsEmailVerified { get; set; } = false;
    
    // Navigation
    public ICollection<Listing> Listings { get; set; } = new List<Listing>();
    public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
    public ICollection<Bid> Bids { get; set; } = new List<Bid>();
}
```

---

### 2. Listing

Product listings that can be either direct sale or auction.

```sql
CREATE TABLE Listings (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    Title VARCHAR(200) NOT NULL,
    Description TEXT NOT NULL,
    Price DECIMAL(10, 2) NOT NULL,
    Category VARCHAR(50) NOT NULL,
    Condition VARCHAR(20) NOT NULL,
    Location VARCHAR(200) NULL,
    ListingType VARCHAR(20) NOT NULL, -- 'Sale' or 'Auction'
    Status VARCHAR(20) NOT NULL DEFAULT 'Active', -- 'Active', 'Sold', 'Expired', 'Deleted'
    ViewCount INTEGER NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ExpiresAt DATETIME NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);
```

**C# Model:**
```csharp
public class Listing
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Condition { get; set; } = string.Empty; // New, Used, Refurbished
    public string? Location { get; set; }
    public ListingType ListingType { get; set; }
    public ListingStatus Status { get; set; } = ListingStatus.Active;
    public int ViewCount { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAt { get; set; }
    
    // Navigation
    public User User { get; set; } = null!;
    public ICollection<ListingImage> Images { get; set; } = new List<ListingImage>();
    public Auction? Auction { get; set; }
}

public enum ListingType
{
    Sale,
    Auction
}

public enum ListingStatus
{
    Active,
    Sold,
    Expired,
    Deleted
}
```

---

### 3. ListingImage

Images associated with a listing.

```sql
CREATE TABLE ListingImages (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ListingId INTEGER NOT NULL,
    ImageUrl VARCHAR(500) NOT NULL,
    IsPrimary BOOLEAN NOT NULL DEFAULT 0,
    DisplayOrder INTEGER NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (ListingId) REFERENCES Listings(Id) ON DELETE CASCADE
);
```

**C# Model:**
```csharp
public class ListingImage
{
    public int Id { get; set; }
    public int ListingId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsPrimary { get; set; } = false;
    public int DisplayOrder { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation
    public Listing Listing { get; set; } = null!;
}
```

---

### 4. Auction

Auction-specific information.

```sql
CREATE TABLE Auctions (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ListingId INTEGER NOT NULL UNIQUE,
    StartingPrice DECIMAL(10, 2) NOT NULL,
    CurrentPrice DECIMAL(10, 2) NOT NULL,
    ReservePrice DECIMAL(10, 2) NULL,
    BidIncrement DECIMAL(10, 2) NOT NULL DEFAULT 1.00,
    StartDate DATETIME NOT NULL,
    EndDate DATETIME NOT NULL,
    WinningBidId INTEGER NULL,
    BidCount INTEGER NOT NULL DEFAULT 0,
    Status VARCHAR(20) NOT NULL DEFAULT 'Active', -- 'Active', 'Ended', 'Cancelled'
    FOREIGN KEY (ListingId) REFERENCES Listings(Id) ON DELETE CASCADE,
    FOREIGN KEY (WinningBidId) REFERENCES Bids(Id)
);
```

**C# Model:**
```csharp
public class Auction
{
    public int Id { get; set; }
    public int ListingId { get; set; }
    public decimal StartingPrice { get; set; }
    public decimal CurrentPrice { get; set; }
    public decimal? ReservePrice { get; set; }
    public decimal BidIncrement { get; set; } = 1.00m;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int? WinningBidId { get; set; }
    public int BidCount { get; set; } = 0;
    public AuctionStatus Status { get; set; } = AuctionStatus.Active;
    
    // Navigation
    public Listing Listing { get; set; } = null!;
    public ICollection<Bid> Bids { get; set; } = new List<Bid>();
    public Bid? WinningBid { get; set; }
}

public enum AuctionStatus
{
    Active,
    Ended,
    Cancelled
}
```

---

### 5. Bid

Bids placed on auctions.

```sql
CREATE TABLE Bids (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    AuctionId INTEGER NOT NULL,
    UserId INTEGER NOT NULL,
    Amount DECIMAL(10, 2) NOT NULL,
    BidDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IsWinning BOOLEAN NOT NULL DEFAULT 0,
    FOREIGN KEY (AuctionId) REFERENCES Auctions(Id) ON DELETE CASCADE,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);
```

**C# Model:**
```csharp
public class Bid
{
    public int Id { get; set; }
    public int AuctionId { get; set; }
    public int UserId { get; set; }
    public decimal Amount { get; set; }
    public DateTime BidDate { get; set; } = DateTime.UtcNow;
    public bool IsWinning { get; set; } = false;
    
    // Navigation
    public Auction Auction { get; set; } = null!;
    public User User { get; set; } = null!;
}
```

---

### 6. Conversation

Conversations between users about listings.

```sql
CREATE TABLE Conversations (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ListingId INTEGER NOT NULL,
    BuyerId INTEGER NOT NULL,
    SellerId INTEGER NOT NULL,
    LastMessageAt DATETIME NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IsActive BOOLEAN NOT NULL DEFAULT 1,
    FOREIGN KEY (ListingId) REFERENCES Listings(Id) ON DELETE CASCADE,
    FOREIGN KEY (BuyerId) REFERENCES Users(Id),
    FOREIGN KEY (SellerId) REFERENCES Users(Id),
    UNIQUE(ListingId, BuyerId, SellerId)
);
```

**C# Model:**
```csharp
public class Conversation
{
    public int Id { get; set; }
    public int ListingId { get; set; }
    public int BuyerId { get; set; }
    public int SellerId { get; set; }
    public DateTime? LastMessageAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    
    // Navigation
    public Listing Listing { get; set; } = null!;
    public User Buyer { get; set; } = null!;
    public User Seller { get; set; } = null!;
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
```

---

### 7. Message

Messages within conversations.

```sql
CREATE TABLE Messages (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ConversationId INTEGER NOT NULL,
    SenderId INTEGER NOT NULL,
    Content TEXT NOT NULL,
    SentAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IsRead BOOLEAN NOT NULL DEFAULT 0,
    ReadAt DATETIME NULL,
    FOREIGN KEY (ConversationId) REFERENCES Conversations(Id) ON DELETE CASCADE,
    FOREIGN KEY (SenderId) REFERENCES Users(Id)
);
```

**C# Model:**
```csharp
public class Message
{
    public int Id { get; set; }
    public int ConversationId { get; set; }
    public int SenderId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; } = false;
    public DateTime? ReadAt { get; set; }
    
    // Navigation
    public Conversation Conversation { get; set; } = null!;
    public User Sender { get; set; } = null!;
}
```

---

## 🔍 Recommended Indexes

To optimize frequent query performance:

```sql
-- Users
CREATE INDEX IX_Users_Email ON Users(Email);
CREATE INDEX IX_Users_Username ON Users(Username);

-- Listings
CREATE INDEX IX_Listings_UserId ON Listings(UserId);
CREATE INDEX IX_Listings_Status ON Listings(Status);
CREATE INDEX IX_Listings_ListingType ON Listings(ListingType);
CREATE INDEX IX_Listings_Category ON Listings(Category);
CREATE INDEX IX_Listings_CreatedAt ON Listings(CreatedAt DESC);

-- Auctions
CREATE INDEX IX_Auctions_ListingId ON Auctions(ListingId);
CREATE INDEX IX_Auctions_EndDate ON Auctions(EndDate);
CREATE INDEX IX_Auctions_Status ON Auctions(Status);

-- Bids
CREATE INDEX IX_Bids_AuctionId ON Bids(AuctionId);
CREATE INDEX IX_Bids_UserId ON Bids(UserId);

-- Conversations
CREATE INDEX IX_Conversations_ListingId ON Conversations(ListingId);
CREATE INDEX IX_Conversations_BuyerId ON Conversations(BuyerId);
CREATE INDEX IX_Conversations_SellerId ON Conversations(SellerId);

-- Messages
CREATE INDEX IX_Messages_ConversationId ON Messages(ConversationId);
CREATE INDEX IX_Messages_SenderId ON Messages(SenderId);
CREATE INDEX IX_Messages_SentAt ON Messages(SentAt DESC);
```

---

## 🎯 Product Categories

```csharp
public static class ProductCategories
{
    public const string Electronics = "Electronics";
    public const string Clothing = "Clothing";
    public const string Home = "Home";
    public const string Sports = "Sports";
    public const string Books = "Books";
    public const string Toys = "Toys";
    public const string Automotive = "Automotive";
    public const string Other = "Other";
    
    public static List<string> GetAll() => new()
    {
        Electronics, Clothing, Home, Sports, Books, Toys, Automotive, Other
    };
}
```

---

## 📐 Entity Framework Core Configuration

```csharp
public class ApplicationDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Listing> Listings { get; set; }
    public DbSet<ListingImage> ListingImages { get; set; }
    public DbSet<Auction> Auctions { get; set; }
    public DbSet<Bid> Bids { get; set; }
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<Message> Messages { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Username).IsUnique();
            entity.Property(e => e.Email).HasMaxLength(255).IsRequired();
            entity.Property(e => e.Username).HasMaxLength(100).IsRequired();
        });
        
        // Listing
        modelBuilder.Entity<Listing>(entity =>
        {
            entity.HasOne(l => l.User)
                  .WithMany(u => u.Listings)
                  .HasForeignKey(l => l.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
                  
            entity.Property(l => l.Price).HasPrecision(10, 2);
        });
        
        // Auction
        modelBuilder.Entity<Auction>(entity =>
        {
            entity.HasOne(a => a.Listing)
                  .WithOne(l => l.Auction)
                  .HasForeignKey<Auction>(a => a.ListingId);
                  
            entity.Property(a => a.StartingPrice).HasPrecision(10, 2);
            entity.Property(a => a.CurrentPrice).HasPrecision(10, 2);
        });
        
        // Conversation
        modelBuilder.Entity<Conversation>(entity =>
        {
            entity.HasOne(c => c.Buyer)
                  .WithMany()
                  .HasForeignKey(c => c.BuyerId)
                  .OnDelete(DeleteBehavior.Restrict);
                  
            entity.HasOne(c => c.Seller)
                  .WithMany(u => u.Conversations)
                  .HasForeignKey(c => c.SellerId)
                  .OnDelete(DeleteBehavior.Restrict);
                  
            entity.HasIndex(c => new { c.ListingId, c.BuyerId, c.SellerId })
                  .IsUnique();
        });
    }
}
```

---

## 🔐 Sample Data (Seed Data)

```csharp
public static class DbInitializer
{
    public static void Initialize(ApplicationDbContext context)
    {
        // Create test user
        var user = new User
        {
            Email = "demo@marketplace.com",
            Username = "demo_user",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Demo123!"),
            FirstName = "Demo",
            LastName = "User",
            IsEmailVerified = true
        };
        
        context.Users.Add(user);
        context.SaveChanges();
    }
}
```
