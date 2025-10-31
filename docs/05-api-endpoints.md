# API Endpoints

## 🌐 Base URL

```
Development: http://localhost:5000/api
Production: https://api.marketplace.com/api
```

## 🔐 Authentication

Most endpoints require authentication via JWT Bearer Token.

**Required header:**
```
Authorization: Bearer <token>
```

## 📋 Endpoints

---

## 🔑 Auth (Authentication)

### POST /auth/register
Register a new user.

**Request Body:**
```json
{
  "email": "user@example.com",
  "username": "user123",
  "password": "Password123!",
  "confirmPassword": "Password123!",
  "firstName": "John",
  "lastName": "Doe",
  "phoneNumber": "+1234567890"
}
```

**Response (201 Created):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "user": {
    "id": 1,
    "email": "user@example.com",
    "username": "user123",
    "firstName": "John",
    "lastName": "Doe",
    "profileImageUrl": null
  }
}
```

---

### POST /auth/login
Login user.

**Request Body:**
```json
{
  "email": "user@example.com",
  "password": "Password123!"
}
```

**Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "user": {
    "id": 1,
    "email": "user@example.com",
    "username": "user123",
    "firstName": "John",
    "lastName": "Doe",
    "profileImageUrl": null
  }
}
```

---

### POST /auth/refresh
Refresh token (future).

---

## 👤 Users

### GET /users/profile
Get authenticated user's profile.

**Headers:** `Authorization: Bearer <token>`

**Response (200 OK):**
```json
{
  "id": 1,
  "email": "user@example.com",
  "username": "user123",
  "firstName": "John",
  "lastName": "Doe",
  "phoneNumber": "+1234567890",
  "profileImageUrl": null,
  "createdAt": "2025-01-15T10:30:00Z"
}
```

---

### PUT /users/profile
Update user's profile.

**Headers:** `Authorization: Bearer <token>`

**Request Body:**
```json
{
  "firstName": "John",
  "lastName": "Doe Smith",
  "phoneNumber": "+1234567890",
  "profileImageUrl": "https://..."
}
```

**Response (200 OK):**
```json
{
  "id": 1,
  "email": "user@example.com",
  "username": "user123",
  "firstName": "John",
  "lastName": "Doe Smith",
  "phoneNumber": "+1234567890",
  "profileImageUrl": "https://...",
  "updatedAt": "2025-01-15T11:00:00Z"
}
```

---

### GET /users/{id}
Get user's public profile.

**Response (200 OK):**
```json
{
  "id": 2,
  "username": "seller_pro",
  "firstName": "Mary",
  "lastName": "Smith",
  "profileImageUrl": "https://...",
  "memberSince": "2024-06-10T08:00:00Z",
  "activeListingsCount": 5
}
```

---

## 📦 Listings

### GET /listings
Get list of listings.

**Query Parameters:**
- `page` (int, default: 1)
- `pageSize` (int, default: 20)
- `category` (string, optional)
- `listingType` (string: "Sale" or "Auction", optional)
- `minPrice` (decimal, optional)
- `maxPrice` (decimal, optional)
- `search` (string, optional)
- `sortBy` (string: "createdAt", "price", "views", default: "createdAt")
- `sortOrder` (string: "asc" or "desc", default: "desc")

**Example:** `/listings?category=Electronics&minPrice=100&maxPrice=500`

**Response (200 OK):**
```json
{
  "data": [
    {
      "id": 1,
      "title": "iPhone 13 Pro",
      "description": "In perfect condition...",
      "price": 699.99,
      "category": "Electronics",
      "condition": "Used",
      "location": "New York",
      "listingType": "Sale",
      "status": "Active",
      "viewCount": 45,
      "images": [
        {
          "id": 1,
          "imageUrl": "https://...",
          "isPrimary": true
        }
      ],
      "user": {
        "id": 2,
        "username": "seller_pro",
        "profileImageUrl": null
      },
      "createdAt": "2025-01-15T09:00:00Z"
    }
  ],
  "pagination": {
    "currentPage": 1,
    "pageSize": 20,
    "totalPages": 5,
    "totalCount": 98
  }
}
```

---

### GET /listings/{id}
Get listing details.

**Response (200 OK):**
```json
{
  "id": 1,
  "title": "iPhone 13 Pro",
  "description": "In perfect condition, includes original box and accessories...",
  "price": 699.99,
  "category": "Electronics",
  "condition": "Used",
  "location": "New York",
  "listingType": "Sale",
  "status": "Active",
  "viewCount": 46,
  "images": [
    {
      "id": 1,
      "imageUrl": "https://...",
      "isPrimary": true,
      "displayOrder": 0
    },
    {
      "id": 2,
      "imageUrl": "https://...",
      "isPrimary": false,
      "displayOrder": 1
    }
  ],
  "user": {
    "id": 2,
    "username": "seller_pro",
    "firstName": "Mary",
    "profileImageUrl": null
  },
  "createdAt": "2025-01-15T09:00:00Z",
  "updatedAt": "2025-01-15T09:00:00Z"
}
```

