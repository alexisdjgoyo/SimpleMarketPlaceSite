using Microsoft.EntityFrameworkCore;
using MarketPlaceBackend.Models.Entities;

namespace MarketPlaceBackend.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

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
            
            entity.HasIndex(l => l.UserId);
            entity.HasIndex(l => l.Status);
            entity.HasIndex(l => l.ListingType);
            entity.HasIndex(l => l.Category);
            entity.HasIndex(l => l.CreatedAt);
        });
        
        // ListingImage
        modelBuilder.Entity<ListingImage>(entity =>
        {
            entity.HasOne(li => li.Listing)
                  .WithMany(l => l.Images)
                  .HasForeignKey(li => li.ListingId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
        
        // Auction
        modelBuilder.Entity<Auction>(entity =>
        {
            entity.HasOne(a => a.Listing)
                  .WithOne(l => l.Auction)
                  .HasForeignKey<Auction>(a => a.ListingId)
                  .OnDelete(DeleteBehavior.Cascade);
                  
            entity.HasOne(a => a.WinningBid)
                  .WithMany()
                  .HasForeignKey(a => a.WinningBidId)
                  .OnDelete(DeleteBehavior.SetNull);
                  
            entity.Property(a => a.StartingPrice).HasPrecision(10, 2);
            entity.Property(a => a.CurrentPrice).HasPrecision(10, 2);
            entity.Property(a => a.ReservePrice).HasPrecision(10, 2);
            entity.Property(a => a.BidIncrement).HasPrecision(10, 2);
            
            entity.HasIndex(a => a.ListingId).IsUnique();
            entity.HasIndex(a => a.EndDate);
            entity.HasIndex(a => a.Status);
        });
        
        // Bid
        modelBuilder.Entity<Bid>(entity =>
        {
            entity.HasOne(b => b.Auction)
                  .WithMany(a => a.Bids)
                  .HasForeignKey(b => b.AuctionId)
                  .OnDelete(DeleteBehavior.Cascade);
                  
            entity.HasOne(b => b.User)
                  .WithMany(u => u.Bids)
                  .HasForeignKey(b => b.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
                  
            entity.Property(b => b.Amount).HasPrecision(10, 2);
            
            entity.HasIndex(b => b.AuctionId);
            entity.HasIndex(b => b.UserId);
        });
        
        // Conversation
        modelBuilder.Entity<Conversation>(entity =>
        {
            entity.HasOne(c => c.Listing)
                  .WithMany()
                  .HasForeignKey(c => c.ListingId)
                  .OnDelete(DeleteBehavior.Cascade);
                  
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
                  
            entity.HasIndex(c => c.ListingId);
            entity.HasIndex(c => c.BuyerId);
            entity.HasIndex(c => c.SellerId);
        });
        
        // Message
        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasOne(m => m.Conversation)
                  .WithMany(c => c.Messages)
                  .HasForeignKey(m => m.ConversationId)
                  .OnDelete(DeleteBehavior.Cascade);
                  
            entity.HasOne(m => m.Sender)
                  .WithMany()
                  .HasForeignKey(m => m.SenderId)
                  .OnDelete(DeleteBehavior.Restrict);
                  
            entity.HasIndex(m => m.ConversationId);
            entity.HasIndex(m => m.SenderId);
            entity.HasIndex(m => m.SentAt);
        });
    }
}

