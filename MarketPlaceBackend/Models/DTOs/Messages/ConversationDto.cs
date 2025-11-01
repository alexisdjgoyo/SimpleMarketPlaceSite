using MarketPlaceBackend.Models.DTOs.Listings;

namespace MarketPlaceBackend.Models.DTOs.Messages;

public class ConversationDto
{
    public int Id { get; set; }
    public int ListingId { get; set; }
    public ListingSummaryDto Listing { get; set; } = null!;
    public UserSummaryDto OtherUser { get; set; } = null!;
    public MessageDto? LastMessage { get; set; }
    public int UnreadCount { get; set; }
    public DateTime? LastMessageAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ListingSummaryDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? PrimaryImage { get; set; }
}

public class ConversationDetailDto
{
    public int ConversationId { get; set; }
    public int ListingId { get; set; }
    public ListingSummaryDto Listing { get; set; } = null!;
    public UserSummaryDto OtherUser { get; set; } = null!;
    public List<MessageDto> Messages { get; set; } = new();
}

