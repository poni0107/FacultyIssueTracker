# Faculty Issue Tracker

Faculty Issue Tracker is a planned web application for reporting, organizing, and tracking technical issues within a faculty.

The current version provides the initial three-project Razor Pages solution structure, project references, and Entity Framework Core SQLite dependency. Issue management features and the database model are not implemented yet.

## Technologies

- .NET 8
- ASP.NET Core Razor Pages
- C#
- Entity Framework Core
- SQLite
- Bootstrap

## Run locally

1. Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
2. Restore and build the solution:

   ```bash
   dotnet restore FacultyIssueTracker.sln
   dotnet build FacultyIssueTracker.sln --no-restore
   ```

3. Start the web application:

   ```bash
   dotnet run --project FacultyIssueTracker
   ```

4. Open the URL shown in the terminal output.
