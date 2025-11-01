using Microsoft.EntityFrameworkCore;
using MarketPlaceBackend.Helpers;
using MarketPlaceBackend.Models.Entities;
using MarketPlaceBackend.Models;

namespace MarketPlaceBackend.Data;

public static class DbInitializer
{
    public static async Task Initialize(ApplicationDbContext context)
    {
        // Verificar si ya hay datos
        var userCount = await context.Users.CountAsync();
        var listingCount = await context.Listings.CountAsync();
        
        Console.WriteLine($"Database check - Users: {userCount}, Listings: {listingCount}");
        
        if (userCount > 0)
        {
            Console.WriteLine("Database already has data. Skipping seed.");
            return; // Database has been seeded
        }
        
        Console.WriteLine("Starting database seed...");

        // Crear usuarios de prueba
        var users = new List<User>
        {
            new User
            {
                Email = "juan.perez@example.com",
                Username = "juan_perez",
                PasswordHash = PasswordHelper.HashPassword("Password123!"),
                FirstName = "Juan",
                LastName = "Pérez",
                PhoneNumber = "+1234567890",
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-30),
                IsActive = true,
                IsEmailVerified = true
            },
            new User
            {
                Email = "maria.garcia@example.com",
                Username = "maria_garcia",
                PasswordHash = PasswordHelper.HashPassword("Password123!"),
                FirstName = "María",
                LastName = "García",
                PhoneNumber = "+1234567891",
                CreatedAt = DateTime.UtcNow.AddDays(-25),
                UpdatedAt = DateTime.UtcNow.AddDays(-25),
                IsActive = true,
                IsEmailVerified = true
            },
            new User
            {
                Email = "carlos.rodriguez@example.com",
                Username = "carlos_rod",
                PasswordHash = PasswordHelper.HashPassword("Password123!"),
                FirstName = "Carlos",
                LastName = "Rodríguez",
                PhoneNumber = "+1234567892",
                CreatedAt = DateTime.UtcNow.AddDays(-20),
                UpdatedAt = DateTime.UtcNow.AddDays(-20),
                IsActive = true,
                IsEmailVerified = true
            },
            new User
            {
                Email = "ana.lopez@example.com",
                Username = "ana_lopez",
                PasswordHash = PasswordHelper.HashPassword("Password123!"),
                FirstName = "Ana",
                LastName = "López",
                PhoneNumber = "+1234567893",
                CreatedAt = DateTime.UtcNow.AddDays(-15),
                UpdatedAt = DateTime.UtcNow.AddDays(-15),
                IsActive = true,
                IsEmailVerified = true
            },
            new User
            {
                Email = "pedro.martinez@example.com",
                Username = "pedro_mart",
                PasswordHash = PasswordHelper.HashPassword("Password123!"),
                FirstName = "Pedro",
                LastName = "Martínez",
                PhoneNumber = "+1234567894",
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow.AddDays(-10),
                IsActive = true,
                IsEmailVerified = true
            }
        };

        await context.Users.AddRangeAsync(users);
        await context.SaveChangesAsync();

        // Obtener los IDs de los usuarios después de guardarlos
        var juan = users[0];
        var maria = users[1];
        var carlos = users[2];
        var ana = users[3];
        var pedro = users[4];

