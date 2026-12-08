# Ventify — Community Event & RSVP Manager

**CSE 325 (.NET Software Development) — Group Project**  
**Team Members:** Kobina Otchere, Julio Sander

Ventify is a lightweight .NET Blazor web application built for local event organizers and community members. It removes the clutter of enterprise ticketing systems and focuses on straightforward event discovery, role-aware event management, and one-click RSVP tracking with real-time capacity enforcement.

---

## Key Features

* **User Authentication:** Secure account registration, login, and logout powered by ASP.NET Core Identity.
* **Event Discovery & Search:** Responsive dashboard displaying upcoming community events with live filtering by title or location and real-time remaining spot badges.
* **Full Event CRUD (Organizers):** Authenticated users can create, edit, and delete their own events with client- and server-side validation.
* **One-Click RSVP & Capacity Guardrails (Attendees):** Logged-in users can RSVP or cancel their reservation in one click. The backend prevents duplicate RSVPs and blocks new reservations once capacity is reached.
* **Attendee Roster & Personal Hub:** Organizers can view a live table of registered attendees on their event page, and all users can track hosted events and upcoming RSVPs under **My Events**.
* **Accessible & Responsive Design:** Built with semantic HTML, keyboard skip-links, high-contrast WCAG 2.2 Level AA colors, and a Blazor `<ErrorBoundary>` for graceful error recovery.

---

## Technology Stack

* **Framework:** .NET Blazor Web App (Interactive Server)
* **Language:** C# / Razor / HTML5 / CSS3
* **Database & ORM:** SQLite with Entity Framework Core
* **Authentication:** ASP.NET Core Identity
* **Styling:** Bootstrap 5 + Custom Ventify Theme (`wwwroot/app.css`)

---

## Local Setup & Quick Start

### Prerequisites
* [.NET SDK (LTS)](https://dotnet.microsoft.com/download)
* EF Core CLI (`dotnet tool install --global dotnet-ef`)
* Git

### Installation
1. Clone the repository:
   ```bash
   git clone [https://github.com/kobinaotc/ventify.git](https://github.com/kobinaotc/ventify.git)
   cd ventify