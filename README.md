# 🎆 Fireworks — Movies Web API

The backend REST API for the **Fireworks** Movie Reviews N-tier system. Built with ASP.NET Core, this service exposes read-only JSON endpoints for movies, average critic scores, and published critic reviews consumed by the public React frontend.

## 🏗️ System Architecture

* **Backend Web API (This Repo):** ASP.NET Core Web API + Entity Framework Core
* **Public Frontend:** React + TypeScript + Vite + Tailwind CSS (`MoviesPublicUI`)
* **Admin Portal:** ASP.NET Core MVC secured with Auth0 (manages movies and reviews)

---

## 🛠️ Tech Stack

* **Framework:** ASP.NET Core Web API (.NET)
* **ORM & Database:** Entity Framework Core
* **Documentation:** Swagger / OpenAPI

---

## 📡 API Endpoints

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/movies` | Returns all movies with poster image URLs, titles, and average critic scores. |
| `GET` | `/api/movies/{id}` | Returns full details for a single movie along with its published critic reviews and critic names. |

---

## 🚀 Getting Started

### Prerequisites

* [.NET SDK](https://microsoft.com)
* Configured database connection string in `appsettings.json`

### Running Locally

1. **Clone the repository:**
   ```bash
   git clone https://github.com<your-username>/<your-api-repo>.git
   cd <your-api-repo>
   ```

2. **Apply database migrations (if needed):**
   ```bash
   dotnet ef database update
   ```

3. **Run the API:**
   ```bash
   dotnet run
   ```

4. Open the Swagger UI in your browser (e.g., `https://localhost:<port>/swagger`) to inspect and test the endpoints.

