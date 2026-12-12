# StorySpoil API Automation Framework

A C# API automation framework built with RestSharp and NUnit for testing the StorySpoil REST API.

The framework provides reusable API service layers, JWT authentication handling, DTO-based request and response serialization, and automated test coverage for story spoiler management.

It validates core CRUD operations and negative scenarios, with GitHub Actions providing continuous integration through automated builds and test execution.

## Technologies

- **C# / .NET 10** - Programming language and runtime.
- **RestSharp** - HTTP client library for sending API requests.
- **NUnit** - Test framework for organizing and executing automated tests.
- **JWT Authentication** - Token-based authentication for protected API endpoints.
- **GitHub Actions** - Continuous integration workflow.

## API Under Test

StorySpoil is a RESTful API for creating, managing and retrieving story spoilers.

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

Authentication is handled by `AuthServices`:

1. Send a POST request to `/api/User/Authentication` with valid user credentials.
2. Deserialize the authentication response.
3. Extract the JWT access token.
4. Configure a RestClient with `JwtAuthenticator`.
5. Inject the authenticated RestClient into `StorySpoilRestServices`.

Credentials and API configuration are supplied through environment variables rather than being hardcoded into the source code.

### Environment Variables

| Variable | Description |
|---|---|
| `API_BASEURL` | Base URL of the StorySpoil API |
| `API_USERNAME` | Existing StorySpoil account username |
| `API_PASSWORD` | Existing StorySpoil account password |

For local execution, configure these variables in your development environment.

For GitHub Actions, configure them as repository secrets.

## Automated Test Coverage

The framework covers the following API scenarios:

| Test Scenario | Expected Status Code |
|---|---:|
| Create a story spoiler | 201 Created |
| Edit an existing story spoiler | 200 OK |
| Retrieve all story spoilers | 200 OK |
| Delete an existing story spoiler | 200 OK |
| Create a story without required fields | 400 Bad Request |
| Edit a non-existing story spoiler | 404 Not Found |
| Delete a non-existing story spoiler | 400 Bad Request |

The tests validate HTTP status codes and relevant response data, including story identifiers and API response messages.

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
```

Replace the credential placeholders with your own account details.

### Restore Dependencies

```bash
dotnet restore StorySpoil.slnx
```

### Build the Solution

```bash
dotnet build StorySpoil.slnx
```

### Execute the Tests

```bash
dotnet test StorySpoil.slnx
```

## Continuous Integration

The project uses GitHub Actions to automate the build and test process.

The workflow is located at:

`.github/workflows/ci.yml`

It is triggered whenever code is pushed to the `main` branch.

The workflow performs the following steps:

1. Checks out the repository.
2. Installs the required .NET SDK.
3. Restores NuGet dependencies.
4. Builds the solution.
5. Executes the NUnit test suite.

API credentials are supplied through GitHub Secrets, keeping sensitive information outside the repository.

