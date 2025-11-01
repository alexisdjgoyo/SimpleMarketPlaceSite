export interface Message {
  id: number;
  conversationId: number;
  senderId: number;
  content: string;
  sentAt: string;
  isRead: boolean;
  readAt?: string;
}

export interface MessageReceived {
  id: number;
  conversationId: number;
  senderId: number;
  senderUsername: string;
  content: string;
  sentAt: string;
}

export interface Conversation {
  id: number;
  listingId: number;
  listing: ListingSummary;
  otherUser: UserSummary;
  lastMessage?: Message;
  unreadCount: number;
  lastMessageAt?: string;
  createdAt: string;
}

export interface ConversationDetail {
  conversationId: number;
  listingId: number;
  listing: ListingSummary;
  otherUser: UserSummary;
  messages: Message[];
}

export interface ListingSummary {
  id: number;
  title: string;
  primaryImage?: string;
}

export interface UserSummary {
  id: number;
  username: string;
  profileImageUrl?: string;
}

export interface CreateConversationRequest {
  listingId: number;
  message: string;
}

export interface SendMessageRequest {
  content: string;
}

