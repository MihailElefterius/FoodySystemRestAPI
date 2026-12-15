# FoodySystem REST API Automation

## Overview

FoodySystem REST API Automation is a C# test automation project built using **RestSharp** and **NUnit**.

The project validates REST API functionality for managing food records, covering both successful and unsuccessful scenarios. It includes JWT authentication, reusable API service methods, response validation, and automated test data cleanup.

## Technologies

- C#
- .NET 10
- RestSharp
- NUnit
- Git and GitHub
- GitHub Actions

## Project Structure

```text
FoodySystem/
│
├── Tests/
│   ├── FoodyTests.cs
│   └── AuthenticationServicesTests.cs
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

## Architecture

The project follows a separation of responsibilities to keep API operations, authentication, data models, and test scenarios organized.

- **AuthServices:** Handles user authentication, JWT token retrieval, and authenticated or unauthenticated RestClient configuration.
- **FoodServices:** Provides reusable methods for sending food-related API requests.
- **DTOs:** Represent API request and response data structures and support JSON serialization and deserialization.
- **Tests:** Contain automated test scenarios, assertions, and test data management.

The authenticated `RestClient` is injected into `FoodServices` through its constructor, allowing API operations to reuse the configured client.

## Test Coverage

The test suite covers positive and negative API scenarios.

| Operation | Scenario | Expected Result |
|---|---|---|
| Authentication | Valid credentials | 200 OK |
| Authentication | Invalid credentials | Unsuccessful response and exception |
| Authorization | Request without JWT | 401 Unauthorized |
| Create Food | Valid food data | 201 Created |
| Create Food | Invalid or empty data | 400 Bad Request |
| Edit Food | Existing food record | 200 OK |
| Edit Food | Non-existing food record | 404 Not Found |
| Get All Foods | Retrieve food records | 200 OK |
| Delete Food | Existing food record | 200 OK |
|
