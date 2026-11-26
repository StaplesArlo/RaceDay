**Module:** PROG6212 — Programming 2B  
**Assessment:** Portfolio of Evidence (PoE) — Part 1, Section B  
**System:** RaceDay Event Management System  

# RaceDay — API Endpoint Plan

## Overview

This document specifies every RESTful API endpoint the RaceDay system will expose. It serves as the binding specification for the API implementation in Part 2. Every endpoint listed here is planned to be implemented, tested, and documented via Swagger.

**Base URL:** `/api`  
**Authentication:** Session-based (cookie) after successful login.  
**Roles:** `None` (public), `Any` (any authenticated user), `Organiser`, `Participant`.

---

## Legend

| Term | Meaning |
|------|---------|
| **Role: None** | Public endpoint — no authentication required |
| **Role: Any** | Any authenticated user (Organiser or Participant) |
| **Role: Organiser** | Only users with the Organiser role |
| **Role: Participant** | Only users with the Participant role |
| **Role: Organiser (owner)** | Only the Organiser who created the event |

---

## 1. Authentication

| HTTP Method | Route | Description | Role Required | Request Body | Expected Response |
|-------------|-------|-------------|---------------|--------------|-------------------|
| POST | `/api/auth/register` | Register a new user account as either Organiser or Participant. | None | `{ firstName, lastName, email, password, role, phoneNumber }` | `201 Created` — user created and returned (without password)<br>`400 Bad Request` — validation error<br>`409 Conflict` — email already exists |
| POST | `/api/auth/login` | Authenticate a user and create a server-side session. | None | `{ email, password }` | `200 OK` — session created, user info returned<br>`401 Unauthorized` — invalid credentials |
| POST | `/api/auth/logout` | End the current user's session. | Any | None | `200 OK` — session cleared<br>`401 Unauthorized` — no active session |
| GET | `/api/auth/me` | Retrieve the currently logged-in user's identity and role. | Any | None | `200 OK` — current user info<br>`401 Unauthorized` — not logged in |

---

## 2. User Profile

| HTTP Method | Route | Description | Role Required | Request Body | Expected Response |
|-------------|-------|-------------|---------------|--------------|-------------------|
| GET | `/api/users/profile` | Retrieve the logged-in user's full profile. | Any | None | `200 OK` — profile data<br>`401 Unauthorized` |
| PUT | `/api/users/profile` | Update the logged-in user's profile information. | Any | `{ firstName, lastName, phoneNumber }` | `200 OK` — updated profile<br>`400 Bad Request` — validation error |
| POST | `/api/users/profile/picture` | Upload or replace the user's profile picture. | Any | `multipart/form-data` (image file) | `200 OK` — updated `ProfileURL` returned<br>`400 Bad Request` — invalid file type or size |

---

## 3. Events

| HTTP Method | Route | Description | Role Required | Request Body | Expected Response |
|-------------|-------|-------------|---------------|--------------|-------------------|
| GET | `/api/events` | Browse all upcoming events. Supports optional filters (eventType, dateFrom, location). | None | None | `200 OK` — list of events |
| GET | `/api/events/{id}` | Retrieve full details of a specific event, including its categories. | None | None | `200 OK` — event with categories<br>`404 Not Found` — event does not exist |
| POST | `/api/events` | Create a new event. | Organiser | `{ eventName, description, eventDate, location, distance, eventType, bannerURL }` | `201 Created` — event created<br>`400 Bad Request` — validation error<br>`403 Forbidden` — not an Organiser |
| PUT | `/api/events/{id}` | Update an existing event. | Organiser (owner) | `{ eventName, description, eventDate, location, distance, eventType, bannerURL }` | `200 OK` — updated event<br>`403 Forbidden` — not the owner<br>`404 Not Found` |
| DELETE | `/api/events/{id}` | Delete an event and all its categories and enrolments. | Organiser (owner) | None | `204 No Content`<br>`403 Forbidden` — not the owner<br>`404 Not Found` |
| GET | `/api/events/my-events` | Retrieve all events created by the logged-in Organiser. | Organiser | None | `200 OK` — list of events<br>`403 Forbidden` — not an Organiser |
| POST | `/api/events/{id}/banner` | Upload a banner image for an event. Stored in Azure Blob Storage. | Organiser (owner) | `multipart/form-data` (image file) | `200 OK` — updated `BannerURL`<br>`400 Bad Request` — invalid file<br>`403 Forbidden` — not the owner |

