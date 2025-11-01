# SimpleMarketPlace 🛍️

A web marketplace application similar to Facebook Marketplace that allows users to buy, sell, and auction products with real-time messaging capabilities.

## 📋 Table of Contents

- [Overview](#overview)
- [Technology Stack](#technology-stack)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Running the Application](#running-the-application)
- [Current Features](#current-features)
- [Pending Features](#pending-features)
- [Testing](#testing)
- [Documentation](#documentation)
- [Project Structure](#project-structure)

## 🎯 Overview

SimpleMarketPlace is a full-stack web application built with modern technologies that provides a platform for users to:
- Register and manage their accounts
- Create and manage product listings (sales and auctions)
- Browse and search listings
- Communicate in real-time with other users through integrated chat

## 🛠️ Technology Stack

### Backend
- **Framework**: ASP.NET Core 9.0
- **Database**: SQLite (development) - Migratable to PostgreSQL/SQL Server
- **ORM**: Entity Framework Core
- **Real-Time**: SignalR (WebSockets)
- **Authentication**: JWT (JSON Web Tokens)
- **Validation**: FluentValidation
- **Testing**: xUnit, Moq, FluentAssertions

### Frontend
- **Framework**: Angular 20
- **State Management**: RxJS, Signals
- **Real-Time**: SignalR Client
- **HTTP**: HttpClient
- **Testing**: Jasmine, Karma

### Architecture
- **Pattern**: Clean Architecture (Backend)
- **Communication**: RESTful API + WebSockets
- **Monorepo**: Backend and Frontend in the same repository

## 📦 Prerequisites

Before you begin, ensure you have the following installed:

- **.NET 9.0 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/9.0)
- **Node.js 18+ and npm** - [Download](https://nodejs.org/)
- **Git** - [Download](https://git-scm.com/)

### Verify Prerequisites

```bash
# Check .NET version
dotnet --version  # Should be 9.x.x

# Check Node.js version
node --version  # Should be 18.x.x or higher

# Check npm version
npm --version  # Should be 9.x.x or higher

# Check Git version
git --version
```

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone <your-repo-url>
cd SimpleMarketPlaceSite
```

### 2. Backend Setup

#### Install Dependencies

```bash
cd MarketPlaceBackend
dotnet restore
```

#### Database Setup

The database is automatically created and seeded when you run the application. However, if you need to manually apply migrations:

```bash
# Apply migrations (optional - done automatically on first run)
dotnet ef database update
```

The application will:
- Automatically create the SQLite database (`marketplace.db`) on first run
- Seed initial data with 5 test users and sample listings
- Apply all pending migrations

**Note**: If the database already exists with data, seeding will be skipped.

#### Configuration

The backend uses `appsettings.json` for configuration. Default settings:

- **Database**: SQLite (`Data Source=marketplace.db`)
- **JWT Secret**: Change this in production!
- **CORS**: Enabled for `http://localhost:4200`

### 3. Frontend Setup

```bash
cd MarketPlaceFrontEnd

# Install dependencies
npm install
```

## ▶️ Running the Application

You need to run both the backend and frontend simultaneously.

### Option 1: Run in Separate Terminals (Recommended)

#### Terminal 1 - Backend

```bash
cd MarketPlaceBackend
dotnet run
```

The backend will start on:
- **HTTP**: http://localhost:5184
- **Swagger UI**: http://localhost:5184/swagger

#### Terminal 2 - Frontend

```bash
cd MarketPlaceFrontEnd
npm start
# or
ng serve
```

The frontend will start on:
- **URL**: http://localhost:4200

### Option 2: Run Both with Docker (Coming Soon)

Documentation for Docker setup will be added in a future update.

## ✅ Current Features

### Phase 1: MVP (Minimum Viable Product) - ✅ COMPLETE

#### Authentication System
- ✅ User registration with validation
- ✅ Secure login with JWT tokens
- ✅ Password hashing with BCrypt
- ✅ Protected routes and API endpoints
- ✅ Token refresh mechanism
- ✅ User profile management

#### Sale Listings CRUD
- ✅ Create listings with images
- ✅ View all listings (marketplace)
- ✅ View individual listing details
- ✅ Edit own listings
- ✅ Delete own listings
- ✅ Server-side pagination
- ✅ Listings filtering and search

#### Real-Time Messaging
- ✅ SignalR WebSocket integration
- ✅ Direct chat between users
- ✅ Conversation management
- ✅ Message read receipts
- ✅ Unread message count
- ✅ Real-time notifications
- ✅ Conversation soft delete

#### User Dashboard
- ✅ User statistics (listings count, views, etc.)
- ✅ Quick access to own listings
- ✅ Profile editing
- ✅ Navigation to all features

#### Additional Completed Features
- ✅ Database seeding with test data
- ✅ FluentValidation for input validation
- ✅ AutoMapper for DTO mapping
- ✅ CORS configuration
- ✅ Swagger API documentation
- ✅ Soft delete for conversations

### Testing Infrastructure

#### Backend Tests
- ✅ 20 unit tests (MessageService, ConversationRepository)
- ✅ In-memory database for testing
- ✅ Mock repositories with Moq
- ✅ Test data generation with Bogus

#### Frontend Tests
- ✅ 11 unit tests for AuthService
- ✅ Testing utilities configured

## 📝 Pending Features

Based on the project documentation, the following features are planned:

### Phase 2: Advanced Features
- [ ] Auction system with bidding
- [ ] Multiple image upload per listing
- [ ] Advanced filters and search
- [ ] Product categories
- [ ] User ratings and reviews

### Phase 3: Enhancements
- [ ] Push notifications
- [ ] Favorites and saved items
- [ ] Featured listings
- [ ] Image optimization
- [ ] Advanced user profiles

### Phase 4: Production
- [ ] Performance optimizations
- [ ] Additional automated tests
- [ ] API rate limiting
- [ ] Production deployment guides
- [ ] Docker containerization

### Additional Test Coverage Needed
- [ ] Backend: More repository tests (MessageRepository, ListingRepository, UserRepository)
- [ ] Backend: ListingService tests
- [ ] Backend: Controller integration tests
- [ ] Frontend: Component tests (ChatWindow, ConversationsList, etc.)
- [ ] Frontend: MessageService tests
- [ ] End-to-end integration tests

## 🧪 Testing

### Backend Tests

```bash
cd MarketPlaceBackend.Tests
dotnet test

# With coverage (if configured)
dotnet test /p:CollectCoverage=true
```

**Current Status**: ✅ 20/20 tests passing

### Frontend Tests

```bash
cd MarketPlaceFrontEnd
npm test
# or
ng test

# Run without watch mode
ng test --watch=false
```

**Current Status**: ✅ 11/13 tests passing

## 📚 Documentation

Comprehensive documentation is available in the `docs/` folder:

- **[Quick Reference](docs/QUICK-REFERENCE.md)** - Quick access to common information
- **[Project Overview](docs/01-project-overview.md)** - High-level project description
- **[Backend Architecture](docs/02-backend-architecture.md)** - Backend structure and patterns
- **[Frontend Architecture](docs/03-frontend-architecture.md)** - Frontend structure and patterns
- **[Data Model](docs/04-data-model.md)** - Database schema and relationships
- **[API Endpoints](docs/05-api-endpoints.md)** - REST API documentation
- **[WebSockets](docs/06-websockets.md)** - SignalR implementation
- **[Authentication](docs/07-authentication.md)** - JWT and security
- **[Conventions](docs/08-conventions.md)** - Coding standards
- **[Development Guide](docs/09-development-guide.md)** - Step-by-step development process
- **[Deployment](docs/10-deployment.md)** - Production deployment
- **[Testing Summary](docs/TESTING-SUMMARY.md)** - Testing status and practices
- **[AI Assistant Guide](docs/HOW-TO-USE-WITH-AI.md)** - How to work with AI assistants

## 📁 Project Structure

```
SimpleMarketPlaceSite/
├── docs/                           # Project documentation
│   ├── QUICK-REFERENCE.md          # Quick reference guide
│   ├── 01-project-overview.md      # Project overview
│   ├── 02-backend-architecture.md  # Backend architecture
│   ├── 03-frontend-architecture.md # Frontend architecture
│   ├── 04-data-model.md            # Database models
│   ├── 05-api-endpoints.md         # API documentation
│   ├── 06-websockets.md            # SignalR implementation
│   ├── 07-authentication.md        # Auth system
│   ├── 08-conventions.md           # Code standards
│   ├── 09-development-guide.md     # Development guide
│   ├── 10-deployment.md            # Deployment guide
│   ├── TESTING-SUMMARY.md          # Testing status
│   └── HOW-TO-USE-WITH-AI.md       # AI assistant guide
│
├── MarketPlaceBackend/             # ASP.NET Core 9.0 Backend
│   ├── Controllers/                # API controllers
│   │   ├── AuthController.cs       # Authentication endpoints
│   │   ├── UsersController.cs      # User management
│   │   ├── ListingsController.cs   # Listings CRUD
│   │   └── MessagesController.cs   # Messaging API
│   ├── Services/                   # Business logic
│   │   ├── Implementations/        # Service implementations
│   │   └── Interfaces/             # Service interfaces
│   ├── Repositories/               # Data access
│   │   ├── Implementations/        # Repository implementations
│   │   └── Interfaces/             # Repository interfaces
│   ├── Models/                     # Data models and DTOs
│   │   ├── Entities/               # Database entities
│   │   ├── DTOs/                   # Data Transfer Objects
│   │   └── Enums/                  # Enumerations
│   ├── Data/                       # DbContext and initialization
│   ├── Hubs/                       # SignalR hubs
│   │   └── ChatHub.cs              # Chat WebSocket hub
│   ├── Validators/                 # FluentValidation validators
│   ├── Helpers/                    # Helper classes
│   ├── Configuration/              # Configuration classes
│   ├── Migrations/                 # EF Core migrations
│   ├── Program.cs                  # Application entry point
│   └── appsettings.json            # Configuration
│
├── MarketPlaceFrontEnd/            # Angular 20 Frontend
│   ├── src/
│   │   ├── app/
│   │   │   ├── features/           # Feature modules
│   │   │   │   ├── auth/           # Authentication
│   │   │   │   ├── dashboard/      # User dashboard
│   │   │   │   ├── marketplace/    # Browse listings
│   │   │   │   ├── listings/       # Listing management
│   │   │   │   ├── messages/       # Chat and messaging
│   │   │   │   └── profile/        # User profile
│   │   │   ├── core/               # Core services
│   │   │   │   ├── services/       # Shared services
│   │   │   │   ├── models/         # TypeScript models
│   │   │   │   ├── guards/         # Route guards
│   │   │   │   └── interceptors/   # HTTP interceptors
│   │   │   ├── shared/             # Shared components
│   │   │   │   └── components/     # Reusable components
│   │   │   ├── app.routes.ts       # Application routes
│   │   │   └── app.config.ts       # App configuration
│   │   ├── environments/           # Environment configs
│   │   └── assets/                 # Static assets
│   └── package.json                # Dependencies
│
├── MarketPlaceBackend.Tests/       # Backend unit tests
│   ├── Services/                   # Service tests
│   ├── Repositories/               # Repository tests
│   └── Helpers/                    # Test helpers
│
└── README.md                       # This file
```

## 🔐 Default Test Accounts

The database is seeded with the following test users (password: `Password123!`):

1. **Juan Pérez** - `juan.perez@example.com` / `juan_perez`
2. **María García** - `maria.garcia@example.com` / `maria_garcia`
3. **Carlos Rodríguez** - `carlos.rodriguez@example.com` / `carlos_rod`
4. **Ana López** - `ana.lopez@example.com` / `ana_lopez`
5. **Pedro Martínez** - `pedro.martinez@example.com` / `pedro_mart`

## 🌐 API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - User login

### Users
- `GET /api/users/profile` - Get current user profile
- `PUT /api/users/profile` - Update user profile
- `GET /api/users/dashboard/stats` - Get dashboard statistics

### Listings
- `GET /api/listings` - Get all listings (paginated)
- `GET /api/listings/{id}` - Get listing details
- `GET /api/listings/my` - Get current user's listings
- `POST /api/listings` - Create new listing
- `PUT /api/listings/{id}` - Update listing
- `DELETE /api/listings/{id}` - Delete listing

### Messages
- `GET /api/messages/conversations` - Get user conversations
- `GET /api/messages/conversations/{id}` - Get conversation with messages
- `DELETE /api/messages/conversations/{id}` - Delete conversation
- `GET /api/messages/unread-count` - Get unread message count

### SignalR Hub
- `ws://localhost:5184/hubs/chat` - Real-time chat connection

**Full API Documentation**: Available at http://localhost:5184/swagger when backend is running

## 🤝 Contributing

Contributions are welcome! Please follow the coding conventions documented in `docs/08-conventions.md`.

## 📄 License

[Add your license here]

## 👤 Author

SimpleMarketPlace Development Team

## 🙏 Acknowledgments

Built with modern web technologies and best practices for scalability and maintainability.

