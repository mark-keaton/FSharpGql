namespace Domain

open System
open Shared

/// Repository interfaces for data access
type IAuthorRepository =
    abstract member GetAllAsync: unit -> Async<Author list>
    abstract member GetByIdAsync: AuthorId -> Async<Author option>
    abstract member CreateAsync: Author -> Async<Result<Author, DomainError>>
    abstract member UpdateAsync: Author -> Async<Result<Author, DomainError>>
    abstract member DeleteAsync: AuthorId -> Async<Result<unit, DomainError>>

type ICategoryRepository =
    abstract member GetAllAsync: unit -> Async<Category list>
    abstract member GetByIdAsync: CategoryId -> Async<Category option>
    abstract member CreateAsync: Category -> Async<Result<Category, DomainError>>
    abstract member UpdateAsync: Category -> Async<Result<Category, DomainError>>
    abstract member DeleteAsync: CategoryId -> Async<Result<unit, DomainError>>

type IBookRepository =
    abstract member GetAllAsync: unit -> Async<Book list>
    abstract member GetByIdAsync: BookId -> Async<Book option>
    abstract member GetByAuthorAsync: AuthorId -> Async<Book list>
    abstract member GetByCategoryAsync: CategoryId -> Async<Book list>
    abstract member GetAvailableAsync: unit -> Async<Book list>
    abstract member GetOverdueAsync: unit -> Async<Book list>
    abstract member CreateAsync: Book -> Async<Result<Book, DomainError>>
    abstract member UpdateAsync: Book -> Async<Result<Book, DomainError>>
    abstract member DeleteAsync: BookId -> Async<Result<unit, DomainError>>

type ILendingRepository =
    abstract member GetAllAsync: unit -> Async<LendingRecord list>
    abstract member GetByBookIdAsync: BookId -> Async<LendingRecord list>
    abstract member GetByBorrowerAsync: Email -> Async<LendingRecord list>
    abstract member GetActiveLoansAsync: unit -> Async<LendingRecord list>
    abstract member GetOverdueLoansAsync: unit -> Async<LendingRecord list>
    abstract member CreateAsync: LendingRecord -> Async<Result<LendingRecord, DomainError>>
    abstract member UpdateAsync: LendingRecord -> Async<Result<LendingRecord, DomainError>>

/// Author service for business operations
type AuthorService(authorRepo: IAuthorRepository) =
    
    member _.GetAllAuthorsAsync() = 
        authorRepo.GetAllAsync()
    
    member _.GetAuthorByIdAsync(id: AuthorId) = async {
        let! author = authorRepo.GetByIdAsync(id)
        return Result.ofOption (NotFoundError "Author not found") author
    }
    
    member _.CreateAuthorAsync(firstName: string, lastName: string, email: string option, biography: string option, birthDate: DateTime option) = async {
        match Author.create firstName lastName email biography birthDate with
        | Ok author -> return! authorRepo.CreateAsync(author)
        | Error error -> return Error error
    }
    
    member _.UpdateAuthorAsync(author: Author) = async {
        let! existingAuthor = authorRepo.GetByIdAsync(author.Id)
        match existingAuthor with
        | Some _ -> return! authorRepo.UpdateAsync(author)
        | None -> return Error (NotFoundError "Author not found")
    }
    
    member _.DeleteAuthorAsync(id: AuthorId) = async {
        let! existingAuthor = authorRepo.GetByIdAsync(id)
        match existingAuthor with
        | Some _ -> return! authorRepo.DeleteAsync(id)
        | None -> return Error (NotFoundError "Author not found")
    }

/// Category service for business operations
type CategoryService(categoryRepo: ICategoryRepository) =
    
    member _.GetAllCategoriesAsync() = 
        categoryRepo.GetAllAsync()
    
    member _.GetCategoryByIdAsync(id: CategoryId) = async {
        let! category = categoryRepo.GetByIdAsync(id)
        return Result.ofOption (NotFoundError "Category not found") category
    }
    
    member _.CreateCategoryAsync(name: string, description: string option) = async {
        match Category.create name description with
        | Ok category -> return! categoryRepo.CreateAsync(category)
        | Error error -> return Error error
    }
    
    member _.UpdateCategoryAsync(category: Category) = async {
        let! existingCategory = categoryRepo.GetByIdAsync(category.Id)
        match existingCategory with
        | Some _ -> return! categoryRepo.UpdateAsync(category)
        | None -> return Error (NotFoundError "Category not found")
    }
    
    member _.DeleteCategoryAsync(id: CategoryId) = async {
        let! existingCategory = categoryRepo.GetByIdAsync(id)
        match existingCategory with
        | Some _ -> return! categoryRepo.DeleteAsync(id)
        | None -> return Error (NotFoundError "Category not found")
    }

