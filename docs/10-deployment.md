# Deployment and Production

## 🚀 Deployment Strategy

### Environments

1. **Development** (Local)
   - Backend: http://localhost:5000
   - Frontend: http://localhost:4200
   - Database: SQLite local

2. **Staging** (Optional)
   - Testing in production-like environment

3. **Production**
   - Backend: https://api.marketplace.com
   - Frontend: https://marketplace.com
   - Database: PostgreSQL/SQL Server

---

## 🗄️ Database

### Development: SQLite

**Advantages:**
- No configuration required
- Local file
- Ideal for development

**Connection String:**
```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=marketplace.db"
}
```

### Production: PostgreSQL

**Why PostgreSQL:**
- Open source and free
- Robust and scalable
- Compatible with Entity Framework Core
- Supported by most cloud providers

**Install package:**
```bash
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
```

**Connection String:**
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=marketplace_db;Username=postgres;Password=yourpassword"
}
```

**Configure in Program.cs:**
```csharp
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlite(connectionString));
}
else
{
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseNpgsql(connectionString));
}
```

### Migrations in Production

```bash
# Generate SQL script
dotnet ef migrations script --idempotent -o migration.sql

# Or apply directly (not recommended in production)
dotnet ef database update
```

---

## 🔐 Environment Variables

### Backend

**appsettings.Production.json** (DO NOT commit to Git)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=db.example.com;Database=marketplace_prod;Username=admin;Password=SECURE_PASSWORD"
  },
  "JwtSettings": {
    "Secret": "PRODUCTION_SECRET_KEY_VERY_LONG_AND_SECURE",
    "Issuer": "MarketPlaceAPI",
    "Audience": "MarketPlaceClient",
    "ExpirationMinutes": 1440
  },
  "AllowedHosts": "marketplace.com",
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

**Environment variables (recommended):**
```bash
export ConnectionStrings__DefaultConnection="Host=..."
export JwtSettings__Secret="..."
```

### Frontend

**environment.prod.ts**
```typescript
export const environment = {
  production: true,
  apiUrl: 'https://api.marketplace.com/api'
};
```

---

## 🏗️ Build and Compilation

### Backend

```bash
# Publish in Release mode
dotnet publish -c Release -o ./publish

# Output will be in ./publish/
```

### Frontend

```bash
# Build for production
ng build --configuration production

# Output will be in dist/
# Optimized, minified, tree-shaken files
```

**Automatic optimizations:**
- Minification
- Tree-shaking
- Ahead-of-Time (AOT) compilation
- Bundle optimization

---

## 🐳 Docker

### Backend Dockerfile

```dockerfile
# MarketPlaceBackend/Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["MarketPlaceBackend.csproj", "./"]
RUN dotnet restore "MarketPlaceBackend.csproj"
COPY . .
WORKDIR "/src"
RUN dotnet build "MarketPlaceBackend.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MarketPlaceBackend.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MarketPlaceBackend.dll"]
```

### Frontend Dockerfile

```dockerfile
# MarketPlaceFrontEnd/Dockerfile

# Stage 1: Build
FROM node:20-alpine AS build
WORKDIR /app
COPY package*.json ./
RUN npm ci
COPY . .
RUN npm run build -- --configuration production

# Stage 2: Serve with Nginx
FROM nginx:alpine
COPY --from=build /app/dist/market-place-front-end/browser /usr/share/nginx/html
COPY nginx.conf /etc/nginx/nginx.conf
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
```

### nginx.conf for Angular

```nginx
events {
    worker_connections 1024;
}

http {
    include /etc/nginx/mime.types;
    default_type application/octet-stream;

    server {
        listen 80;
        server_name localhost;
        root /usr/share/nginx/html;
        index index.html;

        # For Angular routing
        location / {
            try_files $uri $uri/ /index.html;
        }

        # Cache configuration for assets
        location ~* \.(js|css|png|jpg|jpeg|gif|ico|svg|woff|woff2|ttf)$ {
            expires 1y;
            add_header Cache-Control "public, immutable";
        }
    }
}
```

### docker-compose.yml

```yaml
version: '3.8'

