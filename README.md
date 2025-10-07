
# NotesApp (Blazor Server, .NET 8)

Create / edit / delete notes stored in SQL Server via EF Core (Code‑First). Notes are displayed newest first and color‑coded by priority.

## Prerequisites
- .NET 8 SDK
- SQL Server (Developer or Express)

## Quick Start
1. Update `appsettings.json` connection string if needed (defaults to `Server=localhost;Database=NotesAppDb;Trusted_Connection=True;TrustServerCertificate=True;`).
2. (Optional) Create the DB with EF migrations:
   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
   > App also calls `Database.Migrate()` and falls back to `EnsureCreated()` if no migrations exist.
3. Run:
   ```bash
   dotnet run
   ```
4. Open the shown URL (e.g., https://localhost:5001).

## Bonus
- Priority color band: Low (cyan), Medium (amber), High (red).