---

### POST /listings
Create a new listing.

**Headers:** `Authorization: Bearer <token>`

**Request Body:**
```json
{
  "title": "MacBook Pro 2023",
  "description": "Laptop in excellent condition...",
  "price": 1499.99,
  "category": "Electronics",
  "condition": "Used",
  "location": "Los Angeles",
  "listingType": "Sale",
  "images": [
    {
      "imageUrl": "https://...",
      "isPrimary": true,
      "displayOrder": 0
    }
  ]
}
```

**Response (201 Created):**
```json
{
  "id": 10,
  "title": "MacBook Pro 2023",
  "description": "Laptop in excellent condition...",
  "price": 1499.99,
  "category": "Electronics",
  "condition": "Used",
  "location": "Los Angeles",
  "listingType": "Sale",
  "status": "Active",
  "viewCount": 0,
  "userId": 1,
  "createdAt": "2025-01-16T10:00:00Z"
}
```

---

### PUT /listings/{id}
Update own listing.

**Headers:** `Authorization: Bearer <token>`

**Request Body:**
```json
{
  "title": "MacBook Pro 2023 - REDUCED",
  "description": "Laptop in excellent condition...",
  "price": 1399.99,
  "category": "Electronics",
  "condition": "Used",
  "location": "Los Angeles"
}
```

**Response (200 OK):** Updated listing

---

### DELETE /listings/{id}
Delete own listing.

**Headers:** `Authorization: Bearer <token>`

**Response (204 No Content)**

---

### GET /listings/my
Get authenticated user's listings.

**Headers:** `Authorization: Bearer <token>`

**Query Parameters:**
- `status` (string: "Active", "Sold", "Expired", optional)

**Response (200 OK):** List of listings

---

## 🏷️ Auctions

### GET /auctions
Get list of active auctions.

**Query Parameters:**
- `page` (int, default: 1)
- `pageSize` (int, default: 20)
- `status` (string: "Active", "Ended", default: "Active")
- `category` (string, optional)

**Response (200 OK):**
```json
{
  "data": [
    {
      "id": 1,
      "listingId": 5,
      "listing": {
        "id": 5,
        "title": "Vintage Camera",
        "images": [...]
      },
      "startingPrice": 50.00,
      "currentPrice": 125.00,
      "reservePrice": null,
      "bidIncrement": 5.00,
      "startDate": "2025-01-15T00:00:00Z",
      "endDate": "2025-01-20T23:59:59Z",
      "bidCount": 8,
      "status": "Active",
      "timeRemaining": "3d 14h 23m"
    }
  ],
  "pagination": {...}
}
```

---

### GET /auctions/{id}
Get auction details.

**Response (200 OK):**
```json
{
  "id": 1,
  "listingId": 5,
  "listing": {
    "id": 5,
    "title": "Vintage Camera",
    "description": "...",
    "category": "Electronics",
    "images": [...],
    "user": {...}
  },
  "startingPrice": 50.00,
  "currentPrice": 125.00,
  "reservePrice": null,
  "bidIncrement": 5.00,
  "startDate": "2025-01-15T00:00:00Z",
  "endDate": "2025-01-20T23:59:59Z",
  "bidCount": 8,
  "status": "Active",
  "recentBids": [
    {
      "id": 15,
      "userId": 3,
      "username": "buyer_123",
      "amount": 125.00,
      "bidDate": "2025-01-16T14:30:00Z",
      "isWinning": true
    }
  ]
}
```

---

### POST /auctions
Create a new auction (creates listing + auction).

**Headers:** `Authorization: Bearer <token>`

**Request Body:**
```json
{
  "listing": {
    "title": "Antique Watch",
    "description": "...",
    "category": "Collectibles",
    "condition": "Used",
    "location": "Chicago",
    "images": [...]
  },
  "startingPrice": 100.00,
  "reservePrice": 500.00,
  "bidIncrement": 10.00,
  "durationDays": 7
}
```

**Response (201 Created):** Auction created

---

### POST /auctions/{id}/bids
Place a bid.

**Headers:** `Authorization: Bearer <token>`

**Request Body:**
```json
{
  "amount": 135.00
}
```

**Response (201 Created):**
```json
{
  "id": 16,
  "auctionId": 1,
  "userId": 1,
  "amount": 135.00,
  "bidDate": "2025-01-16T15:00:00Z",
  "isWinning": true
}
```

**Possible errors:**
- 400: Amount below current + increment
- 400: Auction ended
- 403: Cannot bid on your own auction

---

### GET /auctions/{id}/bids
Get auction bid history.