services:
  postgres:
    image: postgres:15-alpine
    environment:
      POSTGRES_DB: marketplace_db
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: yourpassword
    ports:
      - "5432:5432"
    volumes:
      - postgres_data:/var/lib/postgresql/data

  backend:
    build:
      context: ./MarketPlaceBackend
      dockerfile: Dockerfile
    ports:
      - "5000:80"
    environment:
      ConnectionStrings__DefaultConnection: "Host=postgres;Database=marketplace_db;Username=postgres;Password=yourpassword"
      JwtSettings__Secret: "YOUR_SECRET_KEY_HERE"
    depends_on:
      - postgres

  frontend:
    build:
      context: ./MarketPlaceFrontEnd
      dockerfile: Dockerfile
    ports:
      - "4200:80"
    depends_on:
      - backend

volumes:
  postgres_data:
```

**Run:**
```bash
docker-compose up -d
```

---

## ☁️ Hosting Options

### Backend

#### Option 1: Azure App Service
**Advantages:**
- Perfect integration with .NET
- Auto-scaling
- Integrated CI/CD

**Steps:**
1. Create App Service in Azure
2. Configure connection string in Configuration
3. Deploy from Visual Studio or Azure CLI

```bash
az webapp up --name marketplace-api --resource-group marketplace-rg
```

#### Option 2: Railway
**Advantages:**
- Very easy to use
- Generous free tier
- PostgreSQL included

**Steps:**
1. Connect GitHub repository
2. Railway automatically detects .NET
3. Configure environment variables

#### Option 3: AWS Elastic Beanstalk
**Steps:**
1. Install AWS CLI
2. `eb init`
3. `eb create`
4. `eb deploy`

#### Option 4: Fly.io
**Advantages:**
- Free tier
- Global deploy
- Docker support

```bash
fly launch
fly deploy
```

### Frontend

#### Option 1: Vercel (RECOMMENDED)
**Advantages:**
- Free for personal projects
- Automatic deploy from Git
- Global CDN
- Automatic HTTPS

**Steps:**
1. Connect repository
2. Configure build command: `ng build --configuration production`
3. Output directory: `dist/market-place-front-end/browser`
4. Automatic deploy on every push

#### Option 2: Netlify
Similar to Vercel

**netlify.toml:**
```toml
[build]
  command = "npm run build -- --configuration production"
  publish = "dist/market-place-front-end/browser"

[[redirects]]
  from = "/*"
  to = "/index.html"
  status = 200
```

#### Option 3: Firebase Hosting
```bash
npm install -g firebase-tools
firebase login
firebase init hosting
firebase deploy
```

#### Option 4: Azure Static Web Apps
- Free
- Integration with GitHub Actions
- CDN included

### Database

#### Option 1: Railway PostgreSQL
- Free tier: 500 MB
- Easy to use

#### Option 2: Supabase
- Free tier: 500 MB
- Automatic backups

#### Option 3: Azure Database for PostgreSQL
- Scalable
- Automatic backups
- High availability

#### Option 4: AWS RDS
- Multiple engines
- Multi-AZ deployment

---

## 🔄 CI/CD

### GitHub Actions - Backend

**.github/workflows/backend.yml**
```yaml
name: Backend CI/CD

on:
  push:
    branches: [ main ]
    paths:
      - 'MarketPlaceBackend/**'

jobs:
  build-and-deploy:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '8.0.x'
    
    - name: Restore dependencies
      run: dotnet restore
      working-directory: ./MarketPlaceBackend
    
    - name: Build
      run: dotnet build --no-restore -c Release
      working-directory: ./MarketPlaceBackend
    
    - name: Test
      run: dotnet test --no-build -c Release
      working-directory: ./MarketPlaceBackend
    
    - name: Publish
      run: dotnet publish -c Release -o ./publish
      working-directory: ./MarketPlaceBackend
    
    # Deploy to Azure/Railway/etc
```

### GitHub Actions - Frontend

**.github/workflows/frontend.yml**
```yaml
name: Frontend CI/CD

on:
  push:
    branches: [ main ]
    paths:
      - 'MarketPlaceFrontEnd/**'

