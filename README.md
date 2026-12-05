# Help Desk / Ticket Management System

A full-stack Help Desk and Ticket Management System built using ASP.NET Core 10 Web API, React, TypeScript, and SQL Server.

## Technology Stack

### Backend

- C#
- ASP.NET Core 10 Web API
- Entity Framework Core
- SQL Server

### Frontend

- React
- TypeScript
- Vite

## Architecture

The application uses a separate frontend and backend architecture.

- HelpDesk.Api: HTTP endopints and API configuration
- HelpDesk.Application: Application logic
- HelpDesk.Domain: Core business entities
- HelpDesk.Infrastructure: External services and persistence

## Repository Structure

```
helpdesk-ticket-management/
├── backend/
|   ├── HelpDesk.Api/
|   ├── HelpDesk.Application/
|   ├── HelpDesk.Domain/
|   ├── HelpDesk.Infrastructure/
├── frontend/
├── README.md
```

## Running the Application

### Backend - Visual Studio 2026

1. Open Visual Studio 2026.
2. Select **Open a project or solution**.
3. Navigate to `backend` folder.
4. Open `HelpDesk.sln`.
5. Set `HelpDesk.Api` as the startup project.
6. Open the project properties and configure the application URL to: http://localhost:5000

7. Press `F5` to build and run the backend. Alternatively, run without debugging using `Ctrl + F5`.

### Frontend

1. cd frontend
2. npm install
3. npm run dev
4. Open your browser and navigate to: http://localhost:5173/

## Middleware

1. Custom Request Tracking middleware to record:
   - HTTP method
   - Request path
   - Response status code
   - Request processing duration
   - Request tracking identifier

## API Endpoints

### Health Check

GET `/api/health` - Checks API health

### System Diagnostics

GET `/api/system` - Returns application information
GET `/api/system/ping` - Checks API responsiveness
GET `/api/system/echo/{value}` - Tests route parameters
