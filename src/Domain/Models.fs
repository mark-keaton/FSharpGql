namespace Domain

open System
open Shared

/// Book status in the library
type BookStatus =
    | Available
    | CheckedOut of borrowerEmail: Email * dueDate: DateTime
    | Reserved of reserverEmail: Email
    | Maintenance

/// Book category
type Category = {
    Id: CategoryId
    Name: NonEmptyString
    Description: string option
    CreatedAt: DateTime
}

/// Author information
type Author = {
    Id: AuthorId
    FirstName: NonEmptyString
    LastName: NonEmptyString
    Email: Email option
    Biography: string option
    BirthDate: DateTime option
    CreatedAt: DateTime
}

/// Book information
type Book = {
    Id: BookId
    Title: NonEmptyString
    ISBN: NonEmptyString
    Authors: AuthorId list
    Categories: CategoryId list
    PublishedDate: DateTime
    PageCount: PositiveInt
    Description: string option
    Status: BookStatus
    CreatedAt: DateTime
    UpdatedAt: DateTime
}

/// Book lending record
type LendingRecord = {
    BookId: BookId
    BorrowerEmail: Email
    CheckedOutDate: DateTime
    DueDate: DateTime
    ReturnedDate: DateTime option
    IsOverdue: bool
}

module Author =
    
    /// Create a new author with validation
    let create firstName lastName email biography birthDate =
        validation {
            let! validFirstName = NonEmptyString.create firstName
            let! validLastName = NonEmptyString.create lastName
            let! validEmail = 
                match email with
                | Some e -> Email.create e |> Result.map Some
                | None -> Ok None
            
            return {
                Id = AuthorId (Guid.NewGuid())
                FirstName = validFirstName
                LastName = validLastName
                Email = validEmail
                Biography = biography
                BirthDate = birthDate
                CreatedAt = DateTime.UtcNow
            }
        }
    
    /// Get full name of author
    let fullName author =
        $"{NonEmptyString.value author.FirstName} {NonEmptyString.value author.LastName}"

module Category =
    
    /// Create a new category with validation
    let create name description =
        validation {
            let! validName = NonEmptyString.create name
            
            return {
                Id = CategoryId (Guid.NewGuid())
                Name = validName
                Description = description
                CreatedAt = DateTime.UtcNow
            }
        }

module Book =
    
    /// Create a new book with validation
    let create title isbn authors categories publishedDate pageCount description =
        validation {
            let! validTitle = NonEmptyString.create title
            let! validISBN = NonEmptyString.create isbn
            let! validPageCount = PositiveInt.create pageCount
            let! validAuthors = 
                if List.isEmpty authors then
                    Error (ValidationError "Book must have at least one author")
                else
                    Ok authors
            let! validCategories =
                if List.isEmpty categories then
                    Error (ValidationError "Book must have at least one category")
                else
                    Ok categories
            
            let now = DateTime.UtcNow
            return {
                Id = BookId (Guid.NewGuid())
                Title = validTitle
                ISBN = validISBN
                Authors = validAuthors
                Categories = validCategories
                PublishedDate = publishedDate
                PageCount = validPageCount
                Description = description
                Status = Available
                CreatedAt = now
                UpdatedAt = now
            }
        }
    
    /// Check out a book to a borrower
    let checkOut borrowerEmail dueDate book =
        match book.Status with
        | Available ->
            validation {
                let! validEmail = Email.create borrowerEmail
                return { book with 
                           Status = CheckedOut (validEmail, dueDate)
                           UpdatedAt = DateTime.UtcNow }
            }
        | CheckedOut _ -> Error (BusinessRuleViolation "Book is already checked out")
        | Reserved _ -> Error (BusinessRuleViolation "Book is reserved by another user")
        | Maintenance -> Error (BusinessRuleViolation "Book is under maintenance")
    
    /// Return a book
    let returnBook book =
        match book.Status with
        | CheckedOut _ ->
            Ok { book with 
                   Status = Available
                   UpdatedAt = DateTime.UtcNow }
        | _ -> Error (BusinessRuleViolation "Book is not checked out")
    
    /// Reserve a book
    let reserve reserverEmail book =
        match book.Status with
        | Available ->
            validation {
                let! validEmail = Email.create reserverEmail
                return { book with 
                           Status = Reserved validEmail
                           UpdatedAt = DateTime.UtcNow }
            }
        | CheckedOut _ -> Error (BusinessRuleViolation "Book is currently checked out")
        | Reserved _ -> Error (BusinessRuleViolation "Book is already reserved")
        | Maintenance -> Error (BusinessRuleViolation "Book is under maintenance")
    
    /// Check if book is available
    let isAvailable book =
        match book.Status with
        | Available -> true
        | _ -> false
    
    /// Check if book is overdue
    let isOverdue book =
        match book.Status with
        | CheckedOut (_, dueDate) -> DateTime.UtcNow > dueDate
        | _ -> false

module LendingRecord =
    
    /// Create a lending record
    let create bookId borrowerEmail checkedOutDate dueDate =
        validation {
            let! validEmail = Email.create borrowerEmail
            return {
                BookId = bookId
                BorrowerEmail = validEmail
                CheckedOutDate = checkedOutDate
                DueDate = dueDate
                ReturnedDate = None
                IsOverdue = DateTime.UtcNow > dueDate
            }
        }
    
    /// Mark record as returned
    let markReturned record =
        { record with 
            ReturnedDate = Some DateTime.UtcNow
            IsOverdue = false }
