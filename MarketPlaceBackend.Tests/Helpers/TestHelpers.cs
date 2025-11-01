using AutoMapper;
using Bogus;
using MarketPlaceBackend.Models.Entities;
using MarketPlaceBackend.Models;
using MarketPlaceBackend.Repositories.Interfaces;
using Moq;

namespace MarketPlaceBackend.Tests.Helpers;

public static class TestHelpers
{
    private static readonly Faker Faker = new();

    public static User CreateTestUser(int? id = null)
    {
        return new User
        {
            Id = id ?? Faker.Random.Int(1, 1000),
            Username = Faker.Internet.UserName(),
            Email = Faker.Internet.Email(),
            FirstName = Faker.Person.FirstName,
            LastName = Faker.Person.LastName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("TestPassword123!"),
            CreatedAt = Faker.Date.Past()
        };
    }

    public static Listing CreateTestListing(int? id = null, int? userId = null)
    {
        return new Listing
        {
            Id = id ?? Faker.Random.Int(1, 1000),
            Title = Faker.Commerce.ProductName(),
            Description = Faker.Lorem.Paragraph(),
            Price = Faker.Random.Decimal(10, 10000),
            Category = Faker.PickRandom(ProductCategories.GetAll()),
            Condition = Faker.PickRandom(new[] { "Nuevo", "Usado", "Reacondicionado" }),
            Location = Faker.Address.City(),
            UserId = userId ?? Faker.Random.Int(1, 100),
            ListingType = ListingType.Sale,
            Status = ListingStatus.Active,
            CreatedAt = DateTime.UtcNow.AddDays(-Faker.Random.Int(1, 30)),
            Images = new List<ListingImage>()
        };
    }

    public static Conversation CreateTestConversation(int? id = null, int? buyerId = null, int? sellerId = null, int? listingId = null)
    {
        var buyer = CreateTestUser(buyerId);
        var seller = CreateTestUser(sellerId ?? Faker.Random.Int(101, 200));
        var listing = CreateTestListing(listingId);
        listing.UserId = seller.Id;

        return new Conversation
        {
            Id = id ?? Faker.Random.Int(1, 1000),
            BuyerId = buyer.Id,
            SellerId = seller.Id,
            ListingId = listing.Id,
            Buyer = buyer,
            Seller = seller,
            Listing = listing,
            IsActive = true,
            CreatedAt = DateTime.UtcNow.AddDays(-Faker.Random.Int(1, 10)),
            Messages = new List<Message>()
        };
    }

    public static Message CreateTestMessage(int? id = null, int? conversationId = null, int? senderId = null)
    {
        return new Message
        {
            Id = id ?? Faker.Random.Int(1, 1000),
            ConversationId = conversationId ?? Faker.Random.Int(1, 100),
            SenderId = senderId ?? Faker.Random.Int(1, 100),
            Content = Faker.Lorem.Sentence(),
            SentAt = DateTime.UtcNow.AddMinutes(-Faker.Random.Int(1, 60)),
            IsRead = false
        };
    }

    public static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MarketPlaceBackend.Helpers.MappingProfiles>();
        });
        return config.CreateMapper();
    }

    public static Mock<T> CreateRepositoryMock<T>() where T : class
    {
        return new Mock<T>();
    }
}

