# Project Overview

## 🎯 Description

SimpleMarketPlace is a web marketplace application similar to Facebook Marketplace that allows users to buy, sell, and auction products in a simple and secure manner.

## 🌟 Main Features

### For Users

1. **Account Management**
   - New user registration
   - Secure login
   - Customizable user profile
   - Manage own listings

2. **Browse Listings**
   - Explore sale listings
   - Explore auction listings
   - Filters and search
   - Detailed product view

3. **Create Listings**
   - Post products for sale with fixed price
   - Create auctions with starting price and duration
   - Upload product images
   - Edit and delete own listings

4. **Real-Time Messaging**
   - Direct chat with sellers
   - Real-time notifications
   - Conversation history
   - User connection status

## 🎨 User Experience

### Main Flow

```
Unregistered User
  ↓
Register/Login
  ↓
Main Dashboard (Listings Feed)
  ↓
[Browse Listings] ←→ [Create Listings] ←→ [Messaging]
  ↓
Interact with Sellers
```

### User Types

1. **Visitor**: Can view listings (optional: implement without login)
2. **Registered User**: Full access to all features
3. **Administrator** (future): Listing and user moderation

## 🛠️ Technology Stack

### Backend
- **Framework**: ASP.NET Core 8.0
- **Database**: SQLite (development) - Migratable to PostgreSQL/SQL Server (production)
- **ORM**: Entity Framework Core
- **Real-Time**: SignalR (WebSockets)
- **Authentication**: JWT (JSON Web Tokens)

### Frontend
- **Framework**: Angular 20
- **UI**: Angular Material / Bootstrap 5
- **State**: RxJS / Signals
- **Real-Time**: SignalR Client
- **HTTP**: HttpClient

### Architecture
- **Pattern**: Clean Architecture (Backend)
- **Communication**: RESTful API + WebSockets
- **Monorepo**: Backend and Frontend in the same repository

## 📊 Business Model

### Listing Types

1. **Direct Sale**
   - Fixed price set by seller
   - Immediate purchase through contact
   - No time limit (until marked as sold)

2. **Auction**
   - Starting price set by seller
   - Users place increasing bids
   - Limited duration (e.g., 1-7 days)
   - At the end, highest bidder wins

## 🎯 Project Objectives

### Technical
- Implement clean and maintainable architecture
- Scalable and testable code
- Efficient real-time communication
- Robust security (authentication, authorization)

### Functional
- Smooth and intuitive user experience
- Fast listing load times
- Reliable instant messaging
- Simple listing management

## 🚀 Development Phases

### Phase 1: MVP (Minimum Viable Product)
- [ ] Authentication system
- [ ] Sale listings CRUD
- [ ] Listing visualization
- [ ] Basic real-time messaging

### Phase 2: Advanced Features
- [ ] Auction system
- [ ] Advanced filters and search
- [ ] Complete user profiles
- [ ] Multiple image upload

### Phase 3: Enhancements
- [ ] Push notifications
- [ ] Rating system
- [ ] Favorites and saved items
- [ ] Product categories

### Phase 4: Production
- [ ] Performance optimizations
- [ ] Automated tests
- [ ] API documentation
- [ ] Production deployment

## 📈 Success Metrics

- Page load time < 2 seconds
- Messages delivered in < 1 second
- 99% uptime
- Code test coverage > 70%

## 🔒 Security Considerations

- Mandatory authentication for sensitive actions
- Data validation on client and server
- Protection against XSS and SQL injection
- Rate limiting on critical endpoints
- Sanitization of user-generated content
