namespace MarketPlaceBackend.Models;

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