**Response (200 OK):**
```json
{
  "data": [
    {
      "id": 16,
      "userId": 1,
      "username": "user123",
      "amount": 135.00,
      "bidDate": "2025-01-16T15:00:00Z",
      "isWinning": true
    },
    {
      "id": 15,
      "userId": 3,
      "username": "buyer_123",
      "amount": 125.00,
      "bidDate": "2025-01-16T14:30:00Z",
      "isWinning": false
    }
  ]
}
```

---

## 💬 Messages

### GET /messages/conversations
Get user's conversations list.

**Headers:** `Authorization: Bearer <token>`

**Response (200 OK):**
```json
{
  "data": [
    {
      "id": 1,
      "listingId": 1,
      "listing": {
        "id": 1,
        "title": "iPhone 13 Pro",
        "primaryImage": "https://..."
      },
      "otherUser": {
        "id": 2,
        "username": "seller_pro",
        "profileImageUrl": null
      },
      "lastMessage": {
        "id": 45,
        "senderId": 2,
        "content": "Are you still interested?",
        "sentAt": "2025-01-16T12:00:00Z",
        "isRead": false
      },
      "unreadCount": 2,
      "lastMessageAt": "2025-01-16T12:00:00Z"
    }
  ]
}
```

---

### GET /messages/conversations/{id}
Get conversation messages.

**Headers:** `Authorization: Bearer <token>`

**Response (200 OK):**
```json
{
  "conversationId": 1,
  "listingId": 1,
  "listing": {
    "id": 1,
    "title": "iPhone 13 Pro"
  },
  "otherUser": {
    "id": 2,
    "username": "seller_pro"
  },
  "messages": [
    {
      "id": 43,
      "senderId": 1,
      "content": "Hi, is this available?",
      "sentAt": "2025-01-16T10:00:00Z",
      "isRead": true,
      "readAt": "2025-01-16T10:05:00Z"
    },
    {
      "id": 44,
      "senderId": 2,
      "content": "Yes, still available",
      "sentAt": "2025-01-16T10:10:00Z",
      "isRead": true,
      "readAt": "2025-01-16T10:15:00Z"
    }
  ]
}
```

---

### POST /messages/conversations
Create a new conversation or send first message.

**Headers:** `Authorization: Bearer <token>`

**Request Body:**
```json
{
  "listingId": 1,
  "message": "Hi, I'm interested in this product"
}
```

**Response (201 Created):**
```json
{
  "conversationId": 2,
  "message": {
    "id": 50,
    "senderId": 1,
    "content": "Hi, I'm interested in this product",
    "sentAt": "2025-01-16T15:30:00Z"
  }
}
```

---

### POST /messages/conversations/{id}/messages
Send a message in an existing conversation.

**Headers:** `Authorization: Bearer <token>`

**Request Body:**
```json
{
  "content": "Can you send me more photos?"
}
```

**Response (201 Created):**
```json
{
  "id": 51,
  "conversationId": 1,
  "senderId": 1,
  "content": "Can you send me more photos?",
  "sentAt": "2025-01-16T15:35:00Z",
  "isRead": false
}
```

---

### PUT /messages/{id}/read
Mark a message as read.

**Headers:** `Authorization: Bearer <token>`

**Response (200 OK)**

---

## 📤 Files

### POST /files/upload
Upload an image.

**Headers:** 
- `Authorization: Bearer <token>`
- `Content-Type: multipart/form-data`

**Request Body:**
```
file: [binary image data]
```

**Response (200 OK):**
```json
{
  "url": "https://storage.marketplace.com/images/abc123.jpg",
  "fileName": "abc123.jpg",
  "fileSize": 245678,
  "contentType": "image/jpeg"
}
```

---

## 📊 HTTP Status Codes

| Code | Meaning | Usage |
|------|---------|-------|
| 200 | OK | Successful request |
| 201 | Created | Resource created successfully |
| 204 | No Content | Successful deletion |
| 400 | Bad Request | Invalid data |
| 401 | Unauthorized | Not authenticated or invalid token |
| 403 | Forbidden | No permission |
| 404 | Not Found | Resource not found |
| 409 | Conflict | Conflict (e.g., email already exists) |
| 422 | Unprocessable Entity | Validation failed |
| 500 | Internal Server Error | Server error |

---

## 🔍 Error Format

All error responses follow this format:

```json
{
  "error": {
    "message": "Email already exists",
    "code": "EMAIL_ALREADY_EXISTS",
    "field": "email",
    "timestamp": "2025-01-16T15:00:00Z"
  }
}
```

For multiple validation errors:

```json
{
  "errors": [
    {
      "field": "email",
      "message": "Email is required"
    },
    {
      "field": "password",
      "message": "Password must be at least 8 characters"
    }
  ]
}
```

---

## 🔒 Rate Limiting

- **Anonymous**: 100 requests / 15 minutes
- **Authenticated**: 1000 requests / 15 minutes

Response headers:
```
X-RateLimit-Limit: 1000
X-RateLimit-Remaining: 950
X-RateLimit-Reset: 1673877600
```
