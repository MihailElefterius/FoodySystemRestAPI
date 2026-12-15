# FoodySystem REST API Automation

## Overview

FoodySystem REST API Automation is a C# API testing project built with **RestSharp** and **NUnit**.

The project automates API requests for managing food records, covering both successful and unsuccessful scenarios. It includes JWT authentication, reusable service methods, response validation, and automated test data cleanup.

## Technologies

- C#
- .NET 10
- RestSharp
- NUnit
- Git and GitHub
- GitHub Actions

## Project Structure

## Project Structure

```text
FoodySystem/
│
├── Tests/
│   └── FoodyTests.cs
│
├── modules/
│   ├── ApiResponseDto.cs
│   ├── AuthDto.cs
│   └── FoodDto.cs
│
├── services/
│   ├── AuthServices.cs
│   └── FoodServices.cs
│
├── .github/
│   └── workflows/
│       └── ciWorkflow.yml
│
├── FoodySystem.csproj
└── ...
```

### Architecture

The project separates authentication, API operations, data models, and test scenarios.

- **AuthServices:** Handles user authentication and JWT token configuration.
- **FoodServices:** Contains reusable methods for sending food-related API requests.
- **DTOs:** Represent request and response data.
- **Tests:** Contain the test scenarios, assertions, and test data management.

The authenticated `RestClient` is passed to `FoodServices` through its constructor.

## Test Coverage

The automated tests cover the following scenarios:

| Operation | Scenario | Expected Status |
|---|---|---|
| Create Food | Valid food data | 201 Created |
| Create Food | Invalid or empty data | 400 Bad Request |
| Edit Food | Existing food record | 200 OK |
| Edit Food | Non-existing food record | 404 Not Found |
| Get All Foods | Retrieve food records | 200 OK |
| Delete Food | Existing food record | 200 OK |
| Delete Food | Invalid food ID | 400 Bad Request |

## Authentication

The API uses JWT authentication.

Authentication credentials and the API base URL are supplied through environment variables rather than being stored directly in the source code.

Required environment variables:

BASEURL_API
API_USERNAME
API_PASSWORD


## Running the Tests

1. Clone the repository.
2. Open the project in JetBrains Rider or Visual Studio.
3. Configure the required environment variables.
4. Restore NuGet dependencies.
5. Run the tests using the test runner or terminal.

Run from the project directory:

dotnet restore
dotnet build
dotnet test


## Test Data Cleanup

Tests that create food records use the returned food ID to delete their records after execution.

Cleanup is handled using `try/finally` blocks to ensure that test data is removed even when an assertion fails.

This helps prevent unnecessary data accumulation in the API.

## Continuous Integration

The project uses **GitHub Actions** to automate the build and test process.

The workflow:

1. Checks out the repository.
2. Sets up the .NET SDK.
3. Restores dependencies.
4. Builds the project.
5. Executes the NUnit test suite.

API configuration and authentication credentials are supplied through GitHub Actions repository secrets.

## Purpose

This project was developed to practise and demonstrate:

- REST API automation using C# and RestSharp.
- HTTP methods and status code validation.
- JWT authentication.
- Object-oriented programming and separation of responsibilities.
- DTO-based request and response handling.
- Positive and negative testing.
- Test data cleanup.
- Continuous Integration with GitHub Actions.
