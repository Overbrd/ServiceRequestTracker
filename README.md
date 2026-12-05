# Service Request Tracker

A small business-app demo built with **C#**, **.NET 8 Razor Pages**, **Entity Framework Core**, and **SQL Server LocalDB**.

## What it demonstrates

The app provides a simple workflow for submitting and viewing service requests. It demonstrates:

- Building a server-rendered web app with ASP.NET Core Razor Pages
- Using Entity Framework Core to connect a .NET app to SQL Server
- Creating a database schema from an EF Core migration
- Validating required request fields
- Saving requests and displaying them with the newest first
- Setting a new request's initial status and creation time in application code

## Current features

- Submit a request with a title, description, and requester name
- Validate required fields
- Save requests to SQL Server LocalDB
- Display saved requests, status, and creation time
- Assign new requests the initial status `New`

This is a portfolio/demo project. It currently focuses on creating and viewing requests; editing, assigning, and closing requests are planned enhancements.

## Technologies

- C#
- .NET 8
- ASP.NET Core Razor Pages
- Entity Framework Core 8
- SQL Server Express LocalDB

## Run locally

### Requirements

- Windows
- Visual Studio 2022 with the ASP.NET and web development workload
- .NET 8 SDK
- SQL Server Express LocalDB

### Setup

1. Clone the repository and open the solution in Visual Studio.
2. Check that the connection string in `appsettings.json` points to LocalDB:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ServiceRequestTrackerDb;Trusted\_Connection=True;TrustServerCertificate=True"
   }