---

## 4. Categories

| HTTP Method | Route | Description | Role Required | Request Body | Expected Response |
|-------------|-------|-------------|---------------|--------------|-------------------|
| GET | `/api/events/{eventId}/categories` | Retrieve all categories for a specific event. | None | None | `200 OK` — list of categories<br>`404 Not Found` — event does not exist |
| POST | `/api/events/{eventId}/categories` | Add a new category to an event. | Organiser (owner) | `{ categoryName, description, maxParticipants }` | `201 Created` — category created<br>`400 Bad Request`<br>`403 Forbidden` — not the owner |
| PUT | `/api/categories/{id}` | Update an existing category. | Organiser (owner) | `{ categoryName, description, maxParticipants }` | `200 OK` — updated category<br>`403 Forbidden`<br>`404 Not Found` |
| DELETE | `/api/categories/{id}` | Delete a category. Cannot delete if enrolments exist. | Organiser (owner) | None | `204 No Content`<br>`409 Conflict` — enrolments exist<br>`403 Forbidden` |

---

## 5. Event Enrolments

| HTTP Method | Route | Description | Role Required | Request Body | Expected Response |
|-------------|-------|-------------|---------------|--------------|-------------------|
| POST | `/api/enrolments` | Enrol the logged-in Participant in an event by selecting a category. | Participant | `{ eventId, categoryId }` | `201 Created` — enrolment created with status `Pending`<br>`400 Bad Request` — category does not belong to event<br>`409 Conflict` — already enrolled<br>`403 Forbidden` — not a Participant |
| GET | `/api/enrolments/my-enrolments` | Retrieve all enrolments for the logged-in Participant. | Participant | None | `200 OK` — list of enrolments with event details |
| DELETE | `/api/enrolments/{id}` | Cancel the Participant's own enrolment. | Participant (owner) | None | `204 No Content`<br>`403 Forbidden` — not the owner<br>`404 Not Found` |
| GET | `/api/events/{eventId}/enrolments` | Retrieve all enrolments for a specific event (for Organisers managing their event). | Organiser (owner) | None | `200 OK` — list of enrolments with Participant details<br>`403 Forbidden` — not the owner |
| PUT | `/api/enrolments/{id}/status` | Update the status of an enrolment (e.g., Pending → Confirmed). | Organiser (owner) | `{ status }` | `200 OK` — updated enrolment<br>`400 Bad Request` — invalid status<br>`403 Forbidden` |

---

## 6. Results

| HTTP Method | Route | Description | Role Required | Request Body | Expected Response |
|-------------|-------|-------------|---------------|--------------|-------------------|
| POST | `/api/results` | Capture a result for a specific enrolment after an event concludes. | Organiser (owner) | `{ enrolmentId, finishTime, finishingPosition }` | `201 Created` — result recorded<br>`400 Bad Request`<br>`404 Not Found` — enrolment does not exist<br>`409 Conflict` — result already exists<br>`403 Forbidden` |
| PUT | `/api/results/{id}` | Update a previously captured result. | Organiser (owner) | `{ finishTime, finishingPosition }` | `200 OK` — updated result<br>`403 Forbidden`<br>`404 Not Found` |
| GET | `/api/results/my-results` | Retrieve all results for the logged-in Participant across all events. | Participant | None | `200 OK` — list with event name, date, category, finish time, and finishing position |
| GET | `/api/events/{eventId}/results` | Retrieve all results for a specific event. | Organiser (owner) | None | `200 OK` — list of results with Participant details<br>`403 Forbidden` |

---

## 7. Endpoint Summary Table

