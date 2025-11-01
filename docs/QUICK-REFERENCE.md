# 📋 Quick Reference

## 🎯 What is SimpleMarketPlace?

A web marketplace similar to Facebook Marketplace for buying/selling and auctions with real-time messaging.

---

## 🛠️ Technology Stack

| Layer | Technology |
|-------|------------|
| **Backend** | ASP.NET Core 8.0 |
| **Frontend** | Angular 20 |
| **Database** | SQLite (dev) → PostgreSQL (prod) |
| **ORM** | Entity Framework Core |
| **Authentication** | JWT |
| **Real-Time** | SignalR (WebSockets) |
| **UI** | Angular Material |

---

## 📂 Project Structure

```
SimpleMarketPlaceSite/
├── docs/                    # 📚 This documentation
├── MarketPlaceBackend/      # 🔙 ASP.NET Core Backend
└── MarketPlaceFrontEnd/     # 🎨 Angular 20 Frontend
```

---

## 🗂️ Available Documentation

| File | Content | When to Read |
|------|---------|--------------|
| **README.md** | General index | Always first |
| **01-project-overview.md** | Project overview | At start |
| **02-backend-architecture.md** | Backend structure | When developing backend |
| **03-frontend-architecture.md** | Frontend structure | When developing frontend |
| **04-data-model.md** | Database and models | When creating entities |
| **05-api-endpoints.md** | API endpoints | When creating/consuming APIs |
| **06-websockets.md** | SignalR and messaging | When implementing chat |
| **07-authentication.md** | JWT and security | When implementing auth |
| **08-conventions.md** | Code standards | Always |
| **09-development-guide.md** | Complete step-by-step | Main guide |
| **10-deployment.md** | Deploy and production | When finishing |
| **TESTING-SUMMARY.md** | Testing infrastructure | When writing tests |
| **HOW-TO-USE-WITH-AI.md** | Guide for using docs with AI | Essential |

---

## 🎯 Main Features

### ✅ Phase 1: MVP
- Authentication system (JWT)
- Sale listings CRUD
- Listing visualization
- Real-time messaging

### 🔜 Phase 2: Advanced
- Auction system
- Filters and search
- User profiles
- Multiple image upload

### 🚀 Phase 3: Production
- Optimizations
- Tests
- Deployment

---

## 🏗️ Backend Architecture

```
Controllers → Services → Repositories → Database
     ↓
   DTOs ← AutoMapper ← Entities
```

**Layers:**
1. **Presentation** (Controllers)
2. **Application** (Services)
3. **Domain** (Models/Entities)
4. **Infrastructure** (Repositories/Data)

---

## 🎨 Frontend Architecture

```
Components → Services → HTTP/SignalR → Backend API
     ↓
  Signals (Reactive State)
```

**Structure:**
- `core/` - Global services, guards, interceptors
- `shared/` - Reusable components
- `features/` - Feature modules
- `layout/` - App layouts

---

## 🗄️ Main Entities

| Entity | Description |
|---------|-------------|
| **User** | System users |
| **Listing** | Listings (sale or auction) |
| **Auction** | Auction-specific data |
| **Bid** | Auction bids |
| **Conversation** | User conversations |
| **Message** | Messages within conversations |
| **ListingImage** | Listing images |

---

## 🔐 Security

- **Authentication**: JWT Bearer Token
- **Passwords**: BCrypt hashing
- **HTTPS**: Required in production
- **CORS**: Configured per environment
- **Validation**: FluentValidation (backend) + Angular Forms (frontend)

---

## 🚀 Quick Commands

### Backend
```bash
# Create migration
dotnet ef migrations add MigrationName

# Apply migration
dotnet ef database update

# Run
dotnet run
```

### Frontend
```bash
# Install dependencies
npm install

# Run dev server
ng serve

# Production build
ng build --configuration production
```

---

## 🔗 Development URLs

- **Frontend**: http://localhost:4200
- **Backend API**: http://localhost:5000/api
- **Swagger**: http://localhost:5000/swagger
- **SignalR Hub**: ws://localhost:5000/hubs/chat

---

## 📝 Quick Conventions

### Backend (C#)
- Classes: `PascalCase`
- Methods: `PascalCase`
- Private fields: `_camelCase` with underscore
- Async: Always with `Async` suffix
- Interfaces: `I` prefix

### Frontend (TypeScript)
- Files: `kebab-case.ts`
- Classes: `PascalCase`
- Variables/functions: `camelCase`
- Constants: `UPPER_SNAKE_CASE`

---

## 🎯 Next Steps

1. Read `docs/09-development-guide.md`
2. Start with **Phase 0: Initial Setup**
3. Follow the step-by-step guide
4. Use `docs/HOW-TO-USE-WITH-AI.md` to work efficiently with AI

---

## 💡 Tips

1. **Always consult documentation before implementing**
2. **Follow project conventions**
3. **Make frequent and descriptive commits**
4. **Test each feature before continuing**
5. **Keep documentation updated**

---

## 🆘 Quick Help

### Where to put my code?
→ `docs/02-backend-architecture.md` or `docs/03-frontend-architecture.md`

### How to implement authentication?
→ `docs/07-authentication.md`

### How to create an endpoint?
→ `docs/05-api-endpoints.md` + `docs/02-backend-architecture.md`

### How to implement WebSockets?
→ `docs/06-websockets.md`

### What conventions to follow?
→ `docs/08-conventions.md`

### How to use with AI?
→ `docs/HOW-TO-USE-WITH-AI.md`

---

## ✅ Startup Checklist

- [ ] Read `README.md`
- [ ] Read `01-project-overview.md`
- [ ] Read `HOW-TO-USE-WITH-AI.md`
- [ ] Development environment configured
- [ ] Architecture understood
- [ ] Ready to start Phase 1

---

**Good luck with development! 🚀**
