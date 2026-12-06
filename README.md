# ClientDeck

A clean, modular, white-label client portal starter kit built with **ASP.NET Core** and **C#**. Designed for agencies, freelancers, and service businesses to rapidly deploy custom-branded customer portals for booking, project tracking, document sharing, and AI-assisted customer support.

## Tech Stack
- **Backend:** ASP.NET Core (C#), Entity Framework Core
- **Database:** SQLite (default local dev) / Azure SQL T-SQL (production toggle)
- **Frontend:** Razor Pages + Tailwind CSS + Vanilla JS (clean, flat, high-contrast UI)

## Quick Start
1. Copy `ClientDeck.Web/tenant.example.json` to `tenant.json`.
2. Run `dotnet ef database update --project ClientDeck.Web`.
3. Run `dotnet run --project ClientDeck.Web`.
