# 🏋️ BenFitness API

ASP.NET Core 8 REST API - Onion Architecture + SQL Server

---

## 📁 Folder Structure

```
BenFitnessAPI/
├── BenFitness.sln
└── src/
    ├── BenFitness.Domain/              # Entities, Enums, Common
    │   ├── Common/BaseEntity.cs
    │   ├── Entities/                   # User, Workout, Exercise, etc.
    │   └── Enums/Enums.cs
    │
    ├── BenFitness.Application/         # Business Logic (interfaces + services)
    │   ├── DTOs/                       # Auth, User, Workout, Exercise, Category, Subscription, Dashboard, Common
    │   ├── Interfaces/
    │   │   ├── Repositories/           # IGenericRepository, IUnitOfWork, etc.
    │   │   └── Services/               # IAuthService, IWorkoutService, etc.
    │   ├── Mappings/MappingProfile.cs  # AutoMapper
    │   └── Services/                   # AuthService, WorkoutService, UserService, etc.
    │
    ├── BenFitness.Infrastructure/      # EF Core, Repositories, Email, File
    │   ├── Data/AppDbContext.cs
    │   ├── Repositories/               # GenericRepository + UnitOfWork
    │   └── Services/                   # TokenService, EmailService, FileService
    │
    └── BenFitness.API/                 # Web API Layer
        ├── Controllers/                # Auth, Profile, Users, Workouts, Exercises, Categories, Subscriptions, Notifications, Dashboard
        ├── Extensions/ServiceExtensions.cs
        ├── Middleware/ExceptionMiddleware.cs
        ├── appsettings.json
        └── Program.cs
```

---

## ⚙️ NuGet Packages

### BenFitness.Domain
- *(none - pure C# classes)*

### BenFitness.Application
```
AutoMapper 13.0.1
BCrypt.Net-Next 4.0.3
```

### BenFitness.Infrastructure
```
Microsoft.EntityFrameworkCore 8.0.0
Microsoft.EntityFrameworkCore.SqlServer 8.0.0
Microsoft.EntityFrameworkCore.Tools 8.0.0
MailKit 4.3.0
MimeKit 4.3.0
BCrypt.Net-Next 4.0.3
```

### BenFitness.API
```
Microsoft.AspNetCore.Authentication.JwtBearer 8.0.0
Swashbuckle.AspNetCore 6.5.0
AutoMapper.Extensions.Microsoft.DependencyInjection 12.0.1
Microsoft.EntityFrameworkCore.Design 8.0.0
```

---

## 🚀 Setup & Run

### Prerequisites
- .NET 8 SDK
- SQL Server (LocalDB or SQL Server Express)
- Visual Studio 2022 / VS Code / Rider

### 1. Clone & Configure

Update `appsettings.json` in **BenFitness.API**:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=BenFitnessDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Jwt": {
    "Secret": "YourSuperSecretKey-MinimumLength32Chars!",
    "Issuer": "BenFitnessAPI",
    "Audience": "BenFitnessApp"
  },
  "Email": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": "587",
    "Username": "your@gmail.com",
    "Password": "your-app-password"
  }
}
```

### 2. Apply Migrations

```bash
cd src/BenFitness.API
dotnet ef database update --project ../BenFitness.Infrastructure
```

Or from solution root:
```bash
dotnet ef database update --project src/BenFitness.Infrastructure --startup-project src/BenFitness.API
```

### 3. Run

```bash
cd src/BenFitness.API
dotnet run
```

API: `https://localhost:5001`
Swagger: `https://localhost:5001` (root)

---

## 🔐 Default Admin Credentials

```
Email:    admin@benfitness.com
Password: Admin@123456
Endpoint: POST /api/auth/admin/login
```

---

## 📌 API Endpoints

### Auth
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/auth/register` | ❌ | Register user |
| POST | `/api/auth/login` | ❌ | User login |
| POST | `/api/auth/admin/login` | ❌ | Admin login |
| POST | `/api/auth/refresh-token` | ❌ | Refresh JWT |
| POST | `/api/auth/logout` | ✅ | Logout |
| POST | `/api/auth/forgot-password` | ❌ | Password reset email |
| POST | `/api/auth/reset-password` | ❌ | Reset password |
| POST | `/api/auth/verify-email` | ❌ | Email verification |
| POST | `/api/auth/change-password` | ✅ | Change password |
| POST | `/api/auth/resend-verification` | ❌ | Resend verify email |

### Profile (User)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/profile` | Get my profile |
| PUT | `/api/profile` | Update my profile |
| POST | `/api/profile/image` | Upload profile picture |
| GET | `/api/profile/stats` | Workout statistics |
| GET | `/api/profile/subscription` | Active subscription |
| GET | `/api/profile/subscription/history` | Subscription history |
| GET | `/api/profile/progress` | Body progress records |
| POST | `/api/profile/progress` | Add progress record |
| DELETE | `/api/profile/progress/{id}` | Delete progress record |

