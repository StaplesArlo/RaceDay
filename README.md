# RaceDay — Event Management System           
*DEMO PART 3:  https://youtu.be/rPOas30BvzM*   
Repo: https://github.com/EMGPRS/prog6212-2026-prog6212-part1-staplesarlo.git

**Module:** PROG6212 — Programming 2B  
**Assessment:** Portfolio of Evidence (PoE)  
**Institution:** Emeris Ruimsig     
**Student:** Arlo (Abby) Staples — ST10404431        
---
## Project Overview

RaceDay is a full-stack, cloud-aware event management system for the South African road running, walking, and cycling community. It allows Event Organisers to create and manage events, categories, and participant results, while Participants can browse events, enter events, track personal performance, and prepare for race day.

This repository contains all three parts of the PoE, submitted progressively:

- **Part 1** — System planning: ERD, API Endpoint Plan, SQL Database Script
- **Part 2** — RESTful API in C# (.NET 10 Web API)
- **Part 3** — MVC Web Application 

---

## User Roles

The system supports two distinct roles:

| Role | Capabilities |
|------|--------------|
| **Organiser** (Role = 1) | Create, edit, and delete events; manage categories; capture participant results; view all event enrolments. |
| **Participant** (Role = 2) | Create an account; browse events; enter an event by selecting a type; view personal enrolments; track personal results. |

Role-based access is enforced at the API level via **session-based authentication** — the user's `UserID` and `Role` are stored server-side after login.

---

## Repository Structure

```
raceday-prog6212/
├── .github/
│   └── workflows/
│       └── ci.yml                        # GitHub Actions — build + test
├── docs/
│   ├── RaceDay_ERD.png                   # Part 1 — Entity Relationship Diagram
│   ├── API_Endpoint_Plan.md              # Part 1 — 27 endpoints specification
│   ├── RaceDayDB.sql                     # Part 1 — SQL schema + seed data
│   └── ci-screenshot.png                 # Green build screenshot
├── RaceDay.API/                          # Part 2 — Web API project
│   ├── Controllers/
│   ├── Dtos/
│   ├── Models/
│   ├── Data/
│   ├── Migrations/
│   ├── Program.cs
│   └── appsettings.json
├── RaceDay.API.Tests/                    # Part 2 — xUnit test project
│   ├── AuthControllerTests.cs
│   ├── EventControllerTests.cs
│   └── EnrolmentControllerTests.cs
├── RaceDay.sln
└── README.md
```

---

## Part 1 — System Planning

### Deliverables

| # | File | Description |
|---|------|-------------|
| 1 | `docs/RaceDay_ERD.png` | Entity Relationship Diagram — 6 entities, 7 relationships |
| 2 | `docs/API_Endpoint_Plan.md` | 27 endpoints across 6 resource groups |
| 3 | `docs/RaceDayDB.sql` | SQL Server schema + realistic SA seed data |

### Database Design

**Six entities:**

| Entity | Purpose |
|--------|---------|
| **Users** | Stores both Organisers and Participants, distinguished by a `Role` column (1 = Organiser, 2 = Participant) |
| **Events** | Created by Organisers. Includes name, description, date, location, distance, type |
| **Categories** | Age/distance categories per event (e.g., Senior, 10km) |
| **Enrolments** | Junction table linking Participants ↔ Events ↔ Categories |
| **Results** | Finish times and positions — one-to-one with Enrolments |
| **WeatherInfo** | Weather records per event |

### INT Value Mappings

- `Users.Role`: `1` = Organiser, `2` = Participant
- `Events.EventType`: `1` = Run, `2` = Walk, `3` = Cycle
- `Enrolments.Status`: `"Pending"`, `"Confirmed"`, `"Cancelled"`

---

## Part 2 — RESTful API

### Tech Stack

| Layer | Technology |
|-------|-----------|
| Language | C# 12 |
| Framework | ASP.NET Core 10 Web API |
| ORM | Entity Framework Core 10 (Code-First) |
| Database | SQL Server |
| Auth | Session-based (cookie) + BCrypt password hashing |
| Testing | xUnit + WebApplicationFactory |
| CI/CD | GitHub Actions |

### Prerequisites

