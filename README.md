# BigBookStore

<br>

## Purpose

The BigBooks.API project implements a simple API for a hypothetical on-line book store. This exists to showcase some of my capabilities with C# and test automation (xUnit).

I will continue to evolve this project as my bandwidth allows. I will keep the main branch in an operational state. (I make no promises about the dev branch.)

<br>

## Repo Elements

1. src/BigBooks.API

1. test/PostmanCollection

1. test/BigBooks.UnitTest

1. test/BigBooks.IntegrationTest

1. test/DataMaker

<br>

### BigBooks.API

- The project leverages a typical Web API pattern.
  - Controller layer is intentionally light-weight
  - Provider layer resolves data transformation and db interactions
  - Dto objects exchanged with controllers
  - Simplified token authorization

- AccountsController vs UsersController
  - Under-the-Hood, both the AccountsController and UsersController leverage the UsersProvider
  - As implemented, these controllers differ by authorization
    - Only an admin user (with "AccountsAccess) may globally view/add/modify Accounts
    - Any user my view their own User details via the UsersController

- Intentional complexities
  - The following object must possess valid Guid:
    - AccountDepositDto.Confirmation
    - BookAddUpdateDto.Isbn
    - PurchaseRequestDto.TransactionConfirmation
  - UserAddUpdateDto.UserEmail must a unique, valid email

- Error handling
  - By design (for testing), failed API requests will return the error content in the message body

- SQLite database, Resources/BigBooks.db

<br>

### PostmanCollection

- This Postman collection holds pre-defined API calls to demonstrate operation of BigBooks.API
- Since the BigBooks.API leverages authentication tokens, the Postman AuthenticationRequest must precede other API requests.
  - The AuthenticationRequest will save the response token to a Postman variable which is then used in the header of subsequent requests.
  - Example user with Customer Role: Bella.Barnes@demo.com
  - Example user with Admin Role: Clark.Kent@demo.com

<br>

### BigBooks.UnitTest

- xUnit tests of project elements exercised in isolation.
  - Authentication
  - Providers
  - Models
- InMemory DbContext created for each test case.
  - Refer to BookStoreTest.cs constructor

<br>

### BigBooks.IntegrationTest

- xunit project demonstrating end-to-end message scenarios leveraging a SQLite in-memory database and a WebApplicationFactory design pattern.
- These tests differ in kind from the unit tests. They exercise every layer of the API, from HTTP request to a real SQL engine which enforces foreign keys.
  - By contrast, the unit tests call individual classes directly, so they do not cover routing, authorization policies, or database rules such as foreign keys.
  - Each test creates its own database from the seed data of BigBookDbContext.cs. Resources/BigBooks.db is not used.
- This example is significant not for the coverage it provides (which is small), but rather for the manner of test execution.
  - BigBookWebAppFactory.cs, ConfigureWebHost() adjusts the service and configuration of the source WebApplication to spawn an internal, temporary TestServer for testing.
  - The HttpRequests of MessageTest.cs target the TestServer to exercise system-level behaviors of the source project.
- The integration tests must be run manually. They are not part of the GitHub Actions build, which only runs the unit tests.
  - The integration tests could potentially include slower-running tests, which ideally would be executed only by a release build.
- To run the integration tests, execute the following from the repo root (requires the .NET 10 SDK):

  ```
  dotnet test test/BigBooks.IntegrationTest --logger "console;verbosity=detailed"
  ```

<br>

### DataMaker

- Temporary utility which generates random, pseudo-meaningful data, such as names, sentences, and prices.
- Its purpose is to help populate Resources/BigBooks.db with a larger set of data.
  - DataMaker only generates values. It does not write to the database.
- Currently, it is only used by BigBooks.IntegrationTest, to define a new book.
- DataMaker will be retired once BigBooks.db is sufficiently populated.

<br>

### Feature Roadmap

Planned improvements are listed in [FeatureRoadmap.md](docs/FeatureRoadmap.md).

<br>

## Demo Sequence

- From command prompt, navigate to ../Demo_CSharp_API/src/BigBooks.API
- Execute `dotnet run --launch-profile https`
- Swagger is available at https://localhost:7119/swagger
  - Swagger is primarily intended to show the endpoint definitions. Use Postman to exercise the API.
- Use Postman to interact with BigBooks API
  - Authentication required for most API (refer to BigBooks/Authentication/POST Auth_Customer)
