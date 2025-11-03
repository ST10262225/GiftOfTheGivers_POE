Gift of the Givers WebApp

Description:
This is a .NET Core MVC web application developed to manage and track activities for the Gift of the Givers Foundation. It allows admins, volunteers, and donors to interact with the system efficiently.

Features

User Management

Register and login

Donations

Make donations and view donation history

Volunteers

Manage volunteers and assign tasks

Incidents

Track and manage reported incidents

Admin Dashboard

Quick stats for assigning tasks to available volunteers

Tech Stack

Backend: ASP.NET Core MVC

Frontend: Razor Pages with Bootstrap

Database: Entity Framework Core with SQL Server

Authentication: ASP.NET Identity

Project Structure
Controllers/      → MVC controllers for handling logic
Models/           → Database models (Users, Donations, Volunteers, etc.)
Views/            → Razor views for UI
wwwroot/          → Static files (CSS, JS, images)
Data/             → EF Core DbContext for database interaction
UI_Tests/         → Selenium UI tests and screenshots
LoadTests/        → Postman/JMeter load & stress tests
Program.cs        → Application entry point

Setup Instructions

Clone the repository

git clone https://github.com/ST10262225/GiftOfTheGivers_WebApp.git

Open in Visual Studio

Open GiftOfTheGivers_WebApp.sln

Ensure you have .NET 6/7 SDK installed

Update Database Connection

Run Application

Press F5 in Visual Studio to run locally

Access via: http://localhost:8080/

Testing

Unit Testing:
Run tests using Visual Studio Test Explorer.

UI Testing:
Selenium scripts capture screenshots of key pages:

Login, Donator, Incidents

Load & Stress Testing:
Postman Collection Runner or JMeter can simulate multiple users to identify performance bottlenecks.

Deployment

Deployable to Azure App Service using a Basic (B1) or Shared Plan

Ensure subscription policies allow the selected SKU

