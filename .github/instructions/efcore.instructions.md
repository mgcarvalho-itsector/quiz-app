---
applyTo: "**/Data/**,**/Entities/**"
---

# EF Core Instructions

- Use SQLite as the database provider
- All entities go in the `Entities/` folder
- AppDbContext is in `Data/` folder
- Use `HasData()` for seed data in OnModelCreating
- Create migrations with: `dotnet ef migrations add <Name> --project src/QuizMaster.Core --startup-project src/QuizMaster.Web`
