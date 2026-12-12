# StorySpoil API Automation Framework

A C# API automation framework built with **RestSharp** and **NUnit** for testing the StorySpoil REST API.

The framework provides reusable API service layers, JWT authentication handling, DTO-based request and response serialization, and automated test coverage for story spoiler management.

It validates CRUD operations, authentication behavior, and negative scenarios. GitHub Actions provides continuous integration through automated builds and test execution.

## Technologies

- **C# / .NET 10** - Programming language and runtime.
- **RestSharp** - HTTP client library for sending API requests and handling responses.
- **NUnit** - Test framework for organizing and executing automated tests.
- **JWT Authentication** - Token-based authentication for protected API endpoints.
- **GitHub Actions** - Continuous integration workflow.

## API Under Test

StorySpoil is a RESTful API for creating, managing, and retrieving story spoilers.

| Resource | URL |
|---|---|
| Web Application | http://144.91.123.158:100 |
| API Base URL | http://144.91.123.158:100/api |
| Swagger Documentation | http://144.91.123.158:100/swagger/index.html |

## Project Structure

```text
StorySpoil/
│
├── StorySpoil/
│   ├── Models/
│   │   ├── ApiResponseDto.cs
│   │   ├── AuthDto.cs
│   │   └── StoryDto.cs
│   │
│   ├── Services/
│   │   ├── AuthServices.cs
│   │   └── StorySpoilRestServices.cs
│   │
│   └── ...
│
├── StorySpoil.Tests/
│   └── StorySpoilTests.cs
│
├── .github/
│   └── workflows/
│       └── ci.yml
│
├── .gitignore
└── StorySpoil.slnx
```

## Authentication

The API requires JWT authentication for all story spoiler operations.

Authentication is managed by `AuthServices`:

1. Sends a POST request to `/api/User/Authentication` using the supplied credentials.
2. Deserializes the authentication response.
3. Extracts the JWT access token.
4. Configures an authenticated `RestClient` using `JwtAuthenticator`.

The framework also supports creating an unauthenticated `RestClient`, allowing tests to verify that protected endpoints reject requests without valid authentication.

`StorySpoilRestServices` receives a `RestClient` through its constructor and uses it to execute API operations.

### Environment Variables

The API configuration and credentials are supplied through environment variables rather than hardcoded into the source code.

| Variable | Description |
|---|---|
| `API_BASEURL` | Base URL of the StorySpoil API |
| `API_USERNAME` | Existing StorySpoil account username |
| `API_PASSWORD` | Existing StorySpoil account password |

For local execution, configure these variables in your development environment.

For GitHub Actions, configure the required credentials as repository secrets and expose them to the workflow as environment variables.

## Automated Test Coverage

The framework covers successful operations and negative scenarios.

| Test Scenario | Expected Status Code |
|---|---:|
| Create a story spoiler | 201 Created |
| Edit an existing story spoiler | 200 OK |
| Retrieve all story spoilers | 200 OK |
| Delete an existing story spoiler | 200 OK |
| Create a story without required fields | 400 Bad Request |
| Edit a non-existing story spoiler | 404 Not Found |
| Delete a non-existing story spoiler | 400 Bad Request |
| Create a story without authentication | 401 Unauthorized |
| Edit a story without authentication | 401 Unauthorized |
| Retrieve stories without authentication | 401 Unauthorized |
| Delete a story without authentication | 401 Unauthorized |

Authentication service tests cover successful and unsuccessful authentication attempts.

The tests validate HTTP status codes, response messages, and relevant response data. Test-created resources are cleaned up to reduce test data pollution and support independent test execution.

## Running the Framework

### Prerequisites

- .NET 10 SDK
- Visual Studio or another .NET-compatible IDE
- A valid StorySpoil account
- Access to the StorySpoil API

### Clone the Repository

```bash
git clone https://github.com/MihailElefterius/StorySpoil.git
```

### Configure Environment Variables

Set the following environment variables:

```text
API_BASEURL=http://144.91.123.158:100
API_USERNAME=your_username
API_PASSWORD=your_password
