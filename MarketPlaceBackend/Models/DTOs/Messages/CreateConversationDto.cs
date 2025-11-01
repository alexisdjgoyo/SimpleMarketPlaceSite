namespace MarketPlaceBackend.Models.DTOs.Messages;

public class CreateConversationDto
{
    public int ListingId { get; set; }
    public string Message { get; set; } = string.Empty;
}