/// Book service for business operations
type BookService(bookRepo: IBookRepository, authorRepo: IAuthorRepository, categoryRepo: ICategoryRepository, lendingRepo: ILendingRepository) =
    
    member _.GetAllBooksAsync() = 
        bookRepo.GetAllAsync()
    
    member _.GetBookByIdAsync(id: BookId) = async {
        let! book = bookRepo.GetByIdAsync(id)
        return Result.ofOption (NotFoundError "Book not found") book
    }
    
    member _.GetBooksByAuthorAsync(authorId: AuthorId) = 
        bookRepo.GetByAuthorAsync(authorId)
    
    member _.GetBooksByCategoryAsync(categoryId: CategoryId) = 
        bookRepo.GetByCategoryAsync(categoryId)
    
    member _.GetAvailableBooksAsync() = 
        bookRepo.GetAvailableAsync()
    
    member _.GetOverdueBooksAsync() = 
        bookRepo.GetOverdueAsync()
    
    member _.CreateBookAsync(title: string, isbn: string, authorIds: AuthorId list, categoryIds: CategoryId list, publishedDate: DateTime, pageCount: int, description: string option) = async {
        // Validate that authors exist
        let! authorsExist = async {
            let! authors = authorIds |> List.map authorRepo.GetByIdAsync |> Async.Parallel
            return authors |> Array.forall Option.isSome
        }
        
        if not authorsExist then
            return Error (ValidationError "One or more authors do not exist")
        else
            // Validate that categories exist
            let! categoriesExist = async {
                let! categories = categoryIds |> List.map categoryRepo.GetByIdAsync |> Async.Parallel
                return categories |> Array.forall Option.isSome
            }
            
            if not categoriesExist then
                return Error (ValidationError "One or more categories do not exist")
            else
                match Book.create title isbn authorIds categoryIds publishedDate pageCount description with
                | Ok book -> return! bookRepo.CreateAsync(book)
                | Error error -> return Error error
    }
    
    member _.UpdateBookAsync(book: Book) = async {
        let! existingBook = bookRepo.GetByIdAsync(book.Id)
        match existingBook with
        | Some _ -> return! bookRepo.UpdateAsync(book)
        | None -> return Error (NotFoundError "Book not found")
    }
    
    member _.CheckOutBookAsync(bookId: BookId, borrowerEmail: string, dueDate: DateTime) = async {
        let! bookResult = bookRepo.GetByIdAsync(bookId)
        match bookResult with
        | None -> return Error (NotFoundError "Book not found")
        | Some book ->
            match Book.checkOut borrowerEmail dueDate book with
            | Ok updatedBook -> 
                let! updateResult = bookRepo.UpdateAsync(updatedBook)
                match updateResult with
                | Ok _ ->
                    // Create lending record
                    match LendingRecord.create bookId borrowerEmail DateTime.UtcNow dueDate with
                    | Ok lendingRecord -> 
                        let! _ = lendingRepo.CreateAsync(lendingRecord)
                        return Ok updatedBook
                    | Error error -> return Error error
                | Error error -> return Error error
            | Error error -> return Error error
    }
    
    member _.ReturnBookAsync(bookId: BookId) = async {
        let! bookResult = bookRepo.GetByIdAsync(bookId)
        match bookResult with
        | None -> return Error (NotFoundError "Book not found")
        | Some book ->
            match Book.returnBook book with
            | Ok updatedBook -> 
                let! updateResult = bookRepo.UpdateAsync(updatedBook)
                match updateResult with
                | Ok _ ->
                    // Update lending record
                    let! lendingRecords = lendingRepo.GetByBookIdAsync(bookId)
                    let activeRecord = lendingRecords |> List.tryFind (fun r -> r.ReturnedDate.IsNone)
                    match activeRecord with
                    | Some record ->
                        let updatedRecord = LendingRecord.markReturned record
                        let! _ = lendingRepo.UpdateAsync(updatedRecord)
                        return Ok updatedBook
                    | None -> return Ok updatedBook
                | Error error -> return Error error
            | Error error -> return Error error
    }
    
    member _.ReserveBookAsync(bookId: BookId, reserverEmail: string) = async {
        let! bookResult = bookRepo.GetByIdAsync(bookId)
        match bookResult with
        | None -> return Error (NotFoundError "Book not found")
        | Some book ->
            match Book.reserve reserverEmail book with
            | Ok updatedBook -> return! bookRepo.UpdateAsync(updatedBook)
            | Error error -> return Error error
    }
    
    member _.DeleteBookAsync(id: BookId) = async {
        let! existingBook = bookRepo.GetByIdAsync(id)
        match existingBook with
        | Some book ->
            if Book.isAvailable book then
                return! bookRepo.DeleteAsync(id)
            else
                return Error (BusinessRuleViolation "Cannot delete a book that is checked out or reserved")
        | None -> return Error (NotFoundError "Book not found")
    }

/// Lending service for loan management
type LendingService(lendingRepo: ILendingRepository) =
    
    member _.GetAllLendingRecordsAsync() = 
        lendingRepo.GetAllAsync()
    
    member _.GetLendingRecordsByBookAsync(bookId: BookId) = 
        lendingRepo.GetByBookIdAsync(bookId)
    
    member _.GetLendingRecordsByBorrowerAsync(borrowerEmail: string) = async {
        match Email.create borrowerEmail with
        | Ok email -> return! lendingRepo.GetByBorrowerAsync(email)
        | Error _ -> return []
    }
    
    member _.GetActiveLoansAsync() = 
        lendingRepo.GetActiveLoansAsync()
    
    member _.GetOverdueLoansAsync() = 
        lendingRepo.GetOverdueLoansAsync()
