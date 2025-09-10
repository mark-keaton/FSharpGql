namespace GraphQL

open System
open System.Threading.Tasks
open HotChocolate
open HotChocolate.Types
open Domain
open Domain.QueryHelpers
open Domain.Commands
open Infrastructure
open Shared

/// Query resolvers
[<ObjectType("Query")>]
type QueryResolvers() =
    
    /// Author queries
    [<GraphQLName("authors")>]
    member _.GetAllAuthors([<Service>] queryHandlers: QueryHandlers) : Task<AuthorDto list> = 
        async {
            let! authors = queryHandlers.HandleGetAllAuthors()
            return authors |> List.map authorToDto
        } |> Async.StartAsTask
    
    [<GraphQLName("author")>]
    member _.GetAuthorById([<Service>] queryHandlers: QueryHandlers, id: string) : Task<AuthorDto option> = 
        async {
            match Guid.TryParse(id) with
            | true, guid ->
                let authorId = AuthorId guid
                let! result = queryHandlers.HandleGetAuthorById({ Id = authorId })
                match result with
                | Ok author -> return Some (authorToDto author)
                | Error _ -> return None
            | false, _ -> return None
        } |> Async.StartAsTask
    
    /// Category queries
    [<GraphQLName("categories")>]
    member _.GetAllCategories([<Service>] queryHandlers: QueryHandlers) : Task<CategoryDto list> = 
        async {
            let! categories = queryHandlers.HandleGetAllCategories()
            return categories |> List.map categoryToDto
        } |> Async.StartAsTask
    
    [<GraphQLName("category")>]
    member _.GetCategoryById([<Service>] queryHandlers: QueryHandlers, id: string) : Task<CategoryDto option> = 
        async {
            match Guid.TryParse(id) with
            | true, guid ->
                let categoryId = CategoryId guid
                let! result = queryHandlers.HandleGetCategoryById({ Id = categoryId })
                match result with
                | Ok category -> return Some (categoryToDto category)
                | Error _ -> return None
            | false, _ -> return None
        } |> Async.StartAsTask
    
    /// Book queries
    [<GraphQLName("books")>]
    member _.GetAllBooks([<Service>] queryHandlers: QueryHandlers) : Task<BookDto list> = 
        async {
            let! books = queryHandlers.HandleGetAllBooks()
            return books |> List.map bookToDto
        } |> Async.StartAsTask
    
    [<GraphQLName("book")>]
    member _.GetBookById([<Service>] queryHandlers: QueryHandlers, id: string) : Task<BookDto option> = 
        async {
            match Guid.TryParse(id) with
            | true, guid ->
                let bookId = BookId guid
                let! result = queryHandlers.HandleGetBookById({ Id = bookId })
                match result with
                | Ok book -> return Some (bookToDto book)
                | Error _ -> return None
            | false, _ -> return None
        } |> Async.StartAsTask
    
    [<GraphQLName("booksByAuthor")>]
    member _.GetBooksByAuthor([<Service>] queryHandlers: QueryHandlers, authorId: string) : Task<BookDto list> = 
        async {
            match Guid.TryParse(authorId) with
            | true, guid ->
                let authorId = AuthorId guid
                let! books = queryHandlers.HandleGetBooksByAuthor({ AuthorId = authorId })
                return books |> List.map bookToDto
            | false, _ -> return []
        } |> Async.StartAsTask
    
    [<GraphQLName("booksByCategory")>]
    member _.GetBooksByCategory([<Service>] queryHandlers: QueryHandlers, categoryId: string) : Task<BookDto list> = 
        async {
            match Guid.TryParse(categoryId) with
            | true, guid ->
                let categoryId = CategoryId guid
                let! books = queryHandlers.HandleGetBooksByCategory({ CategoryId = categoryId })
                return books |> List.map bookToDto
            | false, _ -> return []
        } |> Async.StartAsTask
    
    [<GraphQLName("availableBooks")>]
    member _.GetAvailableBooks([<Service>] queryHandlers: QueryHandlers) : Task<BookDto list> = 
        async {
            let! books = queryHandlers.HandleGetAvailableBooks()
            return books |> List.map bookToDto
        } |> Async.StartAsTask
    
    [<GraphQLName("overdueBooks")>]
    member _.GetOverdueBooks([<Service>] queryHandlers: QueryHandlers) : Task<BookDto list> = 
        async {
            let! books = queryHandlers.HandleGetOverdueBooks()
            return books |> List.map bookToDto
        } |> Async.StartAsTask
    
    /// Lending queries
    [<GraphQLName("lendingRecords")>]
    member _.GetAllLendingRecords([<Service>] queryHandlers: QueryHandlers) : Task<LendingRecordDto list> = 
        async {
            let! records = queryHandlers.HandleGetAllLendingRecords()
            return records |> List.map lendingRecordToDto
        } |> Async.StartAsTask
    
    [<GraphQLName("lendingRecordsByBook")>]
    member _.GetLendingRecordsByBook([<Service>] queryHandlers: QueryHandlers, bookId: string) : Task<LendingRecordDto list> = 
        async {
            match Guid.TryParse(bookId) with
            | true, guid ->
                let bookId = BookId guid
                let! records = queryHandlers.HandleGetLendingRecordsByBook({ BookId = bookId })
                return records |> List.map lendingRecordToDto
            | false, _ -> return []
        } |> Async.StartAsTask
    
    [<GraphQLName("lendingRecordsByBorrower")>]
    member _.GetLendingRecordsByBorrower([<Service>] queryHandlers: QueryHandlers, borrowerEmail: string) : Task<LendingRecordDto list> = 
        async {
            let! records = queryHandlers.HandleGetLendingRecordsByBorrower({ BorrowerEmail = borrowerEmail })
            return records |> List.map lendingRecordToDto
        } |> Async.StartAsTask
    
    [<GraphQLName("activeLoans")>]
    member _.GetActiveLoans([<Service>] queryHandlers: QueryHandlers) : Task<LendingRecordDto list> = 
        async {
            let! records = queryHandlers.HandleGetActiveLoans()
            return records |> List.map lendingRecordToDto
        } |> Async.StartAsTask
    
    [<GraphQLName("overdueLoans")>]
    member _.GetOverdueLoans([<Service>] queryHandlers: QueryHandlers) : Task<LendingRecordDto list> = 
        async {
            let! records = queryHandlers.HandleGetOverdueLoans()
            return records |> List.map lendingRecordToDto
        } |> Async.StartAsTask