        // Crear listings de venta directa
        var saleListings = new List<Listing>
        {
            new Listing
            {
                UserId = juan.Id,
                Title = "iPhone 13 Pro Max 256GB - Excelente Estado",
                Description = "iPhone 13 Pro Max en perfecto estado, con caja original y cargador. Sin rayones, siempre con protector de pantalla y funda. 100% funcional.",
                Price = 850.00m,
                Category = ProductCategories.Electronics,
                Condition = "Used",
                Location = "Madrid, España",
                ListingType = ListingType.Sale,
                Status = ListingStatus.Active,
                ViewCount = 45,
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddDays(-5)
            },
            new Listing
            {
                UserId = maria.Id,
                Title = "Bicicleta de Montaña Trek 29 pulgadas",
                Description = "Bicicleta de montaña Trek en muy buen estado. Solo uso recreativo los fines de semana. Cambios Shimano funcionando perfectamente. Incluye casco y candado.",
                Price = 450.00m,
                Category = ProductCategories.Sports,
                Condition = "Used",
                Location = "Barcelona, España",
                ListingType = ListingType.Sale,
                Status = ListingStatus.Active,
                ViewCount = 32,
                CreatedAt = DateTime.UtcNow.AddDays(-4),
                UpdatedAt = DateTime.UtcNow.AddDays(-4)
            },
            new Listing
            {
                UserId = carlos.Id,
                Title = "Sofá 3 plazas color gris - Casi nuevo",
                Description = "Sofá de tres plazas en excelente estado. Comprado hace 6 meses, prácticamente sin usar. Ideal para salón o estudio.",
                Price = 320.00m,
                Category = ProductCategories.Home,
                Condition = "Used",
                Location = "Valencia, España",
                ListingType = ListingType.Sale,
                Status = ListingStatus.Active,
                ViewCount = 28,
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                UpdatedAt = DateTime.UtcNow.AddDays(-3)
            },
            new Listing
            {
                UserId = ana.Id,
                Title = "Colección de Libros de Harry Potter - Completa",
                Description = "Colección completa de Harry Potter en español, edición original. Todos los 7 libros en perfecto estado. Ideal para coleccionistas.",
                Price = 120.00m,
                Category = ProductCategories.Books,
                Condition = "Used",
                Location = "Sevilla, España",
                ListingType = ListingType.Sale,
                Status = ListingStatus.Active,
                ViewCount = 18,
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow.AddDays(-2)
            },
            new Listing
            {
                UserId = pedro.Id,
                Title = "Nintendo Switch OLED - Nueva en caja",
                Description = "Nintendo Switch OLED modelo 2021, nueva sin abrir. Regalo que no necesito. Incluye garantía de tienda.",
                Price = 300.00m,
                Category = ProductCategories.Electronics,
                Condition = "New",
                Location = "Bilbao, España",
                ListingType = ListingType.Sale,
                Status = ListingStatus.Active,
                ViewCount = 67,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            },
            new Listing
            {
                UserId = juan.Id,
                Title = "Guitarra Acústica Yamaha F310",
                Description = "Guitarra acústica Yamaha en buen estado. Ideal para principiantes o como segunda guitarra. Incluye estuche rígido.",
                Price = 150.00m,
                Category = ProductCategories.Other,
                Condition = "Used",
                Location = "Madrid, España",
                ListingType = ListingType.Sale,
                Status = ListingStatus.Active,
                ViewCount = 21,
                CreatedAt = DateTime.UtcNow.AddDays(-6),
                UpdatedAt = DateTime.UtcNow.AddDays(-6)
            }
        };

        await context.Listings.AddRangeAsync(saleListings);
        await context.SaveChangesAsync();

