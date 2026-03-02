# MSFD Inventory Hub App

## Overview

This full-stack application demonstrates modern web development using Blazor WebAssembly for the client and ASP.NET Core Minimal API for the server. The project implements a simple inventory management system with products and categories, showcasing client-server architecture, RESTful API design, and performance optimization techniques including caching and CORS configuration.

## Technologies Used

• .NET 9.0  
• Blazor WebAssembly  
• ASP.NET Core Minimal API  
• Memory Caching  
• C# 12  

## Getting Started

1. **Clone the repository**

   ```bash
   git clone <MSFD_InventoryHubApp>
   cd MSFD_InventoryHubApp
   ```

2. **Restore packages**

   ```bash
   dotnet restore
   ```

3. **Run the server application**

   ```bash
   cd InventoryServerApp
   dotnet run
   ```

4. **Run the client application** (in a new terminal)

   ```bash
   cd InventoryClientApp
   dotnet run
   ```

5. **Access the application**

   Open your browser and navigate to the client URL (typically `http://localhost:5292`)

## Project Structure

```
MSFD_InventoryHubApp/
│
├── InventoryServerApp/
│   ├── Program.cs
│   ├── appsettings.json
│   ├── InventoryServerApp.csproj
│   └── Properties/
│       └── launchSettings.json
│
├── InventoryClientApp/
│   ├── Program.cs
│   ├── App.razor
│   ├── InventoryClientApp.csproj
│   ├── Pages/
│   │   ├── Home.razor
│   │   ├── FetchProducts.razor
│   │   ├── Counter.razor
│   │   └── Weather.razor
│   ├── Layout/
│   │   ├── MainLayout.razor
│   │   └── NavMenu.razor
│   └── wwwroot/
│       └── index.html
│
├── Shared/
│   └── Product.cs
│
└── MSFD_InventoryHubSolution.sln
```

## Data Models

### Product

• Id (int) - Primary Key  
• Name (string) - Required  
• Price (decimal)  
• Stock (int)  
• Category - Navigation Property  

### Category

• Id (int) - Primary Key  
• Name (string) - Required  
• Description (string)  

## Key Features

### 1. Blazor WebAssembly Client

Interactive single-page application running entirely in the browser using WebAssembly.

### 2. ASP.NET Core Minimal API

Lightweight RESTful API server with optimized endpoints for product management.

### 3. Memory Caching

Implements server-side caching strategies to reduce computational overhead and improve response times.

### 4. CORS Configuration

Secure cross-origin resource sharing setup enabling client-server communication.

### 5. Shared Models

Single source of truth for data models shared between client and server projects to prevent duplication.

### 6. Response Caching

Server-side response caching middleware to minimize redundant processing.

### 7. JSON Serialization

Configured with camelCase naming convention for JavaScript/TypeScript compatibility.

## Usage

The application provides an inventory management interface where users can:

- View a list of products with their details
- Browse product categories
- See real-time inventory stock levels
- Navigate through different pages using the menu

The server API provides:

- `GET /api/products` - Retrieve all products with caching support
- JSON responses with camelCase property names for frontend compatibility

## Key Concepts Demonstrated

✅ Building Blazor WebAssembly applications  
✅ Creating ASP.NET Core Minimal APIs  
✅ Client-server architecture patterns  
✅ RESTful API design principles  
✅ Performance optimization with caching  
✅ CORS policy configuration  
✅ HttpClient configuration in Blazor  
✅ Shared model libraries across projects  
✅ Response caching middleware  
✅ JSON serialization customization  

## About

.NET 9.0 Full-Stack Application built for the Microsoft Back-End Development course as part of the Full-Stack Certification track. This application demonstrates client-server architecture using Blazor WebAssembly and ASP.NET Core Minimal API, including performance optimization techniques such as memory caching, response caching, and proper CORS configuration.
