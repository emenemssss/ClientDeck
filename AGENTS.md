# AGENTS.md — ClientDeck Engineering Standards

## 1. Architecture & Stack Boundaries
- **Framework:** ASP.NET Core (C#). Use Razor Pages with PageModels for UI; keep business logic inside `ClientDeck.Core/Services`.
- **Database:** Entity Framework Core. Default to SQLite in `Development` and SQL Server (`UseSqlServer`) when `DatabaseProvider=SqlServer` in config.
- **No Unapproved Packages:** Do NOT install third-party NuGet or npm packages without explicit user approval. Stick to built-in .NET libraries, EF Core, ASP.NET Identity, and standard Tailwind CSS.

## 2. UI & Design Rules (Strict)
- **Aesthetic:** Clean, flat, human-crafted B2B interface. High contrast, crisp 1px borders (`border-slate-200`), generous whitespace, and clear typography.
- **BANNED UI Patterns:** Never use neon/purple AI gradients, glassmorphism, floating orbs, excessive box-shadows, or decorative emoji icons in UI headers.
- **White-Label Variables:** Never hardcode brand names, hex colors, or contact emails in `.cshtml` files. Always bind to CSS variables (`var(--brand-primary)`, `var(--brand-accent)`) and `ITenantConfig` injected from `tenant.json`.

## 3. Workflow & Token Discipline
- Only touch files directly relevant to the current task. Do not refactor unrelated files.
- Before writing code, briefly list the exact files you will create or modify.
- After making changes, run `dotnet build` to verify zero compiler errors before finishing.