jobs:
  build-and-deploy:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup Node.js
      uses: actions/setup-node@v3
      with:
        node-version: '20'
    
    - name: Install dependencies
      run: npm ci
      working-directory: ./MarketPlaceFrontEnd
    
    - name: Lint
      run: npm run lint
      working-directory: ./MarketPlaceFrontEnd
    
    - name: Build
      run: npm run build -- --configuration production
      working-directory: ./MarketPlaceFrontEnd
    
    # Deploy to Vercel/Netlify/etc
    - name: Deploy to Vercel
      uses: amondnet/vercel-action@v20
      with:
        vercel-token: ${{ secrets.VERCEL_TOKEN }}
        vercel-org-id: ${{ secrets.VERCEL_ORG_ID }}
        vercel-project-id: ${{ secrets.VERCEL_PROJECT_ID }}
        working-directory: ./MarketPlaceFrontEnd
```

---

## 🔒 Production Security

### Checklist

- [ ] HTTPS enabled (SSL/TLS)
- [ ] Secrets in environment variables (not in code)
- [ ] CORS properly configured
- [ ] Rate limiting enabled
- [ ] SQL Injection prevention (EF Core automatic)
- [ ] XSS prevention (Angular automatic)
- [ ] CSRF protection
- [ ] Security headers

### Security Headers (Backend)

```csharp
// Program.cs
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
    context.Response.Headers.Add("Referrer-Policy", "no-referrer");
    await next();
});
```

### CORS in Production

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("ProductionCors", policy =>
    {
        policy
            .WithOrigins("https://marketplace.com") // Only production domain
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

app.UseCors(builder.Environment.IsDevelopment() ? "CorsPolicy" : "ProductionCors");
```

---

## 📊 Monitoring

### Logging

**Backend - Serilog**
```bash
dotnet add package Serilog.AspNetCore
dotnet add package Serilog.Sinks.Console
dotnet add package Serilog.Sinks.File
```

```csharp
builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .WriteTo.Console()
        .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day);
});
```

### Application Insights (Azure)

```bash
dotnet add package Microsoft.ApplicationInsights.AspNetCore
```

```csharp
builder.Services.AddApplicationInsightsTelemetry();
```

### Error Tracking

- **Sentry**: Frontend and Backend
- **Raygun**: Alternative

---

## 🚦 Health Checks

```csharp
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ApplicationDbContext>();

app.MapHealthChecks("/health");
```

---

## 📈 Scalability

### Vertical Scaling
- Increase server resources (CPU, RAM)
- Easier but limited

### Horizontal Scaling
- Multiple backend instances
- Load balancer
- Separate database
- Redis for sessions/cache

### CDN for Assets
- Images served from CDN
- Cloudflare, AWS CloudFront, Azure CDN

---

## 💾 Backups

### Database
```bash
# PostgreSQL backup
pg_dump -U postgres -d marketplace_db > backup.sql

# Restore
psql -U postgres -d marketplace_db < backup.sql
```

### Automate with cron
```bash
# Daily backup at 2 AM
0 2 * * * /usr/bin/pg_dump -U postgres marketplace_db > /backups/db_$(date +\%Y\%m\%d).sql
```

---

## 🎯 Deployment Checklist

### Pre-Deploy
- [ ] Tests pass
- [ ] Build without errors
- [ ] Documentation updated
- [ ] Environment variables configured
- [ ] SSL/TLS configured
- [ ] CORS configured
- [ ] Connection strings updated

### Post-Deploy
- [ ] Health check works
- [ ] Login/Register work
- [ ] API endpoints respond
- [ ] WebSockets connect
- [ ] Images upload correctly
- [ ] Logs work
- [ ] Backup configured

---

## 🔧 Maintenance

### Updates
```bash
# Backend
dotnet list package --outdated
dotnet add package [PackageName]

# Frontend
npm outdated
npm update
```

### Monitoring
- Review logs regularly
- Configure alerts
- Monitor resource usage
- Review performance metrics

---

## 📚 Resources

- [ASP.NET Core Deployment](https://docs.microsoft.com/aspnet/core/host-and-deploy/)
- [Angular Deployment](https://angular.io/guide/deployment)
- [Docker Documentation](https://docs.docker.com/)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
