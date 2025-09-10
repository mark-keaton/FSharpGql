namespace Domain

open System
open Shared

/// Command types for mutations
module Commands =
    
    /// Author commands
    type CreateAuthorCommand = {
        FirstName: string
        LastName: string
        Email: string option
        Biography: string option
        BirthDate: DateTime option
    }
    
    type UpdateAuthorCommand = {
        Id: AuthorId
        FirstName: string
        LastName: string
        Email: string option
        Biography: string option
        BirthDate: DateTime option
    }
    
    type DeleteAuthorCommand = {
        Id: AuthorId
    }
    
    /// Category commands
    type CreateCategoryCommand = {
        Name: string
        Description: string option
    }
    
    type UpdateCategoryCommand = {
        Id: CategoryId
        Name: string
        Description: string option
    }
    
    type DeleteCategoryCommand = {
        Id: CategoryId
    }
    
    /// Book commands
    type CreateBookCommand = {
        Title: string
        ISBN: string
        AuthorIds: AuthorId list
        CategoryIds: CategoryId list
        PublishedDate: DateTime
        PageCount: int
        Description: string option
    }
    
    type UpdateBookCommand = {
        Id: BookId
        Title: string
        ISBN: string
        AuthorIds: AuthorId list
        CategoryIds: CategoryId list
        PublishedDate: DateTime
        PageCount: int
        Description: string option
    }
    
    type CheckOutBookCommand = {
        BookId: BookId
        BorrowerEmail: string
        DueDate: DateTime
    }
    
    type ReturnBookCommand = {
        BookId: BookId
    }
    
    type ReserveBookCommand = {
        BookId: BookId
        ReserverEmail: string
    }
    
    type DeleteBookCommand = {
        Id: BookId
    }

/// Command handlers
type CommandHandlers(authorService: AuthorService, categoryService: CategoryService, bookService: BookService) =
    
    /// Author command handlers
    member _.HandleCreateAuthor(command: Commands.CreateAuthorCommand) = async {
        return! authorService.CreateAuthorAsync(
            command.FirstName,
            command.LastName,
            command.Email,
            command.Biography,
            command.BirthDate
        )
    }
    
    member _.HandleUpdateAuthor(command: Commands.UpdateAuthorCommand) = async {
        let! authorResult = authorService.GetAuthorByIdAsync(command.Id)
        match authorResult with
        | Ok existingAuthor ->
            match Author.create command.FirstName command.LastName command.Email command.Biography command.BirthDate with
            | Ok newAuthor ->
                let updatedAuthor = { newAuthor with Id = command.Id; CreatedAt = existingAuthor.CreatedAt }
                return! authorService.UpdateAuthorAsync(updatedAuthor)
            | Error error -> return Error error
        | Error error -> return Error error
    }
    
    member _.HandleDeleteAuthor(command: Commands.DeleteAuthorCommand) = async {
        return! authorService.DeleteAuthorAsync(command.Id)
    }
    
    /// Category command handlers
    member _.HandleCreateCategory(command: Commands.CreateCategoryCommand) = async {
        return! categoryService.CreateCategoryAsync(command.Name, command.Description)
    }
    
    member _.HandleUpdateCategory(command: Commands.UpdateCategoryCommand) = async {
        let! categoryResult = categoryService.GetCategoryByIdAsync(command.Id)
        match categoryResult with
        | Ok existingCategory ->
            match Category.create command.Name command.Description with
            | Ok newCategory ->
                let updatedCategory = { newCategory with Id = command.Id; CreatedAt = existingCategory.CreatedAt }
                return! categoryService.UpdateCategoryAsync(updatedCategory)
            | Error error -> return Error error
        | Error error -> return Error error
    }
    
    member _.HandleDeleteCategory(command: Commands.DeleteCategoryCommand) = async {
        return! categoryService.DeleteCategoryAsync(command.Id)
    }
    
    /// Book command handlers
    member _.HandleCreateBook(command: Commands.CreateBookCommand) = async {
        return! bookService.CreateBookAsync(
            command.Title,
            command.ISBN,
            command.AuthorIds,
            command.CategoryIds,
            command.PublishedDate,
            command.PageCount,
            command.Description
        )
    }
    
    member _.HandleUpdateBook(command: Commands.UpdateBookCommand) = async {
        let! bookResult = bookService.GetBookByIdAsync(command.Id)
        match bookResult with
        | Ok existingBook ->
            match Book.create command.Title command.ISBN command.AuthorIds command.CategoryIds command.PublishedDate command.PageCount command.Description with
            | Ok newBook ->
                let updatedBook = { 
                    newBook with 
                        Id = command.Id
                        Status = existingBook.Status
                        CreatedAt = existingBook.CreatedAt
                        UpdatedAt = DateTime.UtcNow
                }
                return! bookService.UpdateBookAsync(updatedBook)
            | Error error -> return Error error
        | Error error -> return Error error
    }
    
    member _.HandleCheckOutBook(command: Commands.CheckOutBookCommand) = async {
        return! bookService.CheckOutBookAsync(command.BookId, command.BorrowerEmail, command.DueDate)
    }
    
    member _.HandleReturnBook(command: Commands.ReturnBookCommand) = async {
        return! bookService.ReturnBookAsync(command.BookId)
    }
    
    member _.HandleReserveBook(command: Commands.ReserveBookCommand) = async {
        return! bookService.ReserveBookAsync(command.BookId, command.ReserverEmail)
    }
    
    member _.HandleDeleteBook(command: Commands.DeleteBookCommand) = async {
        return! bookService.DeleteBookAsync(command.Id)
    }
