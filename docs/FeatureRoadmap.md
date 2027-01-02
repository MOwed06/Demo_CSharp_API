# BigBooks Feature Roadmap

The goal is to grow BigBooks from an API into a small full application with a Blazor UI and Playwright UI tests. BigBooks is a demonstration project. It is not intended for deployment.

Items are listed in priority order. Expand unit test coverage.

<br>

## Priorities

1. Run the API in a Docker container
   - one command starts the API with seeded data
   - a new container always starts from the original seeded data
1. Save changes to a book description when a book is updated
1. Prevent deactivated users from logging in
1. Reject a repeated purchase confirmation, so that a purchase cannot be submitted twice
1. Require authentication for `GET /api/users`
   - return status 401 when no token is provided
1. Allow Swagger to call endpoints that require authentication
1. Return money values as numbers
   - Price and Wallet are currently returned as formatted text, such as "$11.19"
1. Add missing details to list responses
   - price and stock status in the book list
   - book title in the transaction list
1. Populate BigBooks.db with a larger set of data, then retire DataMaker
   - replace the random values in the integration tests with fixed values
   - remove the DataMaker project
1. Add `GET /api/books`
   - optional genre and author filters
   - pagination: page number, page size, total count
1. Use one error format (ProblemDetails) for all failed requests
   - return status 500, rather than 400, for unexpected errors
1. Move the DTOs to a shared project, so that the UI can reuse them
1. Add Blazor UI with login
   - separate WebAssembly project which calls the API with the user's token
1. Run the API and UI together with Docker Compose
1. Add Playwright test project
   - page objects and login tests
   - save a trace when a test fails
1. Add UI to browse books, with Playwright tests
   - list books, with filters for genre and author
   - select a book to view its details and customer reviews
1. Add UI to purchase a book, with Playwright tests
   - customer selects a quantity, confirms the purchase, and sees the updated wallet and transaction list
   - tests include successful and insufficient funds scenarios
1. Add UI for account administration, with Playwright tests
   - Admin user can list, view, add, and deactivate accounts
   - tests confirm that these pages are not available to a Customer user
1. Improve project presentation
   - allow a reviewer to understand the project without running it
   - add README screenshots, build badge, architecture notes, and demo steps
1. Add refund transaction
   - store the transaction type, which is currently inferred from the amount
   - record which purchase is refunded, so that it cannot be refunded twice
1. Add transactions for account creation, deactivation, and reactivation
   - requires the stored transaction type
1. Delete account
   - delete the user's transactions
   - modify the user's book reviews to become Anonymous
1. Apply pagination to the remaining list responses

<br>

## Design Decisions

| Decision | Reason |
|---|---|
| Blazor WebAssembly, as a standalone project | API calls come from the browser, so Playwright can intercept them |
| Playwright for .NET | Same language and tooling as the existing xUnit projects |
| Playwright before the main UI features | Each UI feature is delivered with its own tests |
| Containers for demonstration, `dotnet run` for daily development | Keeps debugging simple. Playwright tests can target either |
| Keep SQLite | The seeded file is easy to reset, and there is no database server to run |
| Integration tests are run manually | They differ in kind from the unit tests, which run on every pull request |

<br>

## Implementation Notes

- Containers
  - Resources/BigBooks.db is not published by default. It must be copied into the image.
  - The container user needs write access to the Resources and logs folders.
  - Swagger is only enabled when ASPNETCORE_ENVIRONMENT is Development.
  - Containers use HTTP only.
- Blazor WebAssembly runs in the browser, so it cannot use a Docker Compose service name as the API address.

<br>

## Out of Scope

- Deployment and production secret handling
- Release build, or automated builds that run the integration tests
- Kubernetes
- Dev containers
- Replacement of SQLite

<br>

## Completed

- Upgrade to .NET 10
- Integration tests use SQLite in-memory mode, with foreign keys enforced
