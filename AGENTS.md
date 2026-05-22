# QuizMaster

## Overview
QuizMaster is a Blazor Web App for creating and taking quizzes with leaderboards.

## Architecture
- **QuizMaster.Web** (`src/QuizMaster.Web/`): Blazor Web App with SSR and Interactive Server pages
- **QuizMaster.Core** (`src/QuizMaster.Core/`): Business logic, EF Core data layer
- **QuizMaster.UnitTests** (`tests/QuizMaster.UnitTests/`): xUnit unit tests
- **QuizMaster.E2ETests** (`tests/QuizMaster.E2ETests/`): Playwright E2E tests

## Entity Model
- Quiz → Questions → Answers
- Quiz → PlayerScores

## Commands
- Build: `dotnet build`
- Test: `dotnet test`
- Run: `dotnet run --project src/QuizMaster.Web`
- Migrations: `dotnet ef migrations add <Name> --project src/QuizMaster.Core --startup-project src/QuizMaster.Web`
