# Charity & Volunteering Platform — Backend API

Full-featured **ASP.NET Core** backend API powering a charity, donations, and volunteering management platform.

## ✨ Key Features
- **Donations & Payment Webhooks:** End-to-end donation processing with secure payment gateway webhook handling (Stripe).
- **Campaigns & Organizations Management:** CRUD workflows for managing charity campaigns, beneficiaries, and partner organizations.
- **AI-Assisted Case Analysis:** Integration with AI services to assist in evaluating and prioritizing charity cases.
- **Volunteer Management & Gamification:** Volunteer registration, task assignment, leaderboard rankings, and engagement tracking.
- **Notifications & Auth:** Real-time/event-based notifications, JWT authentication, and role-based authorization (RBAC).

## 🛠️ Tech Stack
- **Framework:** ASP.NET Core Web API (.NET)
- **Language:** C#
- **Database & ORM:** SQL Server, Entity Framework Core (EF Core)
- **Integrations:** Payment Webhooks (Stripe), AI Case Analysis
- **Architecture & Docs:** Clean Architecture, Swagger / OpenAPI

## 🚀 Getting Started
1. Clone the repository: `git clone https://github.com/Elbanna1/charity-platform-api.git`
2. Update connection strings, JWT secrets, and Stripe webhook keys in `appsettings.json`.
3. Run migrations (`dotnet ef database update`) and start the server (`dotnet run`).
