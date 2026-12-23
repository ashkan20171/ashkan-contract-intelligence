# Ashkan Contract Intelligence

### Enterprise Contract Lifecycle Management Platform

**A modern, secure, and scalable platform for managing the entire contract lifecycle within complex organizational environments.**

[![.NET](https://img.shields.io/badge/.NET-ASP.NET%20Core-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![React](https://img.shields.io/badge/Frontend-React-61DAFB?logo=react)](https://react.dev/)
[![C#](https://img.shields.io/badge/Language-C%23-239120?logo=csharp)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-CC2927?logo=microsoftsqlserver)](https://www.microsoft.com/sql-server)
[![Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture-blue)](#architecture)
[![License](https://img.shields.io/badge/License-TBD-lightgrey)](#license)

---

## Overview

**Ashkan Contract Intelligence** is an enterprise-oriented Contract Lifecycle Management (CLM) platform designed to streamline, organize, and secure contract-related operations across complex organizational structures.

The platform aims to provide a centralized environment for contract administration, organizational workflows, resource management, insurance processes, and role-based collaboration.

Built with a modern technology stack, the project emphasizes maintainability, security, scalability, and a clean separation of responsibilities.

## Key Capabilities

- **Contract Management** – Centralized contract administration and lifecycle tracking.
- **Organizational Management** – Support for organizational units and structured access boundaries.
- **Role-Based Access Control (RBAC)** – Permission-based access to system functionality and resources.
- **Workflow Management** – Structured handling of requests, approvals, and organizational processes.
- **Resource Management** – Centralized management of organizational resources.
- **Insurance Management** – Dedicated insurance-related management capabilities.
- **Reporting** – Reporting architecture designed for operational insights and document generation.
- **Bilingual User Experience** – Persian (RTL) and English (LTR) interface support.
- **Localized Dates** – Jalali dates for Persian and Gregorian dates for English.
- **Secure Authentication** – Backend-oriented authentication and authorization.

> Feature availability depends on the current implementation stage. Some capabilities may still be under development.

## Technology Stack

| Layer | Technology |
|---|---|
| Frontend | React |
| Backend | ASP.NET Core Web API |
| Programming Language | C# |
| Database | Microsoft SQL Server |
| Authentication | JWT-based authentication |
| Authorization | Role-Based Access Control |
| Architecture | Clean Architecture |
| Reporting | Stimulsoft integration roadmap |

## Architecture

The project follows a layered architecture intended to separate business logic, application services, infrastructure concerns, and API delivery.

```text
Ashkan Contract Intelligence
│
├── Frontend
│   └── React Application
│
├── Backend
│   ├── API Layer
│   ├── Application Layer
│   ├── Domain Layer
│   └── Infrastructure Layer
│
└── Database
    └── Microsoft SQL Server
```

## Security & Access Control

Security is a core architectural concern.

The intended security model includes:

- Authentication and token-based access.
- Role-based authorization.
- Organizational unit-level access restrictions.
- Server-side permission enforcement.
- Tenant-aware data access.
- Secure configuration management.

Authorization must be enforced by the backend rather than relying solely on frontend visibility.

## Internationalization & Accessibility

The platform is designed for multilingual organizational environments.

- Persian language with RTL layout.
- English language with LTR layout.
- Jalali calendar support for Persian.
- Gregorian calendar support for English.
- Responsive interface design.

## Getting Started

### Prerequisites

- .NET SDK compatible with the backend project.
- Node.js and npm.
- Microsoft SQL Server.
- Visual Studio or Visual Studio Code.

### Frontend

```bash
cd ashkan-v2
npm install
npm run dev
```

### Backend

From the repository root:

```bash
dotnet restore backend/src/Ashkan.ContractIntelligence.Api/Ashkan.ContractIntelligence.Api.csproj

dotnet run --project backend/src/Ashkan.ContractIntelligence.Api/Ashkan.ContractIntelligence.Api.csproj
```

Configure the database connection string and required development secrets before starting the API.

Refer to the project configuration and setup instructions for environment-specific settings.

## Project Goals

The long-term vision is to develop a reliable enterprise platform that combines:

- Contract lifecycle management.
- Organizational governance.
- Secure collaboration.
- Workflow automation.
- Operational reporting.
- Multilingual enterprise user experience.

## Development Status

This project is under active development.

Features, architecture, integrations, and documentation are progressively being implemented and validated.

## Author

**Ashkan**

Software Engineering | Full-Stack Development | Enterprise Applications

## License

License information will be added when the project's distribution terms are finalized.
