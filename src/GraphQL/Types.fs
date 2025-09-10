namespace GraphQL

open System
open System.Threading.Tasks
open HotChocolate
open HotChocolate.Types
open Domain
open Domain.QueryHelpers
open Shared

/// GraphQL Author type extensions for nested resolvers
[<ExtendObjectType("AuthorDto")>]
type AuthorTypeExtensions() =
    /// Nested resolver for books by this author
    [<GraphQLName("books")>]
    member _.Books([<Parent>] author: AuthorDto, [<Service>] queryHandlers: QueryHandlers) : Task<BookDto list> = 
        async {
            match Guid.TryParse(author.Id) with
            | true, guid ->
                let! books = queryHandlers.HandleGetBooksByAuthor({ AuthorId = AuthorId guid })
                return books |> List.map bookToDto
            | false, _ -> return []
        } |> Async.StartAsTask

/// GraphQL Book type extensions for nested resolvers
[<ExtendObjectType("BookDto")>]
type BookTypeExtensions() =
    /// Nested resolver for authors of this book
    [<GraphQLName("authors")>]
    member _.Authors([<Parent>] book: BookDto, [<Service>] queryHandlers: QueryHandlers) : Task<AuthorDto list> = 
        async {
            let authorTasks = 
                book.AuthorIds 
                |> List.map (fun authorId ->
                    async {
                        match Guid.TryParse(authorId) with
                        | true, guid ->
                            let! result = queryHandlers.HandleGetAuthorById({ Id = AuthorId guid })
                            match result with
                            | Ok author -> return Some (authorToDto author)
                            | Error _ -> return None
                        | false, _ -> return None
                    })
            
            let! authors = Async.Parallel authorTasks
            return authors |> Array.choose id |> Array.toList
        } |> Async.StartAsTask
    
    /// Nested resolver for categories of this book
    [<GraphQLName("categories")>]
    member _.Categories([<Parent>] book: BookDto, [<Service>] queryHandlers: QueryHandlers) : Task<CategoryDto list> = 
        async {
            let categoryTasks = 
                book.CategoryIds 
                |> List.map (fun categoryId ->
                    async {
                        match Guid.TryParse(categoryId) with
                        | true, guid ->
                            let! result = queryHandlers.HandleGetCategoryById({ Id = CategoryId guid })
                            match result with
                            | Ok category -> return Some (categoryToDto category)
                            | Error _ -> return None
                        | false, _ -> return None
                    })
            
            let! categories = Async.Parallel categoryTasks
            return categories |> Array.choose id |> Array.toList
        } |> Async.StartAsTask

/// GraphQL Category type extensions for nested resolvers
[<ExtendObjectType("CategoryDto")>]
type CategoryTypeExtensions() =
    /// Nested resolver for books in this category
    [<GraphQLName("books")>]
    member _.Books([<Parent>] category: CategoryDto, [<Service>] queryHandlers: QueryHandlers) : Task<BookDto list> = 
        async {
            match Guid.TryParse(category.Id) with
            | true, guid ->
                let! books = queryHandlers.HandleGetBooksByCategory({ CategoryId = CategoryId guid })
                return books |> List.map bookToDto
            | false, _ -> return []
        } |> Async.StartAsTask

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
    
    /// Nested resolver for books in this category
    [<GraphQLName("books")>]
    member _.Books(category: CategoryDto, [<Service>] queryHandlers: QueryHandlers) : Task<BookDto list> = 
        async {
            match Guid.TryParse(category.Id) with
            | true, guid ->
                let! books = queryHandlers.HandleGetBooksByCategory({ CategoryId = CategoryId guid })
                return books |> List.map bookToDto
            | false, _ -> return []
        } |> Async.StartAsTask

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
    
    /// Nested resolver for authors
    [<GraphQLName("authors")>]
    member _.Authors(book: BookDto, [<Service>] queryHandlers: QueryHandlers) : Task<AuthorDto list> = 
        async {
            let authorTasks = 
                book.AuthorIds 
                |> List.map (fun authorId ->
                    async {
                        match Guid.TryParse(authorId) with
                        | true, guid ->
                            let! result = queryHandlers.HandleGetAuthorById({ Id = AuthorId guid })
                            match result with
                            | Ok author -> return Some (authorToDto author)
                            | Error _ -> return None
                        | false, _ -> return None
                    })
            
            let! authors = Async.Parallel authorTasks
            return authors |> Array.choose id |> Array.toList
        } |> Async.StartAsTask
    
    /// Nested resolver for categories
    [<GraphQLName("categories")>]
    member _.Categories(book: BookDto, [<Service>] queryHandlers: QueryHandlers) : Task<CategoryDto list> = 
        async {
            let categoryTasks = 
                book.CategoryIds 
                |> List.map (fun categoryId ->
                    async {
                        match Guid.TryParse(categoryId) with
                        | true, guid ->
                            let! result = queryHandlers.HandleGetCategoryById({ Id = CategoryId guid })
                            match result with
                            | Ok category -> return Some (categoryToDto category)
                            | Error _ -> return None
                        | false, _ -> return None
                    })
            
            let! categories = Async.Parallel categoryTasks
            return categories |> Array.choose id |> Array.toList
        } |> Async.StartAsTask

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
