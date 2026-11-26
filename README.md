# Practical 10 - Build Student Management REST API using ASP.NET Core

**AIM:** Build Student Management REST API using ASP.NET Core (Middleware, API, Project Structure).

**Student Details:**
- **Name:** ANKIT RAJ SHARMA
- **Enrolment No:** 92400103142
- **Class:** 5EC1 | **Batch:** A
- **Subject:** .NET TECHNOLOGIES (01CE1523)

---

## Live Demo & Repository
- **GitHub Repository:** [https://github.com/Ankitraj-Sharma/Student-Management-API](https://github.com/Ankitraj-Sharma/Student-Management-API)
- **Live Interactive API Dashboard (GitHub Pages):** [https://ankitraj-sharma.github.io/Student-Management-API/](https://ankitraj-sharma.github.io/Student-Management-API/)

---

## Architectural Components

### 1. Project Structure
```text
StudentManagementApi/
├── Controllers/
│   └── StudentsController.cs            # RESTful API Controller [ApiController]
├── DTOs/
│   └── StudentDtos.cs                   # CreateStudentDto, UpdateStudentDto, StudentStatsDto
├── Middleware/
│   ├── RequestLoggingMiddleware.cs      # Request timing & HTTP logging middleware
│   └── GlobalExceptionMiddleware.cs     # Centralized exception handling & Problem Details
├── Models/
│   └── Student.cs                       # Student entity with DataAnnotations
├── Services/
│   ├── IStudentService.cs               # Service interface
│   └── StudentService.cs                # In-memory thread-safe business logic
├── wwwroot/
│   ├── css/site.css                     # Clean, semantic CSS
│   └── index.html                       # Live test client & middleware console
├── docs/                                # GitHub Pages deployment files
├── appsettings.json
├── Program.cs                           # Pipeline & dependency injection configuration
└── StudentManagementApi.csproj
```

### 2. Custom Middleware Pipeline
- **`GlobalExceptionMiddleware`:** Intercepts unhandled exceptions globally and formats standard RFC 7807 JSON error responses (`409 Conflict`, `400 Bad Request`, `404 Not Found`, `500 Internal Server Error`).
- **`RequestLoggingMiddleware`:** Tracks request execution start time via `Stopwatch`, logs method, path, and client IP, and appends the custom response header `X-Response-Time-ms` upon completion.

### 3. REST API Specification
| Method | Endpoint | Description | Status Codes |
|---|---|---|---|
| `GET` | `/api/students` | Get all students with search & filter | `200 OK` |
| `GET` | `/api/students/{id}` | Get single student by ID | `200 OK`, `404 Not Found` |
| `GET` | `/api/students/enrollment/{enrollmentNo}` | Get student by enrollment number | `200 OK`, `404 Not Found` |
| `GET` | `/api/students/statistics` | Aggregate student statistics | `200 OK` |
| `POST` | `/api/students` | Create new student | `201 Created`, `400 Bad Request`, `409 Conflict` |
| `PUT` | `/api/students/{id}` | Update existing student | `200 OK`, `400 Bad Request`, `404 Not Found` |
| `DELETE` | `/api/students/{id}` | Delete student record | `204 No Content`, `404 Not Found` |

---

## Running Locally

```bash
cd StudentManagementApi
dotnet run
```
Open `http://localhost:5000/` or `https://localhost:5001/` in your browser.
