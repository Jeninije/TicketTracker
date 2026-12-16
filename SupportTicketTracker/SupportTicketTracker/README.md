# Support Ticket Tracker

## 1. Steps to Run the Project

**Prerequisites:** .NET 10 SDK.

1. Open the project folder in Visual Studio or a terminal.
2. Open the terminal in the project root directory.
3. Restore dependencies:

```bash
dotnet restore
```

4. Run the application:

```bash
dotnet run
```

5. Open the HTTPS URL displayed in the terminal.

The SQLite database is created automatically, and sample tickets are seeded when the application starts. No manual database setup is required.

## 2. Assumptions

- SQLite is used as the database.
- New tickets are assigned the **Open** status by default.
- Ticket creation date is generated automatically.
- Ticket search is based on the title.
- Closed tickets cannot be updated to another status.
- MVC and Web API use the same service layer for business logic.
- At least eight sample tickets are inserted automatically.

## 3. Improvements With More Time

- Add Swagger documentation for API endpoints.
- Improve logging and exception handling.

## 4. AI Assistance

ChatGPT was used for development guidance, debugging, JavaScript and Blazor troubleshooting. The suggested code was reviewed and adapted during implementation.