| # | Method | Route | Role |
|---|--------|-------|------|
| 1 | POST | `/api/auth/register` | None |
| 2 | POST | `/api/auth/login` | None |
| 3 | POST | `/api/auth/logout` | Any |
| 4 | GET | `/api/auth/me` | Any |
| 5 | GET | `/api/users/profile` | Any |
| 6 | PUT | `/api/users/profile` | Any |
| 7 | POST | `/api/users/profile/picture` | Any |
| 8 | GET | `/api/events` | None |
| 9 | GET | `/api/events/{id}` | None |
| 10 | POST | `/api/events` | Organiser |
| 11 | PUT | `/api/events/{id}` | Organiser (owner) |
| 12 | DELETE | `/api/events/{id}` | Organiser (owner) |
| 13 | GET | `/api/events/my-events` | Organiser |
| 14 | POST | `/api/events/{id}/banner` | Organiser (owner) |
| 15 | GET | `/api/events/{eventId}/categories` | None |
| 16 | POST | `/api/events/{eventId}/categories` | Organiser (owner) |
| 17 | PUT | `/api/categories/{id}` | Organiser (owner) |
| 18 | DELETE | `/api/categories/{id}` | Organiser (owner) |
| 19 | POST | `/api/enrolments` | Participant |
| 20 | GET | `/api/enrolments/my-enrolments` | Participant |
| 21 | DELETE | `/api/enrolments/{id}` | Participant (owner) |
| 22 | GET | `/api/events/{eventId}/enrolments` | Organiser (owner) |
| 23 | PUT | `/api/enrolments/{id}/status` | Organiser (owner) |
| 24 | POST | `/api/results` | Organiser (owner) |
| 25 | PUT | `/api/results/{id}` | Organiser (owner) |
| 26 | GET | `/api/results/my-results` | Participant |
| 27 | GET | `/api/events/{eventId}/results` | Organiser (owner) |

**Total endpoints planned: 27**

---

## 8. HTTP Status Code Reference

| Code | Meaning | When Used |
|------|---------|-----------|
| `200 OK` | Success | GET, PUT, POST (non-creation) succeeded |
| `201 Created` | Resource created | Successful POST that creates a resource |
| `204 No Content` | Success, no body | Successful DELETE |
| `400 Bad Request` | Invalid input | Validation errors, malformed JSON |
| `401 Unauthorized` | Not logged in | Missing or invalid session |
| `403 Forbidden` | Logged in but not allowed | Role mismatch or ownership violation |
| `404 Not Found` | Resource does not exist | Invalid ID in URL |
| `409 Conflict` | Business rule violation | Duplicate email, duplicate enrolment, duplicate result |

---

## 9. Data Type Mappings

Reference for the `INT`-based fields declared in the ERD:

| Field | Type | Values |
|-------|------|--------|
| `Users.Role` | INT | `1` = Organiser, `2` = Participant |
| `Events.EventType` | INT | `1` = Run, `2` = Walk, `3` = Cycle |
| `Enrolments.Status` | NVARCHAR(20) | `"Pending"`, `"Confirmed"`, `"Cancelled"` |

---

## 10. Notes on Deviations

Any deviation from this plan during Part 2 implementation must be documented in the README with justification. The Part 1 marker will compare this plan against the final implemented API in Part 2.

## ERD Design Notes

- **Users.Role : INT** — 1 = Organiser, 2 = Participant
- **Events.EventType : INT** — 1 = Run, 2 = Walk, 3 = Cycle
- **WeatherInfo** — Supports the brief's mention of "live weather 
  and route information" (POE Page 3). Weather is recorded per 
  Event (1:M), not per Category.
- **Results** — 1:1 with Enrolments; a result is only captured 
  after an event concludes.

## Database Setup
1. Open `docs/RaceDayDB.sql` in SQL Server Management Studio.
2. Execute the entire script on a clean SQL Server instance.
3. The script will:
   - Drop `RaceDayDB` if it already exists.
   - Create `RaceDayDB` and all 6 tables.
   - Apply all PK, FK, UNIQUE, CHECK, and DEFAULT constraints.
   - Seed realistic South African event data.
4. Verify in SSMS under `Databases → RaceDayDB → Tables`.

### INT Value Mappings
- `Users.Role`: 1 = Organiser, 2 = Participant
- `Events.EventType`: 1 = Run, 2 = Walk, 3 = Cycle