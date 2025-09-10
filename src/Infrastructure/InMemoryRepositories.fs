namespace Infrastructure

open System
open System.Collections.Concurrent
open Domain
open Shared

/// In-memory author repository
type InMemoryAuthorRepository() =
    let authors = ConcurrentDictionary<AuthorId, Author>()
    
    interface IAuthorRepository with
        member _.GetAllAsync() = async {
            return authors.Values |> Seq.toList
        }
        
        member _.GetByIdAsync(id: AuthorId) = async {
            match authors.TryGetValue(id) with
            | true, author -> return Some author
            | false, _ -> return None
        }
        
        member _.CreateAsync(author: Author) = async {
            if authors.TryAdd(author.Id, author) then
                return Ok author
            else
                return Error (DuplicateError "Author with this ID already exists")
        }
        
        member _.UpdateAsync(author: Author) = async {
            authors.[author.Id] <- author
            return Ok author
        }
        
        member _.DeleteAsync(id: AuthorId) = async {
            if authors.TryRemove(id) |> fst then
                return Ok ()
            else
                return Error (NotFoundError "Author not found")
        }
    
    /// Add initial data
    member this.AddAuthor(author: Author) =
        authors.TryAdd(author.Id, author) |> ignore

/// In-memory category repository
type InMemoryCategoryRepository() =
    let categories = ConcurrentDictionary<CategoryId, Category>()
    
    interface ICategoryRepository with
        member _.GetAllAsync() = async {
            return categories.Values |> Seq.toList
        }
        
        member _.GetByIdAsync(id: CategoryId) = async {
            match categories.TryGetValue(id) with
            | true, category -> return Some category
            | false, _ -> return None
        }
        
        member _.CreateAsync(category: Category) = async {
            if categories.TryAdd(category.Id, category) then
                return Ok category
            else
                return Error (DuplicateError "Category with this ID already exists")
        }
        
        member _.UpdateAsync(category: Category) = async {
            categories.[category.Id] <- category
            return Ok category
        }
        
        member _.DeleteAsync(id: CategoryId) = async {
            if categories.TryRemove(id) |> fst then
                return Ok ()
            else
                return Error (NotFoundError "Category not found")
        }
    
    /// Add initial data
    member this.AddCategory(category: Category) =
        categories.TryAdd(category.Id, category) |> ignore

/// In-memory book repository
type InMemoryBookRepository() =
    let books = ConcurrentDictionary<BookId, Book>()
    
    interface IBookRepository with
        member _.GetAllAsync() = async {
            return books.Values |> Seq.toList
        }
        
        member _.GetByIdAsync(id: BookId) = async {
            match books.TryGetValue(id) with
            | true, book -> return Some book
            | false, _ -> return None
        }
        
        member _.GetByAuthorAsync(authorId: AuthorId) = async {
            return 
                books.Values 
                |> Seq.filter (fun book -> book.Authors |> List.contains authorId)
                |> Seq.toList
        }
        
        member _.GetByCategoryAsync(categoryId: CategoryId) = async {
            return 
                books.Values 
                |> Seq.filter (fun book -> book.Categories |> List.contains categoryId)
                |> Seq.toList
        }
        
        member _.GetAvailableAsync() = async {
            return 
                books.Values 
                |> Seq.filter Book.isAvailable
                |> Seq.toList
        }
        
        member _.GetOverdueAsync() = async {
            return 
                books.Values 
                |> Seq.filter Book.isOverdue
                |> Seq.toList
        }
        
        member _.CreateAsync(book: Book) = async {
            if books.TryAdd(book.Id, book) then
                return Ok book
            else
                return Error (DuplicateError "Book with this ID already exists")
        }
        
        member _.UpdateAsync(book: Book) = async {
            books.[book.Id] <- book
            return Ok book
        }
        
        member _.DeleteAsync(id: BookId) = async {
            if books.TryRemove(id) |> fst then
                return Ok ()
            else
                return Error (NotFoundError "Book not found")
        }
    
    /// Add initial data
    member this.AddBook(book: Book) =
        books.TryAdd(book.Id, book) |> ignore

/// In-memory lending repository
type InMemoryLendingRepository() =
    let lendingRecords = ConcurrentBag<LendingRecord>()
    
    interface ILendingRepository with
        member _.GetAllAsync() = async {
            return lendingRecords |> Seq.toList
        }
        
        member _.GetByBookIdAsync(bookId: BookId) = async {
            return 
                lendingRecords 
                |> Seq.filter (fun record -> record.BookId = bookId)
                |> Seq.toList
        }
        
        member _.GetByBorrowerAsync(borrowerEmail: Email) = async {
            return 
                lendingRecords 
                |> Seq.filter (fun record -> record.BorrowerEmail = borrowerEmail)
                |> Seq.toList
        }
        
        member _.GetActiveLoansAsync() = async {
            return 
                lendingRecords 
                |> Seq.filter (fun record -> record.ReturnedDate.IsNone)
                |> Seq.toList
        }
        
        member _.GetOverdueLoansAsync() = async {
            return 
                lendingRecords 
                |> Seq.filter (fun record -> record.IsOverdue && record.ReturnedDate.IsNone)
                |> Seq.toList
        }
        
        member _.CreateAsync(lendingRecord: LendingRecord) = async {
            lendingRecords.Add(lendingRecord)
            return Ok lendingRecord
        }
        
        member _.UpdateAsync(lendingRecord: LendingRecord) = async {
            // In a real implementation, you'd need to find and update the specific record
            // For this in-memory implementation, we'll just add the updated record
            // This is a simplification for demo purposes
            lendingRecords.Add(lendingRecord)
            return Ok lendingRecord
        }
    
    /// Add initial data
    member this.AddLendingRecord(record: LendingRecord) =
        lendingRecords.Add(record)

/// Repository factory for dependency injection
type RepositoryFactory() =
    let authorRepo = InMemoryAuthorRepository()
    let categoryRepo = InMemoryCategoryRepository()
    let bookRepo = InMemoryBookRepository()
    let lendingRepo = InMemoryLendingRepository()
    
    member _.AuthorRepository = authorRepo :> IAuthorRepository
    member _.CategoryRepository = categoryRepo :> ICategoryRepository
    member _.BookRepository = bookRepo :> IBookRepository
    member _.LendingRepository = lendingRepo :> ILendingRepository
    
    /// Get concrete implementations for seeding data
    member _.InMemoryAuthorRepository = authorRepo
    member _.InMemoryCategoryRepository = categoryRepo
    member _.InMemoryBookRepository = bookRepo
    member _.InMemoryLendingRepository = lendingRepo

/// Service factory for creating domain services
type ServiceFactory(repositoryFactory: RepositoryFactory) =
    
    member _.AuthorService = 
        AuthorService(repositoryFactory.AuthorRepository)
    
    member _.CategoryService = 
        CategoryService(repositoryFactory.CategoryRepository)
    
    member _.BookService = 
        BookService(
            repositoryFactory.BookRepository,
            repositoryFactory.AuthorRepository,
            repositoryFactory.CategoryRepository,
            repositoryFactory.LendingRepository
        )
    
    member _.LendingService = 
        LendingService(repositoryFactory.LendingRepository)
    
    member this.CommandHandlers = 
        CommandHandlers(
            this.AuthorService,
            this.CategoryService,
            this.BookService
        )
    
    member this.QueryHandlers = 
        QueryHandlers(
            this.AuthorService,
            this.CategoryService,
            this.BookService,
            this.LendingService
        )