/// Mutation resolvers
[<ObjectType("Mutation")>]
type MutationResolvers() =
    
    /// Author mutations
    [<GraphQLName("createAuthor")>]
    member _.CreateAuthor([<Service>] commandHandlers: CommandHandlers, input: CreateAuthorInput) : Task<AuthorDto> = 
        async {
            let command = {
                FirstName = input.FirstName
                LastName = input.LastName
                Email = input.Email
                Biography = input.Biography
                BirthDate = input.BirthDate
            }
            
            let! result = commandHandlers.HandleCreateAuthor(command)
            match result with
            | Ok author -> return authorToDto author
            | Error error -> return failwith (ErrorHelpers.domainErrorToString error)
        } |> Async.StartAsTask
    
    [<GraphQLName("updateAuthor")>]
    member _.UpdateAuthor([<Service>] commandHandlers: CommandHandlers, input: UpdateAuthorInput) : Task<AuthorDto> = 
        async {
            match Guid.TryParse(input.Id) with
            | true, guid ->
                let command = {
                    Id = AuthorId guid
                    FirstName = input.FirstName
                    LastName = input.LastName
                    Email = input.Email
                    Biography = input.Biography
                    BirthDate = input.BirthDate
                }
                
                let! result = commandHandlers.HandleUpdateAuthor(command)
                match result with
                | Ok author -> return authorToDto author
                | Error error -> return failwith (ErrorHelpers.domainErrorToString error)
            | false, _ -> return failwith "Invalid author ID format"
        } |> Async.StartAsTask
    
    [<GraphQLName("deleteAuthor")>]
    member _.DeleteAuthor([<Service>] commandHandlers: CommandHandlers, id: string) : Task<bool> = 
        async {
            match Guid.TryParse(id) with
            | true, guid ->
                let command = { DeleteAuthorCommand.Id = AuthorId guid }
                let! result = commandHandlers.HandleDeleteAuthor(command)
                match result with
                | Ok _ -> return true
                | Error _ -> return false
            | false, _ -> return false
        } |> Async.StartAsTask
    
    /// Category mutations
    [<GraphQLName("createCategory")>]
    member _.CreateCategory([<Service>] commandHandlers: CommandHandlers, input: CreateCategoryInput) : Task<CategoryDto> = 
        async {
            let command = {
                Name = input.Name
                Description = input.Description
            }
            
            let! result = commandHandlers.HandleCreateCategory(command)
            match result with
            | Ok category -> return categoryToDto category
            | Error error -> return failwith (ErrorHelpers.domainErrorToString error)
        } |> Async.StartAsTask
    
    [<GraphQLName("updateCategory")>]
    member _.UpdateCategory([<Service>] commandHandlers: CommandHandlers, input: UpdateCategoryInput) : Task<CategoryDto> = 
        async {
            match Guid.TryParse(input.Id) with
            | true, guid ->
                let command = {
                    Id = CategoryId guid
                    Name = input.Name
                    Description = input.Description
                }
                
                let! result = commandHandlers.HandleUpdateCategory(command)
                match result with
                | Ok category -> return categoryToDto category
                | Error error -> return failwith (ErrorHelpers.domainErrorToString error)
            | false, _ -> return failwith "Invalid category ID format"
        } |> Async.StartAsTask
    
    [<GraphQLName("deleteCategory")>]
    member _.DeleteCategory([<Service>] commandHandlers: CommandHandlers, id: string) : Task<bool> = 
        async {
            match Guid.TryParse(id) with
            | true, guid ->
                let command = { DeleteCategoryCommand.Id = CategoryId guid }
                let! result = commandHandlers.HandleDeleteCategory(command)
                match result with
                | Ok _ -> return true
                | Error _ -> return false
            | false, _ -> return false
        } |> Async.StartAsTask
    
    /// Book mutations
    [<GraphQLName("createBook")>]
    member _.CreateBook([<Service>] commandHandlers: CommandHandlers, input: CreateBookInput) : Task<BookDto> = 
        async {
            let authorIds = 
                input.AuthorIds 
                |> List.choose (fun id -> 
                    match Guid.TryParse(id) with
                    | true, guid -> Some (AuthorId guid)
                    | false, _ -> None)
            
            let categoryIds = 
                input.CategoryIds 
                |> List.choose (fun id -> 
                    match Guid.TryParse(id) with
                    | true, guid -> Some (CategoryId guid)
                    | false, _ -> None)
            
            let command = {
                Title = input.Title
                ISBN = input.ISBN
                AuthorIds = authorIds
                CategoryIds = categoryIds
                PublishedDate = input.PublishedDate
                PageCount = input.PageCount
                Description = input.Description
            }
            
            let! result = commandHandlers.HandleCreateBook(command)
            match result with
            | Ok book -> return bookToDto book
            | Error error -> return failwith (ErrorHelpers.domainErrorToString error)
        } |> Async.StartAsTask
    
    [<GraphQLName("updateBook")>]
    member _.UpdateBook([<Service>] commandHandlers: CommandHandlers, input: UpdateBookInput) : Task<BookDto> = 
        async {
            match Guid.TryParse(input.Id) with
            | true, guid ->
                let authorIds = 
                    input.AuthorIds 
                    |> List.choose (fun id -> 
                        match Guid.TryParse(id) with
                        | true, guid -> Some (AuthorId guid)
                        | false, _ -> None)
                
                let categoryIds = 
                    input.CategoryIds 
                    |> List.choose (fun id -> 
                        match Guid.TryParse(id) with
                        | true, guid -> Some (CategoryId guid)
                        | false, _ -> None)
                
                let command = {
                    Id = BookId guid
                    Title = input.Title
                    ISBN = input.ISBN
                    AuthorIds = authorIds
                    CategoryIds = categoryIds
                    PublishedDate = input.PublishedDate
                    PageCount = input.PageCount
                    Description = input.Description
                }
                
                let! result = commandHandlers.HandleUpdateBook(command)
                match result with
                | Ok book -> return bookToDto book
                | Error error -> return failwith (ErrorHelpers.domainErrorToString error)
            | false, _ -> return failwith "Invalid book ID format"
        } |> Async.StartAsTask
    
    [<GraphQLName("checkOutBook")>]
    member _.CheckOutBook([<Service>] commandHandlers: CommandHandlers, input: CheckOutBookInput) : Task<BookDto> = 
        async {
            match Guid.TryParse(input.BookId) with
            | true, guid ->
                let command = {
                    BookId = BookId guid
                    BorrowerEmail = input.BorrowerEmail
                    DueDate = input.DueDate
                }
                
                let! result = commandHandlers.HandleCheckOutBook(command)
                match result with
                | Ok book -> return bookToDto book
                | Error error -> return failwith (ErrorHelpers.domainErrorToString error)
            | false, _ -> return failwith "Invalid book ID format"
        } |> Async.StartAsTask
    
    [<GraphQLName("returnBook")>]
    member _.ReturnBook([<Service>] commandHandlers: CommandHandlers, input: ReturnBookInput) : Task<BookDto> = 
        async {
            match Guid.TryParse(input.BookId) with
            | true, guid ->
                let command = { BookId = BookId guid }
                let! result = commandHandlers.HandleReturnBook(command)
                match result with
                | Ok book -> return bookToDto book
                | Error error -> return failwith (ErrorHelpers.domainErrorToString error)
            | false, _ -> return failwith "Invalid book ID format"
        } |> Async.StartAsTask
    
    [<GraphQLName("reserveBook")>]
    member _.ReserveBook([<Service>] commandHandlers: CommandHandlers, input: ReserveBookInput) : Task<BookDto> = 
        async {
            match Guid.TryParse(input.BookId) with
            | true, guid ->
                let command = {
                    BookId = BookId guid
                    ReserverEmail = input.ReserverEmail
                }
                
                let! result = commandHandlers.HandleReserveBook(command)
                match result with
                | Ok book -> return bookToDto book
                | Error error -> return failwith (ErrorHelpers.domainErrorToString error)
            | false, _ -> return failwith "Invalid book ID format"
        } |> Async.StartAsTask
    
    [<GraphQLName("deleteBook")>]
    member _.DeleteBook([<Service>] commandHandlers: CommandHandlers, id: string) : Task<bool> = 
        async {
            match Guid.TryParse(id) with
            | true, guid ->
                let command = { Id = BookId guid }
                let! result = commandHandlers.HandleDeleteBook(command)
                match result with
                | Ok _ -> return true
                | Error _ -> return false
            | false, _ -> return false
        } |> Async.StartAsTask
