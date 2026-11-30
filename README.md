# GymManagementSystem

A two-project ASP.NET Core MVC solution targeting .NET 8:

- **GymManagement.DAL**: Entities, `GymDbContext`, and Fluent API configurations.
- **GymManagement.PL**: ASP.NET Core MVC startup project, controller, views, and configuration.

## Open in Visual Studio

1. Extract this ZIP to a new folder.
2. Open `GymManagementSystem.sln` (not a folder and not an older solution copy).
3. Wait for NuGet restore to complete.
4. In Solution Explorer, both `GymManagement.DAL` and `GymManagement.PL` should appear without `(not found)`.
5. Right-click **GymManagement.PL** and choose **Set as Startup Project**.
6. Press **F5**.

The project targets .NET 8 and requires a compatible Visual Studio 2022 installation and .NET 8 SDK.

## Database connection

The default connection uses SQL Server LocalDB:

`Server=(localdb)\\MSSQLLocalDB;Database=GymManagementSystemDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`

Change `GymManagement.PL/appsettings.json` if your SQL Server instance uses a different name.

## Create the migration

In Visual Studio Package Manager Console, set the Default project to `GymManagement.DAL`, then run:

```powershell
Add-Migration InitialCreate -Project GymManagement.DAL -StartupProject GymManagement.PL -Context GymDbContext
Update-Database -Project GymManagement.DAL -StartupProject GymManagement.PL -Context GymDbContext
```

Or from a terminal in the solution folder:

```bash
dotnet tool install --global dotnet-ef --version 8.0.0
dotnet ef migrations add InitialCreate --project GymManagement.DAL --startup-project GymManagement.PL --context GymDbContext
dotnet ef database update --project GymManagement.DAL --startup-project GymManagement.PL --context GymDbContext
```

If `dotnet-ef` is already installed, do not reinstall it.

## Notes

- `Membership` is modeled as the associative entity between Member and Plan based on the supplied ER diagram and business rules.
- `Photo` is a nullable string for a file path/URL because the source document does not specify binary image storage.
- `Membership.Status` is calculated and ignored by EF Core rather than stored in the database.
- Business workflows such as preventing simultaneous active memberships must be enforced in application logic; they are not fully expressible as basic Fluent API mapping.
