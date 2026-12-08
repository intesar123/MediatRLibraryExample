
Solution Structure & Package Setup

Clean Architecture separates concerns so that inner layers have no dependencies on outer layers:

• Domain Layer (YourApp.Domain). Contains entities, value objects, and repository interfaces. (No MediatR dependency needed unless dispatching Domain Events directly from entities).

• Application Layer (YourApp.Application). Contains use cases (Commands/Queries), DTOs, and interfaces. Install MediatR 

dotnet add YourApp.Application package MediatR

(Note: In MediatR v12+, dependency injection extensions are built into the core MediatR package.)

• Infrastructure Layer (YourApp.Infrastructure). Implements repository and external service interfaces defined in inner layers.

• Presentation Layer (YourApp.WebApi). Contains Controllers or Minimal APIs that receive HTTP requests and pass them to MediatR.