        // Crear listings de subasta
        var auctionListings = new List<Listing>
        {
            new Listing
            {
                UserId = maria.Id,
                Title = "Vintage Rolex Submariner 1965",
                Description = "Reloj Rolex Submariner vintage del año 1965. Funcionando perfectamente, mantenimiento reciente. Pieza de colección auténtica con certificado.",
                Price = 0, // Se establecerá en el Auction
                Category = ProductCategories.Other,
                Condition = "Used",
                Location = "Barcelona, España",
                ListingType = ListingType.Auction,
                Status = ListingStatus.Active,
                ViewCount = 124,
                CreatedAt = DateTime.UtcNow.AddDays(-7),
                UpdatedAt = DateTime.UtcNow.AddDays(-7),
                ExpiresAt = DateTime.UtcNow.AddDays(3)
            },
            new Listing
            {
                UserId = carlos.Id,
                Title = "Tesla Model 3 - 2019 - 45000 km",
                Description = "Tesla Model 3 del año 2019 con 45,000 km. Excelente estado, siempre en garaje. Todas las revisiones al día. Color rojo.",
                Price = 0,
                Category = ProductCategories.Automotive,
                Condition = "Used",
                Location = "Valencia, España",
                ListingType = ListingType.Auction,
                Status = ListingStatus.Active,
                ViewCount = 89,
                CreatedAt = DateTime.UtcNow.AddDays(-6),
                UpdatedAt = DateTime.UtcNow.AddDays(-6),
                ExpiresAt = DateTime.UtcNow.AddDays(5)
            },
            new Listing
            {
                UserId = ana.Id,
                Title = "Cámara Canon EOS R5 - Kit Profesional",
                Description = "Cámara Canon EOS R5 con objetivo 24-70mm f/2.8. Equipo profesional en perfecto estado. Incluye baterías adicionales y tarjetas de memoria.",
                Price = 0,
                Category = ProductCategories.Electronics,
                Condition = "Used",
                Location = "Sevilla, España",
                ListingType = ListingType.Auction,
                Status = ListingStatus.Active,
                ViewCount = 56,
                CreatedAt = DateTime.UtcNow.AddDays(-4),
                UpdatedAt = DateTime.UtcNow.AddDays(-4),
                ExpiresAt = DateTime.UtcNow.AddDays(2)
            }
        };

        await context.Listings.AddRangeAsync(auctionListings);
        await context.SaveChangesAsync();

        // Crear auctions para los listings de subasta
        var auctions = new List<Auction>
        {
            new Auction
            {
                ListingId = auctionListings[0].Id,
                StartingPrice = 5000.00m,
                CurrentPrice = 5500.00m,
                ReservePrice = 8000.00m,
                BidIncrement = 100.00m,
                StartDate = DateTime.UtcNow.AddDays(-7),
                EndDate = DateTime.UtcNow.AddDays(3),
                Status = AuctionStatus.Active,
                BidCount = 3
            },
            new Auction
            {
                ListingId = auctionListings[1].Id,
                StartingPrice = 28000.00m,
                CurrentPrice = 29500.00m,
                ReservePrice = 32000.00m,
                BidIncrement = 500.00m,
                StartDate = DateTime.UtcNow.AddDays(-6),
                EndDate = DateTime.UtcNow.AddDays(5),
                Status = AuctionStatus.Active,
                BidCount = 5
            },
            new Auction
            {
                ListingId = auctionListings[2].Id,
                StartingPrice = 3500.00m,
                CurrentPrice = 3800.00m,
                ReservePrice = 4200.00m,
                BidIncrement = 50.00m,
                StartDate = DateTime.UtcNow.AddDays(-4),
                EndDate = DateTime.UtcNow.AddDays(2),
                Status = AuctionStatus.Active,
                BidCount = 4
            }
        };

        await context.Auctions.AddRangeAsync(auctions);
        await context.SaveChangesAsync();

        // Crear algunas ofertas (bids) de ejemplo
        var bids = new List<Bid>
        {
            new Bid
            {
                AuctionId = auctions[0].Id,
                UserId = juan.Id,
                Amount = 5200.00m,
                BidDate = DateTime.UtcNow.AddDays(-6),
                IsWinning = false
            },
            new Bid
            {
                AuctionId = auctions[0].Id,
                UserId = carlos.Id,
                Amount = 5400.00m,
                BidDate = DateTime.UtcNow.AddDays(-5),
                IsWinning = false
            },
            new Bid
            {
                AuctionId = auctions[0].Id,
                UserId = pedro.Id,
                Amount = 5500.00m,
                BidDate = DateTime.UtcNow.AddDays(-4),
                IsWinning = true
            },
            new Bid
            {
                AuctionId = auctions[1].Id,
                UserId = juan.Id,
                Amount = 28500.00m,
                BidDate = DateTime.UtcNow.AddDays(-5),
                IsWinning = false
            },
            new Bid
            {
                AuctionId = auctions[1].Id,
                UserId = maria.Id,
                Amount = 29000.00m,
                BidDate = DateTime.UtcNow.AddDays(-4),
                IsWinning = false
            },
            new Bid
            {
                AuctionId = auctions[1].Id,
                UserId = pedro.Id,
                Amount = 29500.00m,
                BidDate = DateTime.UtcNow.AddDays(-3),
                IsWinning = true
            }
        };

