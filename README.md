# 🌍 TripPortal – Global Tourist Place Information Portal

**TripPortal** is a web-based tourism information platform developed using ASP.NET Core MVC and SQL Server. It helps users explore tourist destinations across India, Bihar, and different countries around the world.

The platform provides destination information, travel details, reviews, favorites, and administrative management features through a modern and responsive interface.

## ✨ Features

- 🌏 Explore international tourist destinations.
- 🇮🇳 Discover popular tourist places across India.
- 🏛️ Dedicated Bihar tourism section.
- 🔍 Search and filter tourist destinations.
- 📍 Detailed destination information.
- 🗺️ Interactive world map and location information.
- 👤 User registration, login, and profile management.
- ❤️ Add destinations to favorites.
- ⭐ Submit reviews and ratings.
- 🏨 Hotel and attraction information.
- 🔐 Admin dashboard and destination management.
- 📱 Responsive user interface.

## 🛠️ Technology Stack

| Technology | Purpose |
|---|---|
| C# | Backend programming |
| ASP.NET Core MVC (.NET 8) | Web application framework |
| SQL Server Express | Database |
| Entity Framework Core | Database operations |
| ASP.NET Core Identity | Authentication and authorization |
| HTML5 | Page structure |
| CSS3 | Styling and responsive design |
| JavaScript | Client-side functionality |
| Bootstrap | UI components |

## 📂 Project Structure

```text
TripPortal/
│
├── Controllers/
├── Data/
├── Migrations/
├── Models/
├── Services/
├── ViewModels/
├── Views/
├── wwwroot/
│   ├── css/
│   ├── images/
│   ├── js/
│   └── uploads/
│
├── Program.cs
├── appsettings.json
├── TripPortal.csproj
└── README.md
```

## ⚙️ Installation and Setup

### Prerequisites

Install the following software:

- .NET 8 SDK
- SQL Server Express
- SQL Server Management Studio (SSMS)
- Visual Studio Code or Visual Studio

### Step 1: Clone the repository

```bash
git clone https://github.com/udayraj7366/TripPortal.git
```

### Step 2: Open the project

```bash
cd TripPortal
```

### Step 3: Configure SQL Server

Open `appsettings.json` and configure your SQL Server connection string.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=TripPortalDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

Update the server name if your SQL Server instance is different.

### Step 4: Restore dependencies

```bash
dotnet restore
```

### Step 5: Apply database migrations

```bash
dotnet ef database update
```

If Entity Framework CLI is not installed:

```bash
dotnet tool install --global dotnet-ef --version 8.0.34
```

### Step 6: Run the application

```bash
dotnet run
```

Open the local URL displayed in your terminal.

## 🗺️ Project Modules

1. Home – Main tourism dashboard.
2. India Tourism – Explore Indian destinations.
3. Bihar Tourism – Discover Bihar's cultural and historical places.
4. International Tourism – Explore destinations worldwide.
5. Destination Details – View travel information.
6. User Account – Registration, login, and profile.
7. Favorites – Save preferred destinations.
8. Reviews – Share destination experiences.
9. Admin Panel – Manage tourism information.

## 🎯 Project Objective

The main objective of TripPortal is to provide a centralized platform where travelers can discover tourist destinations, learn about their attractions, and access useful travel information.

It also demonstrates practical implementation of ASP.NET Core MVC, database connectivity, Entity Framework Core, authentication, and CRUD operations.

## 👨‍💻 Project Team

**B.Tech Computer Science and Engineering**

- Uday Raj
- Suraj Kumar Chaudhary
- Varsha Gangwar
- Upsana Raj

## 🎓 Academic Project

Developed as a B.Tech Computer Science Engineering group project.

## 📌 Repository

GitHub: https://github.com/udayraj7366/TripPortal

---

⭐ If you find this project useful, consider giving the repository a star!
