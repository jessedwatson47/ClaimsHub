[![Backend CI](https://github.com/jessedwatson47/ClaimsHub/actions/workflows/backend-ci.yml/badge.svg?branch=main)](https://github.com/jessedwatson47/ClaimsHub/actions/workflows/dotnet.yml) ![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)

# ClaimsHub
## What?
ClaimsHub is a personal full-stack project that simulates the processing and adjudication of insurance claims.

## Why?
I started this project to improve my understanding of C# and ASP.NET Core, whilst gaining practical experience with backend architecture, relational databases, testing and full-stack development.

## Features

- Predefined insurance claim scenarios
- Claim adjudication based on deductibles, coinsurance and out-of-pocket maximums
- Policy coverage validation
- Explanation of Benefits (EOB) generation and PDF downloads
- Automated unit testing
- Continuous integration through GitHub Actions

## Tech Stack

**Backend**
- C# / ASP.NET Core
- Entity Framework Core
- SQL Server
- QuestPDF

**Frontend**
- React
- JavaScript / TypeScript (currently migrating)
- Vite
- Tailwind CSS
- Zod

**Testing & CI**
- xUnit
- NSubstitute
- GitHub Actions

## What I'm Learning

The primary purpose of this project is to develop my skills as a software engineer. Throughout development, I have been exploring and implementing concepts such as:

- Dependency injection
- Repository and service patterns
- Separation of concerns
- DTOs and explicit API contracts
- Centralised exception handling
- Unit testing and mocking dependencies
- Static typing with TypeScript
- Continuous integration

I regularly revisit and refactor existing implementations as my understanding of these concepts improves.

## Use of AI

I understand the emergence of AI has sped up a lot of developers workflows, but as a student, I can't in good faith rely on it. Instead, I use AI as a learning and mentoring tool, primarily to explore software engineering concepts, discuss architectural decisions, plan implementations and better understand technical documentation.

My goal is to develop the skills necessary to independently design, devleop, implement and maintain software. I spend a lot of time understanding and implementing solutions myself rather than relying on AI to generate code on my behalf.

## Planned Improvements

- Complete the TypeScript migration
- Introduce a dedicated frontend API service layer
- Implement TanStack Query
- Expand automated test coverage
- Deploy the application to Azure
- Explore event-driven architecture and backend reliability patterns

## Project Status

This is an ongoing learning project, not a production insurance system. All claim scenarios are simulated, and the adjudication logic represents a simplified model of health insurance processing.