        await context.Bids.AddRangeAsync(bids);
        await context.SaveChangesAsync();

        // Crear algunas imágenes de ejemplo para los listings
        var listingImages = new List<ListingImage>
        {
            // iPhone
            new ListingImage
            {
                ListingId = saleListings[0].Id,
                ImageUrl = "https://dummyimage.com/600x400/fff/aaa&text=iPhone+13+Pro+Max",
                IsPrimary = true,
                DisplayOrder = 0,
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            },
            // Bicicleta
            new ListingImage
            {
                ListingId = saleListings[1].Id,
                ImageUrl = "https://dummyimage.com/600x400/fff/aaa&text=Bicicleta+Trek",
                IsPrimary = true,
                DisplayOrder = 0,
                CreatedAt = DateTime.UtcNow.AddDays(-4)
            },
            // Sofá
            new ListingImage
            {
                ListingId = saleListings[2].Id,
                ImageUrl = "https://dummyimage.com/600x400/fff/aaa&text=Sofa+Gris",
                IsPrimary = true,
                DisplayOrder = 0,
                CreatedAt = DateTime.UtcNow.AddDays(-3)
            },
            // Libros
            new ListingImage
            {
                ListingId = saleListings[3].Id,
                ImageUrl = "https://dummyimage.com/600x400/fff/aaa&text=Harry+Potter+Collection",
                IsPrimary = true,
                DisplayOrder = 0,
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            },
            // Nintendo Switch
            new ListingImage
            {
                ListingId = saleListings[4].Id,
                ImageUrl = "https://dummyimage.com/600x400/fff/aaa&text=Nintendo+Switch+OLED",
                IsPrimary = true,
                DisplayOrder = 0,
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            },
            // Rolex
            new ListingImage
            {
                ListingId = auctionListings[0].Id,
                ImageUrl = "https://dummyimage.com/600x400/fff/aaa&text=Rolex+Submariner+Vintage",
                IsPrimary = true,
                DisplayOrder = 0,
                CreatedAt = DateTime.UtcNow.AddDays(-7)
            },
            // Tesla
            new ListingImage
            {
                ListingId = auctionListings[1].Id,
                ImageUrl = "https://dummyimage.com/600x400/fff/aaa&text=Tesla+Model+3",
                IsPrimary = true,
                DisplayOrder = 0,
                CreatedAt = DateTime.UtcNow.AddDays(-6)
            },
            // Canon
            new ListingImage
            {
                ListingId = auctionListings[2].Id,
                ImageUrl = "https://dummyimage.com/600x400/fff/aaa&text=Canon+EOS+R5",
                IsPrimary = true,
                DisplayOrder = 0,
                CreatedAt = DateTime.UtcNow.AddDays(-4)
            }
        };

        await context.ListingImages.AddRangeAsync(listingImages);
        await context.SaveChangesAsync();
        
        Console.WriteLine($"Database seeded successfully!");
        Console.WriteLine($"  - Users: {await context.Users.CountAsync()}");
        Console.WriteLine($"  - Listings: {await context.Listings.CountAsync()}");
        Console.WriteLine($"  - Auctions: {await context.Auctions.CountAsync()}");
        Console.WriteLine($"  - Bids: {await context.Bids.CountAsync()}");
        Console.WriteLine($"  - Images: {await context.ListingImages.CountAsync()}");
    }
}

