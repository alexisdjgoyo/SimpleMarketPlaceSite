# SimpleMarketPlace Project Documentation

> **Note**: Start here! This folder contains detailed technical documentation for the SimpleMarketPlace project.
> 
> For getting started instructions, setup guides, and quick overview, see the [main README.md](../README.md) in the project root.

## 📋 Documentation Index

This folder contains all technical and architectural documentation for the SimpleMarketPlace project.

### Main Documents

1. **[01-project-overview.md](./01-project-overview.md)** - Project overview, objectives, and features
2. **[02-backend-architecture.md](./02-backend-architecture.md)** - Backend architecture and structure in ASP.NET Core
3. **[03-frontend-architecture.md](./03-frontend-architecture.md)** - Frontend architecture and structure in Angular 20
4. **[04-data-model.md](./04-data-model.md)** - Database schema and data models
5. **[05-api-endpoints.md](./05-api-endpoints.md)** - REST API endpoints documentation
6. **[06-websockets.md](./06-websockets.md)** - Real-time messaging implementation
7. **[07-authentication.md](./07-authentication.md)** - Authentication and authorization system
8. **[08-conventions.md](./08-conventions.md)** - Code standards and conventions
9. **[09-development-guide.md](./09-development-guide.md)** - Step-by-step development guide
10. **[10-deployment.md](./10-deployment.md)** - Project configuration and deployment
11. **[HOW-TO-USE-WITH-AI.md](./HOW-TO-USE-WITH-AI.md)** - Guide for using docs with AI assistants
12. **[QUICK-REFERENCE.md](./QUICK-REFERENCE.md)** - Quick reference and cheat sheet

## 🎯 How to Use This Documentation

### For AI-Assisted Development

When working with an AI assistant (like me), you can:

1. **Specific reference**: Mention the relevant document
   - Example: "According to the backend architecture in `02-backend-architecture.md`, create the listings service"

2. **Complete context**: Request reading multiple documents
   - Example: "Read `04-data-model.md` and `05-api-endpoints.md` before implementing the controller"

3. **Documentation updates**: As the project evolves
   - Example: "Update `05-api-endpoints.md` with the new endpoint we just created"

4. **Validation**: Ensure code follows standards
   - Example: "Verify this code follows the conventions in `08-conventions.md`"

### Project Structure

```
SimpleMarketPlaceSite/
├── docs/                          # This folder - Documentation
│   ├── README.md                  # This file
│   ├── 01-project-overview.md
│   ├── ...
│   └── assets/                    # Diagrams and images
├── MarketPlaceBackend/            # ASP.NET Core Backend
└── MarketPlaceFrontEnd/           # Angular 20 Frontend
```

## 🔄 Documentation Maintenance

This documentation is **living** and should be updated when:

- New features are added
- Architecture is modified
- New endpoints are added
- Conventions or standards change
- Important technical decisions are made

## 📝 Notes

- All files are numbered for easy reference
- Documentation follows the principle of "document decisions, not code"
- Clarity and practicality are prioritized over exhaustiveness
