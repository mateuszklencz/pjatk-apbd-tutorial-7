# Mini Helpdesk

## How to run the application
1. Navigate to the `MiniHelpdesk` directory.
2. Run `dotnet run`.
3. Open the URL shown in the console in your browser.

## How to run the tests
1. Navigate to the `MiniHelpdesk.Tests` directory.
2. Run `dotnet test`.

## Which database 
I used SQLite. The database file `app.db` is automatically created on startup using EF Core. This requires no extra setup.

## Where the middleware is
The custom middleware is located in `MiniHelpdesk/Middleware/RequestTimingMiddleware.cs` and registered in `Program.cs`.

## Where the transaction is
The transaction is located in the service layer: `MiniHelpdesk/Services/TicketService.cs` inside the `CreateTicketWithCommentAsync` method.

## Where the tests are
The unit tests are located in `MiniHelpdesk.Tests/TicketServiceTests.cs`.

## Answers to Questions

1. **Why does middleware order in `Program.cs` matter?**
   Middleware forms a pipeline. The order determines when each piece of code executes during the request and response phases. For example, exception handling must be early to catch errors from later middlewares, and routing must happen before endpoints are executed.

2. **What is the difference between `app.Use` and `app.Run`?**
   `app.Use` adds middleware that can call the next middleware in the pipeline using the `next` delegate. `app.Run` adds a terminal middleware that short-circuits the pipeline and does not call any subsequent middleware.

3. **Why should the controller not contain all application logic?**
   To maintain separation of concerns. The controller's job is strictly to handle HTTP requests, validate input, and return HTTP responses. Business rules belong in a Service layer so they can be reused and tested independently of ASP.NET Core HTTP concerns.

4. **What does a unit test of the Service layer give us?**
   It allows us to test the core business logic (e.g., validations, state changes) in isolation, quickly, and without needing to set up a real database or web server.

5. **What should happen if saving the ticket succeeds, but saving the comment fails?**
   Due to the database transaction, the entire operation should be rolled back. This ensures data consistency so that there is never a ticket in the database without its mandatory first comment.
