# UniversitySolution
Clean Architecture .NET 9 sample for EF Core (Code-First) with SQL Server and Swagger.

Projects:
- Domain (class library): Entities
- Application (class library): Interfaces & Services
- Infrastructure (class library): DbContext, Repositories, Migrations
- WebApi (web api): Controllers, Program

Instructions:
1. Edit `src/WebApi/appsettings.json` connection string `DefaultConnection` to point to your SQL Server instance.
   Example: "Server=localhost;Database=UniversityDb;Trusted_Connection=True;"
2. From the `src/Infrastructure` folder you can run EF migrations or from solution root using `dotnet ef`:
   - `dotnet restore`
   - `dotnet build`
   - `dotnet ef migrations add InitialCreate --project src/Infrastructure --startup-project src/WebApi`
   - `dotnet ef database update --project src/Infrastructure --startup-project src/WebApi`
3. Run the API:
   - `dotnet run --project src/WebApi`

Swagger UI will be available at `/swagger` when running in Development.

This scaffold is minimal but complete enough to run and experiment with EF Core queries, includes, and Clean Architecture patterns.