- **.NET 10 SDK** — [Download](https://dotnet.microsoft.com/download/dotnet/10.0)
- **SQL Server** (Azure Sql Server)
- **Visual Studio 2022** (or VS Code with C# extension)
- **SSMS** (for inspecting the database)
- **Git**

### How to Run the API

#### 1. Clone the repository
```bash
git clone https://github.com/EMGPRS/prog6212-2026-prog6212-part1-staplesarlo.git
cd [repo-name]
```

#### 2. Configure the connection string
Open `RaceDay.API/appsettings.json` and update the connection string if your SQL Server setup differs:

```json
{
 "ConnectionStrings": {
  "DBConnection": "Data Source=prog6212-server.database.windows.net;Initial Catalog=RaceDayDB;Persist Security Info=True;User ID=Arlo;Password=Password1!Trust Server Certificate=True" }
}
```
#### 3. Apply EF Core migrations

```bash
dotnet ef database update --project RaceDay.API
```

This creates the `RaceDayDB` database with all tables.

#### 4. Run the API

```bash
dotnet run --project RaceDay.API
```

The console will display:
```
Now listening on: https://localhost:7139
Now listening on: http://localhost:5162
```

#### 5. Open Swagger

Navigate to:
```
https://localhost:7139/swagger
```

All 27 endpoints are visible and testable there.

### Test Credentials

After registering via Swagger or the API, use these test accounts:

| Role | Email | Password |
|------|-------|----------|
| Organiser | `thabo@raceday.co.za` | `Pass123` |
| Participant | `james@gmail.com` | `Part123` |

**Or register fresh accounts:**

```json
POST /api/auth/register
{
  "firstname": "Test",
  "lastname": "User",
  "email": "test@example.com",
  "password": "Password123",
  "role": 1
}
```

### Testing the Auth Flow in Swagger

1. **Register** a user — `POST /api/auth/register` (role: 1 = Organiser, 2 = Participant)
2. **Login** — `POST /api/auth/login` — a session cookie is set automatically
3. **Verify** — `GET /api/auth/me` — returns the current user
4. **Create an event** — `POST /api/events` (Organiser only)
5. **Logout** — `POST /api/auth/logout`

### API Endpoints Summary

| Group | Count | Example |
|-------|-------|---------|
| Authentication | 4 | `POST /api/auth/register` |
| User Profile | 2 | `GET /api/users/profile` |
| Events | 7 | `GET /api/events`, `POST /api/events` |
| Categories | 4 | `POST /api/events/{id}/categories` |
| Enrolments | 5 | `POST /api/enrolments` |
| Results | 5 | `POST /api/results` |

**Total: 27 endpoints** — see `docs/API_Endpoint_Plan.md` for the full specification.

### Running Unit Tests

```bash
dotnet test
```

Expected output:
```
Failed: 0    ~    Passed:    16   ~   Skipped: 0
```

---

## CI/CD

This repository uses **GitHub Actions** to build the API and run unit tests on every push.

### Workflow

The workflow is stored in `.github/workflows/ci.yml`. It:

1. Restores NuGet packages
2. Builds the solution in Release configuration
3. Runs all unit tests
4. Reports a green check mark on success

### Green Build

![CI/CD Green Build](docs/ci-screenshot.png)

---

## Video Presentation

Watch the Part 3 walkthrough on YouTube (unlisted) ~ (https://youtu.be/NO9CUyEI9qQ)

The video covers:
- API structure and project layout
- All endpoints demonstrated in Swagger
- Authentication flow (register → login → session)
- Role enforcement (403 for wrong role)
- Unit test results
- CI/CD green build

---

## AI Use Declaration

In accordance with the IIE's guidelines on AI usage in assessments, I declare the following:

**AI tools used:**
- Microsoft Copilot

**How they were used:**
- Brainstorming the initial entity list for the ERD
- Checking EF Core syntax and constraint definitions
- Reviewing controller structure and role-based access patterns
- Proofreading the README

**What I did myself:**
- Designed the ERD and chose all entities, fields, and relationships
- Wrote the SQL script and tested it in SSMS
- Planned the 27 API endpoints and their role requirements
- Implemented all controllers, DTOs, and models
- Wrote and ran the unit tests
- Configured the GitHub Actions workflow
- Recorded the video walkthrough

All final design decisions, code, and documentation were reviewed, edited, and finalised by me.

**Date:** 17 November 2026 

**Student Name:** Arlo (Abby) Staples  
**Student Number:** ST10404431

---

## References

[1] Microsoft, "Entity Framework Core," Microsoft Learn, 2024. [Online]. Available: https://learn.microsoft.com/en-us/ef/core/. [Accessed: 15 October 2026].

[2] Microsoft, "ASP.NET Core Web API documentation," Microsoft Learn, 2024. [Online]. Available: https://learn.microsoft.com/en-us/aspnet/core/web-api/. [Accessed: 15 October 2026].

[3] Microsoft, "Session and state management in ASP.NET Core," Microsoft Learn, 2024. [Online]. Available: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/app-state/. [Accessed: 15 October 2026].

[4] Microsoft, "ASP.NET Core MVC documentation," Microsoft Learn, 2024. [Online]. Available: https://learn.microsoft.com/en-us/aspnet/core/mvc/. [Accessed: 15 October 2026].

[5] Microsoft, "SQL Server documentation," Microsoft Learn, 2024. [Online]. Available: https://learn.microsoft.com/en-us/sql/sql-server/. [Accessed: 15 October 2026].

[6] GitHub, "GitHub Actions documentation," GitHub Docs, 2024. [Online]. Available: https://docs.github.com/en/actions. [Accessed: 15 October 2026].

[7] The Independent Institute of Education, "PROG6212 – Programming 2B: Portfolio of Evidence," IIE, 2026.
