# Global Market Expansion Dashboard

## Overview

Project is a full-stack web application designed to support market expansion analysis.  
It allows users to explore countries, evaluate market readiness, identify high-risk markets, and manage country records through a secured API.

The application includes:
- Interactive world map for country selection
- Country data lookup and management
- Report generation for market readiness and high-risk regions
- JWT-based authentication for protected operations
- Unit-tested backend business logic

Link to Setup [Getting Started](##getting-started)

---

## Features

### Interactive Dashboard
- Clickable world map to select countries
- Manual country code lookup
- Displays region, population, GDP, and market indicators

### Country Management
- Create, update, and delete country records
- Protected by JWT authentication
- Validation rules enforced in backend service layer

### Reports
- Market Readiness Report
- High Risk Markets Report
- Each report includes:
  - Title
  - Timestamp
  - Structured dataset

### Security
- JWT authentication implemented in backend
- Protected endpoints:
  - Create
  - Update
  - Delete
- Frontend login flow with token storage

### Unit Testing
- xUnit test project
- Tests cover:
  - CountryService business logic
  - Report generation

---

## Tech Stack

### Frontend
- React + TypeScript
- Vite
- Material UI (MUI)

### Backend
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL

### Infrastructure
- Docker (PostgreSQL container)

### Testing
- xUnit
- EF Core InMemory provider

---

## Getting Started

### Prerequisites

Install the following:

- Node.js (v18+ recommended)
- .NET 8 SDK
- Docker Desktop

---

## Setup Instructions

### 1. Start Database

From the project root:

bash
`docker compose up -d`

Verify container is running
`docker ps`

### 2. Run Backend API
backend/Capstone.Backend.sln

Run using the https profile

Expected endpoints:
- https://localhost:7154
- Swagger: https://localhost:7154/swagger

---

### 3. Run Frontend
Navigate to the "frontend" folder
```
cd frontend
npm install
npm run dev
```
Frontend UI will be start at:
http://localhost:5173

### Environment Setup (Frontend)

Create a `.env.development` file in the `frontend/` directory and add:

`VITE_API_BASE_URL=https://localhost:7154`

### 4. Authentication
Navigate to login via the UI appbar or from:
http://localhost:5173/login

Use the preconfigured credentials (defined in AuthController):
```
username: admin
password: password
```
After login:
- Token is stored in browser
- Create/Update/Delete actions become available

## Testing
### Unit Tests

Run in terminal from the solution root:
`dotnet test`

### API Tests
The Swagger UI is available at
https://localhost:7154/swagger

From there you can test endpoints directly and authenticate using JWT via "Authorize"
