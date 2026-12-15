# Nordic Solutions – Customer API

A fictional enterprise Customer API built with .NET 10 and ASP.NET Core,
designed as a practical GitHub Advanced Security training environment.

## Technology Stack

- .NET 10 LTS
- C# 14
- ASP.NET Core Web API
- Clean Architecture
- xUnit
- GitHub Actions (planned)
- GitHub Advanced Security (planned)

## Project Structure

| Project | Responsibility |
| --- | --- |
| NordicSolutions.Api | REST API and HTTP endpoints |
| NordicSolutions.Application | Business logic and use cases |
| NordicSolutions.Domain | Domain entities and business rules |
| NordicSolutions.Infrastructure | Data access and external services |
| NordicSolutions.UnitTests | Unit testing |
| NordicSolutions.IntegrationTests | Integration testing |

## Getting Started

### Prerequisites

- .NET 10 SDK
- Git

### Build

```bash
dotnet restore
dotnet build
```

### Run Tests

```bash
dotnet test
```

### Run the API

```bash
dotnet run --project src/NordicSolutions.Api --launch-profile https
```

### API Endpoints

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | /api/status | Application status |

## Security Objectives

This repository is designed to demonstrate:

- Dependabot alerts and security updates
- Dependency Review
- Secret Scanning
- Push Protection
- CodeQL and code scanning
- Security configurations
- Repository rulesets
- Secure CI/CD pipelines
- Vulnerability remediation

## Disclaimer

This is a fictional training project. It may intentionally contain
security vulnerabilities for educational purposes.

Do not use real credentials, customer data or production secrets
in this repository.