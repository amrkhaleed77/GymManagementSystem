Gym Management System - MVC Session 02 Task

This project extends the previous Gym Management project only up to the topics covered in MVC Session 02.

Included from the session:
- PlanController with Index action.
- Dependency injection of GymDbContext into the controller.
- Loading plans with _context.Plans.ToList().
- Passing the result to the view with return View(plans).
- Razor view at Views/Plan/Index.cshtml using @model IEnumerable<Plan>, @if and @foreach.
- Shared _Layout.cshtml with @RenderBody().
- Views/_ViewStart.cshtml selecting the layout.
- Views/_ViewImports.cshtml sharing the entity namespace and MVC Tag Helpers.
- The project retains the existing Models, DbContext, and Fluent API from the previous assignment.

Not added because they are not implemented in this session:
- Plan Create/Edit/Details/Activate actions.
- Other Member, Trainer, Session, or Membership MVC modules.
- Repository or Service layers, AutoMapper, ViewModels, or other patterns.

Open GymManagementSystem.sln in Visual Studio.
Set GymManagement.PL as the Startup Project.
The app's default SQL Server connection is configured in GymManagement.PL/appsettings.json.
To see the plans page, run the project and navigate to /Plan.

Note: Plans will display when the configured database exists and has plan records. This package has not been built in this environment because the .NET SDK is unavailable here.
