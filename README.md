# 🧠 QuizMaster

[![CI](https://github.com/mgcarvalho-itsector/quiz-app/actions/workflows/ci.yml/badge.svg)](https://github.com/mgcarvalho-itsector/quiz-app/actions/workflows/ci.yml)

A modern quiz application built with .NET 10, Blazor Web App, and EF Core.

## Architecture

| Project | Path | Purpose |
|---|---|---|
| QuizMaster.Web | `src/QuizMaster.Web/` | Blazor Web App (UI) |
| QuizMaster.Core | `src/QuizMaster.Core/` | Services + EF Core |
| QuizMaster.UnitTests | `tests/QuizMaster.UnitTests/` | xUnit unit tests |
| QuizMaster.E2ETests | `tests/QuizMaster.E2ETests/` | Playwright E2E tests |

## Quick Start

```bash
# Prerequisites: .NET 10 SDK

# Restore and build
dotnet build

# Run the app
dotnet run --project src/QuizMaster.Web

# Run tests
dotnet test
```

## Features

- 📝 Create and edit quizzes with multiple question types
- 🎮 Interactive quiz-taking experience (one question at a time)
- 🏆 Leaderboards with top 10 scores per quiz
- 🔍 Browse and filter published quizzes by category
- 📊 Score tracking with time measurement

## Screenshots

| Home | Quiz Play | Leaderboard |
|------|-----------|-------------|
| ![Home](docs/screenshots/home.png) | ![Play](docs/screenshots/play.png) | ![Leaderboard](docs/screenshots/leaderboard.png) |

---

> Scaffolded by [plan-dotnet-app](https://github.com/rquintino/skills) v1.3.0