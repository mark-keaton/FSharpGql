# F# Multi-Project GraphQL Library Management System

This is a demonstration F# solution that showcases how to organize a complex application using multiple F# projects with a GraphQL API built using Hot Chocolate.

## 🏗️ Architecture

The solution is organized into four main projects, each with distinct responsibilities:

```
GqlTest/
├── src/
│   ├── Shared/           # Common types, validation, and utilities
│   ├── Domain/           # Business logic, models, and services
│   ├── Infrastructure/   # Data access and repository implementations
│   └── GraphQL/          # Hot Chocolate GraphQL server
└── GqlTest.sln          # Solution file
```

### Project Responsibilities

#### 🔧 **Shared Project**
- **Types.fs**: Common identifier types, validated types (NonEmptyString, Email, etc.)
- **Result.fs**: Enhanced Result type with error handling utilities
- **Validation.fs**: Validation functions and computation expressions

#### 🏢 **Domain Project**
- **Models.fs**: Core business entities (Author, Book, Category, LendingRecord)
- **Services.fs**: Business services and repository interfaces
- **Commands.fs**: Command types and handlers for mutations
- **Queries.fs**: Query types, handlers, and DTOs for GraphQL

#### 💾 **Infrastructure Project**
- **InMemoryRepositories.fs**: In-memory implementations of repository interfaces
- **SampleData.fs**: Sample data generation and seeding

#### 🌐 **GraphQL Project**
- **Types.fs**: GraphQL type definitions and input types
- **Resolvers.fs**: Query and mutation resolvers
- **Schema.fs**: GraphQL schema configuration
- **Program.fs**: ASP.NET Core application bootstrap

## 🚀 Key Features Demonstrated

### F# Language Features
- **Discriminated Unions**: BookStatus, DomainError types
- **Record Types**: All domain models use immutable records
- **Pattern Matching**: Extensive use in business logic and validation
- **Computation Expressions**: Custom validation computation expression
- **Type Safety**: Strongly typed IDs and validated types
- **Functional Composition**: Pipeline operators and function composition

### Architecture Patterns
- **Domain-Driven Design**: Clear separation of domain logic
- **CQRS Pattern**: Separate command and query handlers
- **Repository Pattern**: Abstract data access with interfaces
- **Dependency Injection**: Proper service registration and resolution
- **Result Type**: Functional error handling without exceptions

### GraphQL Integration
- **Hot Chocolate**: F# integration with .NET's leading GraphQL library
- **Type-Safe Resolvers**: F# functions as GraphQL resolvers
- **Union Types**: GraphQL union types for result handling
- **Input Validation**: Domain validation integrated with GraphQL

## 📚 Sample Domain: Library Management

The application implements a library management system with:

- **Authors**: Manage author information with validation
- **Categories**: Book categorization system
- **Books**: Complete book management with status tracking
- **Lending**: Book checkout, return, and reservation system

### Sample Data Included
- 4 Authors (J.K. Rowling, George Orwell, Agatha Christie, Isaac Asimov)
- 5 Categories (Fantasy, Science Fiction, Mystery, Dystopian, Young Adult)
- 8 Books with various statuses (available, checked out, reserved)
- Sample lending records with overdue tracking

## 🛠️ Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [F# support](https://fsharp.org/use/windows/) for your IDE

## 🏃‍♂️ Getting Started

### 1. Clone and Navigate
```bash
cd GqlTest
```

### 2. Restore Dependencies
```bash
dotnet restore
```

### 3. Build the Solution
```bash
dotnet build
```

### 4. Run the GraphQL Server
```bash
cd src/GraphQL
dotnet run
```

The server will start on `http://localhost:5000` with:
- **GraphQL endpoint**: `http://localhost:5000/graphql`
- **GraphQL Playground**: `http://localhost:5000/playground`

## 🎮 Using the GraphQL API

### Sample Queries

#### Get All Books
```graphql
query {
  books {
    id
    title
    isbn
    status
    isAvailable
    pageCount
    publishedDate
  }
}
```

#### Get Author with Books
```graphql
query {
  author(id: "11111111-1111-1111-1111-111111111111") {
    id
    fullName
    email
    biography
  }
  booksByAuthor(authorId: "11111111-1111-1111-1111-111111111111") {
    id
    title
    status
  }
}
```

#### Get Available Books
```graphql
query {
  availableBooks {
    id
    title
    status
    isAvailable
  }
}
```

### Sample Mutations

#### Create a New Author
```graphql
mutation {
  createAuthor(input: {
    firstName: "Brandon"
    lastName: "Sanderson"
    email: "brandon@example.com"
    biography: "American fantasy writer"
    birthDate: "1975-12-19T00:00:00Z"
  }) {
    ... on AuthorSuccess {
      id
      fullName
      email
    }
    ... on AuthorError {
      message
    }
  }
}
```

#### Check Out a Book
```graphql
mutation {
  checkOutBook(input: {
    bookId: "10000000-0000-0000-0000-000000000002"
    borrowerEmail: "reader@example.com"
    dueDate: "2024-02-15T00:00:00Z"
  }) {
    ... on BookSuccess {
      id
      title
      status
      isAvailable
    }
    ... on BookError {
      message
    }
  }
}
```

## 🧪 Testing the Multi-Project Structure

### Build Individual Projects
```bash
# Build shared types
dotnet build src/Shared/

# Build domain logic
dotnet build src/Domain/

# Build infrastructure
dotnet build src/Infrastructure/

# Build GraphQL server
dotnet build src/GraphQL/
```

### Verify Project Dependencies
The dependency graph flows: GraphQL → Infrastructure → Domain → Shared

Each project can only reference projects below it in the hierarchy, ensuring clean separation of concerns.

## 🔍 Exploring the Code

### Key Files to Examine

1. **Domain Models** (`src/Domain/Models.fs`): See F# record types and discriminated unions in action
2. **Validation** (`src/Shared/Validation.fs`): Custom computation expressions for validation
3. **GraphQL Types** (`src/GraphQL/Types.fs`): Hot Chocolate F# integration
4. **Sample Data** (`src/Infrastructure/SampleData.fs`): Functional data generation

### F# Features Highlighted

- **Type Safety**: Impossible to mix up BookId with AuthorId
- **Immutability**: All domain models are immutable by default
- **Pattern Matching**: Elegant handling of different book statuses
- **Functional Composition**: Clean, readable business logic
- **Error Handling**: Railway-oriented programming with Result types

## 🎯 Learning Objectives

This solution demonstrates:

1. **Multi-Project Organization**: How to structure large F# applications
2. **Domain Modeling**: Using F# types to make illegal states unrepresentable
3. **Functional Architecture**: CQRS, repositories, and services in F#
4. **GraphQL Integration**: Building APIs with Hot Chocolate and F#
5. **Dependency Management**: Proper project references and service registration

## 🚀 Next Steps

To extend this solution, consider:

- Adding Entity Framework Core for real database persistence
- Implementing authentication and authorization
- Adding more complex business rules and validations
- Creating a client application (Fable, Blazor, or React)
- Adding unit tests with Expecto or NUnit
- Implementing event sourcing or CQRS with event store

## 📖 Additional Resources

- [F# Documentation](https://docs.microsoft.com/en-us/dotnet/fsharp/)
- [Hot Chocolate GraphQL](https://chillicream.com/docs/hotchocolate)
- [Domain Modeling Made Functional](https://pragprog.com/titles/swdddf/domain-modeling-made-functional/)
- [F# for Fun and Profit](https://fsharpforfunandprofit.com/)

---

**Happy coding with F# and GraphQL! 🎉**
