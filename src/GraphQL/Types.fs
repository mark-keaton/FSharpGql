namespace GraphQL

open System
open HotChocolate
open HotChocolate.Types
open Domain
open Domain.QueryHelpers

/// GraphQL Author type
[<ObjectType("Author")>]
type AuthorType() =
    [<GraphQLName("id")>]
    member _.Id(author: AuthorDto) = author.Id
    
    [<GraphQLName("firstName")>]
    member _.FirstName(author: AuthorDto) = author.FirstName
    
    [<GraphQLName("lastName")>]
    member _.LastName(author: AuthorDto) = author.LastName
    
    [<GraphQLName("fullName")>]
    member _.FullName(author: AuthorDto) = author.FullName
    
    [<GraphQLName("email")>]
    member _.Email(author: AuthorDto) = author.Email
    
    [<GraphQLName("biography")>]
    member _.Biography(author: AuthorDto) = author.Biography
    
    [<GraphQLName("birthDate")>]
    member _.BirthDate(author: AuthorDto) = author.BirthDate
    
    [<GraphQLName("createdAt")>]
    member _.CreatedAt(author: AuthorDto) = author.CreatedAt

/// GraphQL Category type
[<ObjectType("Category")>]
type CategoryType() =
    [<GraphQLName("id")>]
    member _.Id(category: CategoryDto) = category.Id
    
    [<GraphQLName("name")>]
    member _.Name(category: CategoryDto) = category.Name
    
    [<GraphQLName("description")>]
    member _.Description(category: CategoryDto) = category.Description
    
    [<GraphQLName("createdAt")>]
    member _.CreatedAt(category: CategoryDto) = category.CreatedAt

/// GraphQL Book type
[<ObjectType("Book")>]
type BookType() =
    [<GraphQLName("id")>]
    member _.Id(book: BookDto) = book.Id
    
    [<GraphQLName("title")>]
    member _.Title(book: BookDto) = book.Title
    
    [<GraphQLName("isbn")>]
    member _.ISBN(book: BookDto) = book.ISBN
    
    [<GraphQLName("authorIds")>]
    member _.AuthorIds(book: BookDto) = book.AuthorIds
    
    [<GraphQLName("categoryIds")>]
    member _.CategoryIds(book: BookDto) = book.CategoryIds
    
    [<GraphQLName("publishedDate")>]
    member _.PublishedDate(book: BookDto) = book.PublishedDate
    
    [<GraphQLName("pageCount")>]
    member _.PageCount(book: BookDto) = book.PageCount
    
    [<GraphQLName("description")>]
    member _.Description(book: BookDto) = book.Description
    
    [<GraphQLName("status")>]
    member _.Status(book: BookDto) = book.Status
    
    [<GraphQLName("isAvailable")>]
    member _.IsAvailable(book: BookDto) = book.IsAvailable
    
    [<GraphQLName("isOverdue")>]
    member _.IsOverdue(book: BookDto) = book.IsOverdue
    
    [<GraphQLName("createdAt")>]
    member _.CreatedAt(book: BookDto) = book.CreatedAt
    
    [<GraphQLName("updatedAt")>]
    member _.UpdatedAt(book: BookDto) = book.UpdatedAt

/// GraphQL LendingRecord type
[<ObjectType("LendingRecord")>]
type LendingRecordType() =
    [<GraphQLName("bookId")>]
    member _.BookId(record: LendingRecordDto) = record.BookId
    
    [<GraphQLName("borrowerEmail")>]
    member _.BorrowerEmail(record: LendingRecordDto) = record.BorrowerEmail
    
    [<GraphQLName("checkedOutDate")>]
    member _.CheckedOutDate(record: LendingRecordDto) = record.CheckedOutDate
    
    [<GraphQLName("dueDate")>]
    member _.DueDate(record: LendingRecordDto) = record.DueDate
    
    [<GraphQLName("returnedDate")>]
    member _.ReturnedDate(record: LendingRecordDto) = record.ReturnedDate
    
    [<GraphQLName("isOverdue")>]
    member _.IsOverdue(record: LendingRecordDto) = record.IsOverdue

