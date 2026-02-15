<p align="center">
  <img src="https://img.shields.io/badge/FitForge-Fitness-22c55e?style=for-the-badge" alt="FitForge" />
</p>

<h1 align="center">FitForge</h1>
<h3 align="center">Forge your best body.</h3>

<p align="center">
  <strong>AI-powered fitness platform</strong> — personalized workouts, nutrition tracking, BMI & diet plans, health-aware meal planning, and a full e-commerce shop.
</p>

<p align="center">
  <a href="#-getting-started">Getting Started</a> •
  <a href="#-features">Features</a> •
  <a href="#-tech-stack">Tech Stack</a> •
  <a href="#-screenshots">Screenshots</a>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-9.0-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt=".NET 9" />
  <img src="https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt="ASP.NET Core" />
  <img src="https://img.shields.io/badge/SQLite-Database-003B57?style=flat-square&logo=sqlite&logoColor=white" alt="SQLite" />
  <img src="https://img.shields.io/badge/OpenAI-Powered-412991?style=flat-square&logo=openai&logoColor=white" alt="OpenAI" />
  <img src="https://img.shields.io/badge/UI-Dark%20Premium-22c55e?style=flat-square" alt="Dark UI" />
  <img src="https://img.shields.io/badge/License-MIT-22c55e?style=flat-square" alt="License" />
</p>

---

## ✨ Why FitForge?

| | |
|---|---|
| 🏋️ | **Workouts by muscle group** — Chest, Back, Legs, Shoulders, Arms, Core. Filter by equipment, get exercises with sets & reps. |
| 🤖 | **AI Coach** — GPT-powered personalized workout plans and diet recommendations tailored to your level and goals. |
| 🥗 | **Health-aware diet** — Respects allergies, diabetes, hypertension, and dietary restrictions (vegetarian, vegan, keto, halal). |
| 📊 | **BMI & nutrition** — Instant BMI with AI advice. Log meals, track calories, get diet templates. |
| 🛒 | **Merch shop** — Products, cart, checkout. Stripe-ready. |
| 👑 | **Subscription tiers** — Free, Pro, Elite. Feature-gated AI and premium content. |
| 🎨 | **Stunning dark UI** — Full-bleed hero imagery, mesh gradients, glass cards, green accent. |

---

## 🚀 Features

### Workouts
- **6 muscle groups** — Chest, Back, Legs, Shoulders, Arms, Core
- **Equipment filter** — Barbell, Dumbbells, Bodyweight, Machine, Cable, Kettlebell, Bands
- **Difficulty levels** — Beginner → Master, gated by subscription
- **AI Coach** — Generates personalized workout plan for your level and goals

### Nutrition & Diet
- **Food logging** with daily calorie tracking
- **BMI Calculator** with AI-powered health advice
- **AI Diet Plans** that account for allergies, health conditions, and dietary restrictions
- **Diet templates** for quick meal planning by calorie range

### Shop & Admin
- Product catalog, cart, order tracking
- Admin panel: users, orders, inventory, login issues

### User System
- Secure registration & login (ASP.NET Identity)
- Onboarding flow (goals, experience, health info)
- Profile management with health preferences
- Role-based access (User, Admin)

---

## 🛠 Tech Stack

| Layer | Technology |
|-------|------------|
| **Framework** | .NET 9, ASP.NET Core MVC |
| **Auth** | ASP.NET Core Identity |
| **Database** | SQLite + Entity Framework Core |
| **AI** | OpenAI GPT (workouts, diet, BMI advice) |
| **Frontend** | Razor Views, custom CSS (dark theme), vanilla JS |
| **Architecture** | Clean Architecture (Core → Infrastructure → Web) |

```
src/
├── FitForge.Core/           # Entities, Enums, Interfaces
├── FitForge.Infrastructure/ # EF Core, Repositories, AI Service
└── FitForge.Web/            # ASP.NET Core MVC, Views, Controllers
```

---

## 📦 Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- (Optional) [OpenAI API Key](https://platform.openai.com/api-keys) for AI features

### Run locally

```bash
git clone https://github.com/riyanmohmmeed-dev/FitForge-Fitness.git
cd FitForge-Fitness
dotnet run --project src/FitForge.Web
```

Open **http://127.0.0.1:5080** (or the port shown in the terminal).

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

## 📸 Screenshots

### Home — Landing page

<p align="center">
  <img src="assets/hero.png" alt="FitForge Home" width="800" />
</p>

*Full-bleed hero with fitness imagery, AI-powered badge, pricing, and Why FitForge.*

### Workouts — Chest exercises & AI Coach

<p align="center">
  <img src="assets/workouts.png" alt="FitForge Workouts" width="800" />
</p>

*Muscle group selection, equipment filter, AI Coach recommendations, and exercise cards with sets & reps.*

---

## 📄 License

MIT License — use it, modify it, ship it.

---

<p align="center">
  <strong>Built with</strong> .NET 9 · ASP.NET Core · OpenAI · SQLite
</p>
<p align="center">
  Made by <a href="https://github.com/riyanmohmmeed-dev">Mohammed Riyan</a>
</p>
