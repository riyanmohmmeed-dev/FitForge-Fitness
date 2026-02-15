<div align="center">

# FitForge

### Forge your best body.

![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-Database-003B57?style=for-the-badge&logo=sqlite&logoColor=white)
![OpenAI](https://img.shields.io/badge/OpenAI-Powered-412991?style=for-the-badge&logo=openai&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-22c55e?style=for-the-badge)

**AI-powered fitness platform** — personalized workouts, nutrition tracking, BMI & diet plans, health-aware meal planning, and a full e-commerce shop. Built with clean architecture on .NET 9.

[Getting Started](#-getting-started) · [Features](#-features) · [Tech Stack](#-tech-stack) · [Screenshots](#-screenshots) · [Contributing](#-contributing)

</div>

---

## Highlights

| | Feature | Description |
|---|---|---|
| **1** | Interactive Workouts | Pick a muscle group, filter by equipment, get exercises with sets/reps |
| **2** | AI Coach | GPT-powered personalized workout plans and diet recommendations |
| **3** | Health-Aware Diet | Respects allergies, diabetes, hypertension, dietary restrictions |
| **4** | BMI Calculator | Instant BMI with AI-driven health advice |
| **5** | Subscription Tiers | Free, Pro, Elite — feature-gated content and AI access |
| **6** | Merch Shop | Products, cart, checkout (Stripe-ready) |
| **7** | Admin Panel | Manage users, orders, inventory, login issues |
| **8** | Stunning Dark UI | Full-bleed hero imagery, mesh gradients, premium body-part icons, glass cards, green accent |

---

## Features

### Workouts
- **6 muscle groups** — Chest, Back, Legs, Shoulders, Arms, Core
- **Equipment filter** — Barbell, Dumbbells, Bodyweight, Machine, Cable, and more
- **Difficulty levels** — Beginner through Master, gated by subscription tier
- **AI Coach** — Generates personalized workout plan for your level and goals

### Nutrition & Diet
- **Food logging** with daily calorie tracking
- **BMI Calculator** with AI-powered health advice
- **AI Diet Plans** that account for:
  - Allergies (nuts, dairy, gluten, etc.)
  - Health conditions (diabetes, hypertension, heart disease)
  - Dietary restrictions (vegetarian, vegan, keto, halal)
- **Diet templates** for quick meal planning

### Shop
- Product catalog with categories
- Shopping cart with quantity management
- Order tracking and history
- Admin inventory management

### User System
- Secure registration & login (ASP.NET Identity)
- Onboarding flow (goals, experience, health info)
- Profile management with health preferences
- Role-based access (User, Admin)

---

## Tech Stack

```
FitForge/
├── FitForge.Core/           # Entities, Enums, Interfaces
├── FitForge.Infrastructure/  # EF Core, Repositories, AI Service
└── FitForge.Web/            # ASP.NET Core MVC, Views, Controllers
```

| Layer | Technology |
|---|---|
| **Framework** | .NET 9, ASP.NET Core MVC |
| **Auth** | ASP.NET Core Identity |
| **Database** | SQLite + Entity Framework Core |
| **AI** | OpenAI GPT (workout plans, diet, BMI advice) |
| **Frontend** | Razor Views, custom CSS (dark theme), vanilla JS |
| **Architecture** | Clean Architecture (Core → Infrastructure → Web) |

---

## Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- (Optional) [OpenAI API Key](https://platform.openai.com/api-keys) for AI features

### Run locally

```bash
git clone https://github.com/YOUR_USERNAME/FitForge.git
cd FitForge
dotnet run --project src/FitForge.Web
```

Open **http://127.0.0.1:5080** in your browser.

### Enable AI features

Add your OpenAI key to `src/FitForge.Web/appsettings.json`:

```json
{
  "OpenAI": {
    "ApiKey": "sk-your-key-here"
  }
}
```

### Default Admin

Set admin credentials in `appsettings.json`:

```json
{
  "Admin": {
    "Email": "admin@fitforge.com",
    "Password": "Admin@123"
  }
}
```

The admin account is auto-created on first run.

---

## Screenshots

> Add screenshots here after running the app:
> - Home page (signed out vs signed in)
> - Workouts page with muscle group selection
> - Nutrition / Diet page
> - Shop page
> - Admin panel

---

## Project Structure

```
src/
├── FitForge.Core/
│   ├── Entities/        # Exercise, UserProfile, Product, Order, etc.
│   ├── Enums/           # BodyPart, SubscriptionTier, DifficultyLevel
│   └── Interfaces/      # Repository & service contracts
├── FitForge.Infrastructure/
│   ├── Data/            # AppDbContext, Seeders, Identity
│   ├── Repositories/    # EF Core implementations
│   └── Services/        # OpenAI integration
└── FitForge.Web/
    ├── Controllers/     # Home, Workouts, Nutrition, Shop, Admin, Account
    ├── Views/           # Razor views with dark premium UI
    └── wwwroot/         # CSS, JS, static assets
```

---

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

---

## License

This project is licensed under the MIT License.

---

<div align="center">

**Built with** `.NET 9` **·** `ASP.NET Core` **·** `OpenAI` **·** `SQLite`

Made by [Mohammed Riyan](https://github.com/YOUR_USERNAME)

</div>