/// Input types for mutations
[<InputObjectType("CreateAuthorInput")>]
type CreateAuthorInput() =
    [<GraphQLName("firstName")>]
    member val FirstName = "" with get, set
    
    [<GraphQLName("lastName")>]
    member val LastName = "" with get, set
    
    [<GraphQLName("email")>]
    member val Email: string option = None with get, set
    
    [<GraphQLName("biography")>]
    member val Biography: string option = None with get, set
    
    [<GraphQLName("birthDate")>]
    member val BirthDate: DateTime option = None with get, set

[<InputObjectType("UpdateAuthorInput")>]
type UpdateAuthorInput() =
    [<GraphQLName("id")>]
    member val Id = "" with get, set
    
    [<GraphQLName("firstName")>]
    member val FirstName = "" with get, set
    
    [<GraphQLName("lastName")>]
    member val LastName = "" with get, set
    
    [<GraphQLName("email")>]
    member val Email: string option = None with get, set
    
    [<GraphQLName("biography")>]
    member val Biography: string option = None with get, set
    
    [<GraphQLName("birthDate")>]
    member val BirthDate: DateTime option = None with get, set

[<InputObjectType("CreateCategoryInput")>]
type CreateCategoryInput() =
    [<GraphQLName("name")>]
    member val Name = "" with get, set
    
    [<GraphQLName("description")>]
    member val Description: string option = None with get, set

[<InputObjectType("UpdateCategoryInput")>]
type UpdateCategoryInput() =
    [<GraphQLName("id")>]
    member val Id = "" with get, set
    
    [<GraphQLName("name")>]
    member val Name = "" with get, set
    
    [<GraphQLName("description")>]
    member val Description: string option = None with get, set

[<InputObjectType("CreateBookInput")>]
type CreateBookInput() =
    [<GraphQLName("title")>]
    member val Title = "" with get, set
    
    [<GraphQLName("isbn")>]
    member val ISBN = "" with get, set
    
    [<GraphQLName("authorIds")>]
    member val AuthorIds: string list = [] with get, set
    
    [<GraphQLName("categoryIds")>]
    member val CategoryIds: string list = [] with get, set
    
    [<GraphQLName("publishedDate")>]
    member val PublishedDate = DateTime.MinValue with get, set
    
    [<GraphQLName("pageCount")>]
    member val PageCount = 0 with get, set
    
    [<GraphQLName("description")>]
    member val Description: string option = None with get, set

[<InputObjectType("UpdateBookInput")>]
type UpdateBookInput() =
    [<GraphQLName("id")>]
    member val Id = "" with get, set
    
    [<GraphQLName("title")>]
    member val Title = "" with get, set
    
    [<GraphQLName("isbn")>]
    member val ISBN = "" with get, set
    
    [<GraphQLName("authorIds")>]
    member val AuthorIds: string list = [] with get, set
    
    [<GraphQLName("categoryIds")>]
    member val CategoryIds: string list = [] with get, set
    
    [<GraphQLName("publishedDate")>]
    member val PublishedDate = DateTime.MinValue with get, set
    
    [<GraphQLName("pageCount")>]
    member val PageCount = 0 with get, set
    
    [<GraphQLName("description")>]
    member val Description: string option = None with get, set

[<InputObjectType("CheckOutBookInput")>]
type CheckOutBookInput() =
    [<GraphQLName("bookId")>]
    member val BookId = "" with get, set
    
    [<GraphQLName("borrowerEmail")>]
    member val BorrowerEmail = "" with get, set
    
    [<GraphQLName("dueDate")>]
    member val DueDate = DateTime.MinValue with get, set

[<InputObjectType("ReturnBookInput")>]
type ReturnBookInput() =
    [<GraphQLName("bookId")>]
    member val BookId = "" with get, set

[<InputObjectType("ReserveBookInput")>]
type ReserveBookInput() =
    [<GraphQLName("bookId")>]
    member val BookId = "" with get, set
    
    [<GraphQLName("reserverEmail")>]
    member val ReserverEmail = "" with get, set

/// Error type for GraphQL responses
[<ObjectType("Error")>]
type ErrorType() =
    [<GraphQLName("message")>]
    member _.Message(error: string) = error


/// Helper functions to convert domain errors to GraphQL errors
module ErrorHelpers =
    open Shared
    
    let domainErrorToString (error: DomainError) =
        match error with
        | ValidationError msg -> $"Validation Error: {msg}"
        | NotFoundError msg -> $"Not Found: {msg}"
        | DuplicateError msg -> $"Duplicate: {msg}"
        | BusinessRuleViolation msg -> $"Business Rule Violation: {msg}"
