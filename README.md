# Library MVC (oop-s2-1-mvc-71757)
## Student Name: Raheem Folarin
## Student ID: 71757

ASP.NET Core MVC app for managing a small library. It includes books, members, and loans with authentication/authorization, plus an admin area for roles and users. The app uses Entity Framework Core with SQLite and seeds sample data on startup.

**Features**
- Browse/search/sort books with category and availability filters.
- Manage books, members, and loans (create/edit/delete).
- Track loan status and mark items as returned.
- Authentication via ASP.NET Core Identity.
- Admin-only role and user management.
- Automatic database migrations and seed data.

**Tech Stack**
- ASP.NET Core MVC (.NET 10)
- Entity Framework Core + SQLite
- ASP.NET Core Identity
- Bogus (seed data)

**Getting Started**
1. Ensure the .NET 10 SDK is installed.
2. Restore dependencies:
   ```
   dotnet restore
   ```
3. Run the app:
   ```
   dotnet run --project .\oop-s2-1-mvc-71757\oop-s2-1-mvc-71757.csproj
   ```
4. Open the local URL shown in the console output.

On first run, the app applies EF Core migrations and creates a local SQLite database at `oop-s2-1-mvc-71757\library.db`, then seeds sample books, members, and loans.

**Default Admin Login**
These values are configured in `oop-s2-1-mvc-71757\appsettings.json`:
- Email: `admin@library.local`
- Password: `Admin123$`

**Tests**
Run the test suite with:
```
dotnet test
```

**Project Structure**
- `oop-s2-1-mvc-71757/` main ASP.NET Core MVC project
- `oop-s2-1-mvc-71757.Tests/` xUnit test project
