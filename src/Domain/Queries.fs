namespace Domain

open System
open Shared

/// Query types for GraphQL queries
module Queries =
    
    /// Author queries
    type GetAllAuthorsQuery = unit
    
    type GetAuthorByIdQuery = {
        Id: AuthorId
    }
    
    /// Category queries
    type GetAllCategoriesQuery = unit
    
    type GetCategoryByIdQuery = {
        Id: CategoryId
    }
    
    /// Book queries
    type GetAllBooksQuery = unit
    
    type GetBookByIdQuery = {
        Id: BookId
    }
    
    type GetBooksByAuthorQuery = {
        AuthorId: AuthorId
    }
    
    type GetBooksByCategoryQuery = {
        CategoryId: CategoryId
    }
    
    type GetAvailableBooksQuery = unit
    
    type GetOverdueBooksQuery = unit
    
    /// Lending queries
    type GetAllLendingRecordsQuery = unit
    
    type GetLendingRecordsByBookQuery = {
        BookId: BookId
    }
    
    type GetLendingRecordsByBorrowerQuery = {
        BorrowerEmail: string
    }
    
    type GetActiveLoansQuery = unit
    
    type GetOverdueLoansQuery = unit

/// Query handlers
type QueryHandlers(authorService: AuthorService, categoryService: CategoryService, bookService: BookService, lendingService: LendingService) =
    
    /// Author query handlers
    member _.HandleGetAllAuthors(_: Queries.GetAllAuthorsQuery) = async {
        return! authorService.GetAllAuthorsAsync()
    }
    
    member _.HandleGetAuthorById(query: Queries.GetAuthorByIdQuery) = async {
        return! authorService.GetAuthorByIdAsync(query.Id)
    }
    
    /// Category query handlers
    member _.HandleGetAllCategories(_: Queries.GetAllCategoriesQuery) = async {
        return! categoryService.GetAllCategoriesAsync()
    }
    
    member _.HandleGetCategoryById(query: Queries.GetCategoryByIdQuery) = async {
        return! categoryService.GetCategoryByIdAsync(query.Id)
    }
    
    /// Book query handlers
    member _.HandleGetAllBooks(_: Queries.GetAllBooksQuery) = async {
        return! bookService.GetAllBooksAsync()
    }
    
    member _.HandleGetBookById(query: Queries.GetBookByIdQuery) = async {
        return! bookService.GetBookByIdAsync(query.Id)
    }
    
    member _.HandleGetBooksByAuthor(query: Queries.GetBooksByAuthorQuery) = async {
        return! bookService.GetBooksByAuthorAsync(query.AuthorId)
    }
    
    member _.HandleGetBooksByCategory(query: Queries.GetBooksByCategoryQuery) = async {
        return! bookService.GetBooksByCategoryAsync(query.CategoryId)
    }
    
    member _.HandleGetAvailableBooks(_: Queries.GetAvailableBooksQuery) = async {
        return! bookService.GetAvailableBooksAsync()
    }
    
    member _.HandleGetOverdueBooks(_: Queries.GetOverdueBooksQuery) = async {
        return! bookService.GetOverdueBooksAsync()
    }
    
    /// Lending query handlers
    member _.HandleGetAllLendingRecords(_: Queries.GetAllLendingRecordsQuery) = async {
        return! lendingService.GetAllLendingRecordsAsync()
    }
    
    member _.HandleGetLendingRecordsByBook(query: Queries.GetLendingRecordsByBookQuery) = async {
        return! lendingService.GetLendingRecordsByBookAsync(query.BookId)
    }
    
    member _.HandleGetLendingRecordsByBorrower(query: Queries.GetLendingRecordsByBorrowerQuery) = async {
        return! lendingService.GetLendingRecordsByBorrowerAsync(query.BorrowerEmail)
    }
    
    member _.HandleGetActiveLoans(_: Queries.GetActiveLoansQuery) = async {
        return! lendingService.GetActiveLoansAsync()
    }
    
    member _.HandleGetOverdueLoans(_: Queries.GetOverdueLoansQuery) = async {
        return! lendingService.GetOverdueLoansAsync()
    }

/// Helper functions for query processing
module QueryHelpers =
    
    /// Convert domain models to DTOs for GraphQL
    type AuthorDto = {
        Id: string
        FirstName: string
        LastName: string
        FullName: string
        Email: string option
        Biography: string option
        BirthDate: DateTime option
        CreatedAt: DateTime
    }
    
    type CategoryDto = {
        Id: string
        Name: string
        Description: string option
        CreatedAt: DateTime
    }
    
    type BookDto = {
        Id: string
        Title: string
        ISBN: string
        AuthorIds: string list
        CategoryIds: string list
        PublishedDate: DateTime
        PageCount: int
        Description: string option
        Status: string
        IsAvailable: bool
        IsOverdue: bool
        CreatedAt: DateTime
        UpdatedAt: DateTime
    }
    
    type LendingRecordDto = {
        BookId: string
        BorrowerEmail: string
        CheckedOutDate: DateTime
        DueDate: DateTime
        ReturnedDate: DateTime option
        IsOverdue: bool
    }
    
    /// Convert Author to DTO
    let authorToDto (author: Author) : AuthorDto = {
        Id = let (AuthorId id) = author.Id in id.ToString()
        FirstName = NonEmptyString.value author.FirstName
        LastName = NonEmptyString.value author.LastName
        FullName = Author.fullName author
        Email = author.Email |> Option.map Email.value
        Biography = author.Biography
        BirthDate = author.BirthDate
        CreatedAt = author.CreatedAt
    }
    
    /// Convert Category to DTO
    let categoryToDto (category: Category) : CategoryDto = {
        Id = let (CategoryId id) = category.Id in id.ToString()
        Name = NonEmptyString.value category.Name
        Description = category.Description
        CreatedAt = category.CreatedAt
    }
    
    /// Convert Book to DTO
    let bookToDto (book: Book) : BookDto = {
        Id = let (BookId id) = book.Id in id.ToString()
        Title = NonEmptyString.value book.Title
        ISBN = NonEmptyString.value book.ISBN
        AuthorIds = book.Authors |> List.map (fun (AuthorId id) -> id.ToString())
        CategoryIds = book.Categories |> List.map (fun (CategoryId id) -> id.ToString())
        PublishedDate = book.PublishedDate
        PageCount = PositiveInt.value book.PageCount
        Description = book.Description
        Status = match book.Status with
                 | Available -> "Available"
                 | CheckedOut (email, dueDate) -> sprintf "CheckedOut to %s until %s" (Email.value email) (dueDate.ToString("yyyy-MM-dd"))
                 | Reserved email -> sprintf "Reserved by %s" (Email.value email)
                 | Maintenance -> "Maintenance"
        IsAvailable = Book.isAvailable book
        IsOverdue = Book.isOverdue book
        CreatedAt = book.CreatedAt
        UpdatedAt = book.UpdatedAt
    }
    
    /// Convert LendingRecord to DTO
    let lendingRecordToDto (record: LendingRecord) : LendingRecordDto = {
        BookId = let (BookId id) = record.BookId in id.ToString()
        BorrowerEmail = Email.value record.BorrowerEmail
        CheckedOutDate = record.CheckedOutDate
        DueDate = record.DueDate
        ReturnedDate = record.ReturnedDate
        IsOverdue = record.IsOverdue
    }
