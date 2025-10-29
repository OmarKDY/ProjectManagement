# Project Management API


## Features

-  **CQRS + Clean Architecture** - Modern, maintainable code structure
-  **Real-time Updates** - SignalR for live task notifications
-  **Bulk Operations** - Mass task status updates with real-time feedback
-  **JWT Authentication** - Secure role-based access control
-  **Advanced Filtering** - Pagination, sorting, and complex queries
-  **Background Jobs** - Hangfire for scheduled notifications
-  **Caching** - In-memory caching for performance
-  **API Documentation** - Swagger/OpenAPI integration
-  **Docker Support** - Containerized deployment

## Architecture

ProjectManagement/
├── Core/ - Domain models, enums, interfaces
├── Application/ - CQRS, DTOs, validation, business logic
├── Infrastructure/- Data access, external services, background jobs
└── API/ - Controllers, middleware, configuration



## Prerequisites

- **.NET 8.0 SDK**
- **Visual Studio 2022**
- **SQL Server 2019+**

## Quick Start


### Local Development

1. **Clone the repository**
   ```bash
   git clone https://github.com/OmarKDY/ProjectManagement.git
   cd project-management-api

2. **Configure database connection**
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YourServerName;Database=ProjectManagement;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}

3. **Run database migrations**

# Set Default project to ProjectManagement.Infrastructure
Add-Migration InitialCreate
Update-Database

4. **Run the application** **Startup project ProjectManagement.API**
cd src/ProjectManagement.API
dotnet run

5. **Access the application**

API: https://localhost:7081

Swagger UI: https://localhost:7081/swagger

Hangfire Dashboard: https://localhost:7081/hangfire

**Default Users**
The system comes with pre-seeded users for testing:

Username	Password	Role	Permissions
admin	Admin123!	Admin	Full system access
pmuser	Pm123!	ProjectManager	Project & task management
devuser	Dev123!	Developer	Task assignment only


*********************************************************************************************
**API Usage**

1. First, get a JWT token by logging in:

POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "Admin123!"
}

Response includes JWT token and user information.

2. Use Token in Requests
Include the token in the Authorization header for all subsequent requests:

GET /api/projects
Authorization: Bearer {your-jwt-token}


3. Endpoints
**Projects Management**

- GET /api/projects - Get paginated projects with filtering

- POST /api/projects - Create new project (Admin/ProjectManager)

- GET /api/projects/{id} - Get project by ID

- PUT /api/projects/{id} - Update project (Admin/ProjectManager)

- DELETE /api/projects/{id} - Delete project (Admin only)


**Tasks Management**

- GET /api/tasks - Get all tasks

- POST /api/tasks - Create new task (Admin/ProjectManager)

- PUT /api/tasks/bulk-status - Bulk update task status (Admin/ProjectManager)

- PUT /api/tasks/{id} - Update single task (Admin/ProjectManager)

- GET /api/tasks/project/{projectId} - Get tasks by project


**Users & Profile**

- GET /api/users/profile - Get current user profile

- GET /api/users - Get all users (Admin only)

************************************************************************************************

**Supported Real-time Events**

TaskUpdated - Single task created, updated, or deleted

BulkTasksUpdated - Multiple tasks updated simultaneously

**Background Jobs**

Overdue Tasks Notification
Schedule: Daily at 9:00 AM

Function: Sends notifications for overdue tasks

Access: Monitor via /hangfire dashboard

Retry Policy: 3 automatic retry attempts on failure

**Manual Job Trigger**
BackgroundJob.Enqueue<OverdueTasksNotificationJob>(
    job => job.SendOverdueTaskNotifications());



**Database Schema**

The application automatically creates and seeds:

Projects table - Project management with budgets and status

Tasks table - Task assignments with priorities and due dates

Users table - User accounts with role-based access

ProjectUsers table - Many-to-many project assignments

Hangfire tables - Background job management

