🚗 Modern Vehicle Rental System
A high-performance, full-stack enterprise application built with a focus on N-Tier Architecture, Security, and Modern UI/UX. This system provides a seamless experience for both administrators to manage a fleet and customers to book vehicles with real-time cost estimation.

✨ Key Features
Glassmorphism UI: A stunning, modern interface featuring frosted-glass effects, vibrant gradients, and responsive layouts.

Secure Authentication: Full JWT (JSON Web Token) implementation with role-based access control (RBAC) for Admins and Customers.

Advanced Booking Logic: * Conflict Prevention: Real-time server-side validation to prevent double-booking the same vehicle for overlapping dates.

Dynamic Billing: Automated rental cost calculation based on duration and vehicle type.

Cancellation Policy: Integrated business logic that applies a 10% penalty fee on cancellations.

Interactive Dashboards: * Admin: Fleet management, rental tracking, and revenue analytics.

Customer: Personalized portal with booking history and a real-time Rent Estimator.

🛠️ Tech Stack
Backend
Framework: .NET 8 Web API

Database: SQL Server

ORM: Entity Framework Core (Code-First Approach)

Security: JWT Bearer Authentication & ASP.NET Identity Password Hashing

Frontend
Framework: Angular 18 (Standalone Components)

Styling: Global CSS with Glassmorphism Utility Classes

State Management: Reactive programming with RxJS and Centralized API Services

🏗️ System Architecture
The application follows a clean N-Tier Architecture to ensure scalability and maintainability:

Presentation Layer: Angular Single Page Application (SPA).

API Layer: ASP.NET Core Controllers handling HTTP requests and Routing.

Data Access Layer: Entity Framework Core interacting with SQL Server using DTOs to prevent data over-posting.

🚀 Getting Started
Prerequisites
.NET 8 SDK

Node.js & Angular CLI

SQL Server (LocalDB)

Setup Instructions
Database Migration:

Bash
cd VehicleRentalApi
dotnet ef database update
Run Backend:

Bash
dotnet run
Run Frontend:

Bash
cd VehicleRentalUI
npm install
ng serve
Access the app at http://localhost:4200
