# Invitos

**Invitos** is a full-stack digital invitation builder platform. Users can create, customize, and share beautiful online invitations for weddings, birthdays, and other events — complete with RSVP, guestbook, QR code, and gallery features.

---

## Tech Stack

### Backend
- **.NET 10** (ASP.NET Core Web API)
- **Entity Framework Core** + **Npgsql** (PostgreSQL)
- **ASP.NET Identity** (JWT authentication, role-based access)
- **Serilog** (structured logging)
- **Swashbuckle** (Swagger/OpenAPI)
- Clean Architecture: `Api` → `Application` → `Domain` → `Infrastructure`

### Frontend
- **Vue 3** (Composition API, `<script setup>`)
- **Vite** (build tool + dev server)
- **Pinia** (state management)
- **Vue Router** (SPA routing)
- **Tailwind CSS v4** (styling)
- **Axios** (HTTP client)
- **Pinyon Script** + **Playfair Display** + **Inter** (Google Fonts)

### Infrastructure
- **PostgreSQL 16** (via Docker)
- **Docker Compose** (database container)

---

## Project Structure

```
Project Undangan/
├── backend/
│   ├── docker-compose.yml          # PostgreSQL container
│   ├── Undangan.slnx               # Solution file
│   └── src/
│       ├── Undangan.Api/           # Web API entry point, controllers, middleware
│       ├── Undangan.Application/   # Services, DTOs, interfaces (business logic)
│       ├── Undangan.Domain/        # Entities, enums (domain models)
│       └── Undangan.Infrastructure/# DbContext, EF Core configuration
├── frontend/
│   ├── src/
│   │   ├── assets/                 # Global CSS, fonts
│   │   ├── components/             # Reusable UI + editor components
│   │   ├── composables/            # Vue composables (useToast, useAutosave)
│   │   ├── layouts/                # AppLayout, AdminLayout, AuthLayout
│   │   ├── router/                 # Vue Router configuration
│   │   ├── services/               # API service layers
│   │   ├── stores/                 # Pinia stores (auth, invitation)
│   │   └── views/                  # Page components (auth, app, admin, public)
│   ├── index.html
│   ├── vite.config.js
│   └── package.json
├── .gitignore
└── README.md
```

---

## Getting Started

### Prerequisites

| Tool | Version |
|---|---|
| **.NET SDK** | 10.0+ |
| **Node.js** | 20.19+ or 22.12+ |
| **Docker Desktop** | Latest |
| **Git** | Latest |

### 1. Clone the Repository

```bash
git clone <repository-url>
cd "Project Undangan"
```

### 2. Start PostgreSQL (Docker)

```bash
docker-compose -f backend/docker-compose.yml up -d
```

This starts a PostgreSQL 16 container on `localhost:5432` with:
- Database: `undangan_db`
- Username: `postgres`
- Password: `postgres`

### 3. Run the Backend

```bash
cd backend/src/Undangan.Api
dotnet run
```

The API starts at **http://localhost:5000**.

- Swagger UI: http://localhost:5000/swagger
- Health check: http://localhost:5000/health

> On first run, the backend auto-migrates the database and seeds:
> - Roles: `Admin`, `User`
> - Admin account: `admin@undangan.local` / `Admin@123`
> - Test account: `user@example.com` / `User@123`
> - Event types, themes, templates, and template sections

### 4. Run the Frontend

```bash
cd frontend
npm install
npm run dev
```

The frontend starts at **http://localhost:5173**.

Vite proxies `/api` and `/uploads` requests to the backend at `localhost:5000`.

---

## Default Accounts

| Email | Password | Role |
|---|---|---|
| `admin@undangan.local` | `Admin@123` | Admin |
| `user@example.com` | `User@123` | User |

---

## Features

### User Features
- **Authentication** — Register, login, forgot/reset password, profile management
- **Dashboard** — Overview of created invitations
- **Invitation Builder** — Section-by-section visual editor (cover, couple, event details, location, countdown, gallery, RSVP, guestbook/closing)
- **Theme Customization** — Color palette, heading/body fonts per invitation
- **Media Upload** — Cover image and gallery photos
- **Publish & Share** — Custom slug URL, QR code generation, share via WhatsApp/email
- **RSVP** — Guest attendance confirmation with export to CSV
- **Guestbook** — Digital guest messages and wishes

### Admin Features
- **Dashboard** — System overview
- **Event Types** — Manage event categories (wedding, birthday, etc.)
- **Themes** — Manage visual themes (fonts, color palettes)
- **Templates** — Manage invitation templates with section configurations

### Public Features
- **Landing Page** — Marketing page with features and how-it-works sections
- **Public Invitation View** — Theme-rendered invitation page for guests
- **RSVP Form** — Public form for guest attendance
- **Guestbook Form** — Public form for guest messages
- **Preview Mode** — Token-based access for unpublished invitations

---

## API Documentation

Swagger UI is available at **http://localhost:5000/swagger** when the backend is running.

To test authenticated endpoints:
1. Login via `POST /api/auth/login` to get a JWT token
2. Click **Authorize** in Swagger UI
3. Enter `Bearer <your-token>`

---

## Configuration

### Backend (`appsettings.json`)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=undangan_db;Username=postgres;Password=postgres"
  },
  "Jwt": {
    "Secret": "<your-secret-key-at-least-32-chars>",
    "Issuer": "UndanganApi",
    "Audience": "UndanganClient",
    "ExpirationInMinutes": 60
  },
  "Cors": {
    "AllowedOrigins": ["http://localhost:5173"]
  }
}
```

### Frontend (`vite.config.js`)

```js
server: {
  port: 5173,
  proxy: {
    '/api':    { target: 'http://localhost:5000', changeOrigin: true },
    '/uploads': { target: 'http://localhost:5000', changeOrigin: true },
  }
}
```

---

## Development Commands

### Backend

```bash
# Run development server
dotnet run --project backend/src/Undangan.Api

# Build
dotnet build backend/Undangan.slnx

# Run migrations
dotnet ef database update --project backend/src/Undangan.Infrastructure --startup-project backend/src/Undangan.Api

# Create new migration
dotnet ef migrations add <MigrationName> --project backend/src/Undangan.Infrastructure --startup-project backend/src/Undangan.Api
```

### Frontend

```bash
# Development server (hot reload)
npm run dev --prefix frontend

# Production build
npm run build --prefix frontend

# Preview production build
npm run preview --prefix frontend
```

### Docker

```bash
# Start database
docker-compose -f backend/docker-compose.yml up -d

# Stop database
docker-compose -f backend/docker-compose.yml down

# View logs
docker logs undangan_postgres -f
```

---

## Database

The application uses **PostgreSQL** with ASP.NET Identity tables:

| Table | Purpose |
|---|---|
| `users` | User accounts (ASP.NET Identity) |
| `roles` / `user_roles` | Role-based access control |
| `EventTypes` | Event categories (wedding, birthday, etc.) |
| `Themes` | Visual themes (fonts, color palettes) |
| `Templates` / `TemplateSections` | Invitation templates with default sections |
| `Invitations` / `InvitationSections` | User-created invitations |
| `MediaFiles` | Uploaded images/files |
| `RsvpResponses` | Guest RSVP data |
| `GuestbookEntries` | Guest messages |

---

## License

All rights reserved.