### Workouts
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/api/workouts` | ❌ | List workouts (paginated, filterable) |
| GET | `/api/workouts/{id}` | ❌ | Get workout details |
| GET | `/api/workouts/favorites` | ✅ | My favorite workouts |
| POST | `/api/workouts/{id}/favorite` | ✅ | Toggle favorite |
| POST | `/api/workouts/log` | ✅ | Log workout session |
| GET | `/api/workouts/history` | ✅ | Workout history |
| POST | `/api/workouts` | 🛡️ Admin | Create workout |
| PUT | `/api/workouts/{id}` | 🛡️ Admin | Update workout |
| PATCH | `/api/workouts/{id}/publish` | 🛡️ Admin | Publish workout |
| PATCH | `/api/workouts/{id}/unpublish` | 🛡️ Admin | Unpublish workout |
| DELETE | `/api/workouts/{id}` | 🛡️ Admin | Delete workout |

### Exercises
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/api/exercises` | ❌ | List exercises |
| GET | `/api/exercises/{id}` | ❌ | Get exercise |
| POST | `/api/exercises` | 🛡️ Admin | Create exercise |
| PUT | `/api/exercises/{id}` | 🛡️ Admin | Update exercise |
| DELETE | `/api/exercises/{id}` | 🛡️ Admin | Delete exercise |

### Categories
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/api/categories` | ❌ | List categories |
| GET | `/api/categories/{id}` | ❌ | Get category |
| POST | `/api/categories` | 🛡️ Admin | Create category |
| PUT | `/api/categories/{id}` | 🛡️ Admin | Update category |
| DELETE | `/api/categories/{id}` | 🛡️ Admin | Delete category |

### Subscriptions
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/api/subscriptions/plans` | ❌ | List plans |
| POST | `/api/subscriptions/purchase` | ✅ | Buy subscription |
| POST | `/api/subscriptions/cancel` | ✅ | Cancel subscription |
| POST | `/api/subscriptions/plans` | 🛡️ Admin | Create plan |
| PUT | `/api/subscriptions/plans/{id}` | 🛡️ Admin | Update plan |
| DELETE | `/api/subscriptions/plans/{id}` | 🛡️ Admin | Deactivate plan |

### Admin - Users
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/admin/users` | List all users |
| GET | `/api/admin/users/{id}` | Get user |
| POST | `/api/admin/users` | Create user |
| PUT | `/api/admin/users/{id}` | Update user |
| DELETE | `/api/admin/users/{id}` | Delete user (SuperAdmin only) |
| PATCH | `/api/admin/users/{id}/toggle-active` | Activate/Deactivate |

### Notifications
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/notifications` | Get my notifications |
| GET | `/api/notifications/unread-count` | Unread count |
| PATCH | `/api/notifications/{id}/read` | Mark as read |
| PATCH | `/api/notifications/mark-all-read` | Mark all as read |
| POST | `/api/notifications/send-all` | Send to all (Admin) |

### Admin - Dashboard
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/admin/dashboard` | Admin dashboard stats |

---

## 🏗️ Architecture

```
Controller → Service → Repository → DbContext → SQL Server
              ↕
           AutoMapper (DTO ↔ Entity)
              ↕
           BCrypt (Password)
              ↕
           JWT (Auth)
```

**Onion Layers:**
- `Domain` → Core business entities (no dependencies)
- `Application` → Business logic, DTOs, interfaces (depends on Domain only)
- `Infrastructure` → EF Core, email, files (depends on Application)
- `API` → HTTP layer (depends on Application + Infrastructure)

---

## 🌱 Database Seed Data

On first run, automatically creates:
- 1 SuperAdmin user
- 4 workout categories (Strength, Cardio, Yoga, HIIT)
- 4 subscription plans (Free, Basic, Premium, Elite)

---

## 🔧 Generate Migration (after schema changes)

```bash
dotnet ef migrations add MigrationName \
  --project src/BenFitness.Infrastructure \
  --startup-project src/BenFitness.API

dotnet ef database update \
  --project src/BenFitness.Infrastructure \
  --startup-project src/BenFitness.API
```

---

## 📦 Response Format

All API responses follow this structure:
```json
{
  "success": true,
  "message": "Success",
  "data": { ... },
  "errors": []
}
```

Paginated responses:
```json
{
  "success": true,
  "data": {
    "items": [...],
    "totalCount": 100,
    "pageNumber": 1,
    "pageSize": 10,
    "totalPages": 10,
    "hasNextPage": true,
    "hasPreviousPage": false
  }
}
```
