namespace Infrastructure

open System
open Domain
open Shared

module SampleData =
    
    /// Create sample authors
    let createSampleAuthors() =
        [
            match Author.create "J.K." "Rowling" (Some "jk.rowling@example.com") (Some "British author, best known for the Harry Potter series") (Some (DateTime(1965, 7, 31))) with
            | Ok author -> { author with Id = AuthorId (Guid.Parse("11111111-1111-1111-1111-111111111111")) }
            | Error _ -> failwith "Failed to create sample author"
            
            match Author.create "George" "Orwell" (Some "george.orwell@example.com") (Some "English novelist and essayist") (Some (DateTime(1903, 6, 25))) with
            | Ok author -> { author with Id = AuthorId (Guid.Parse("22222222-2222-2222-2222-222222222222")) }
            | Error _ -> failwith "Failed to create sample author"
            
            match Author.create "Agatha" "Christie" (Some "agatha.christie@example.com") (Some "English writer known for detective novels") (Some (DateTime(1890, 9, 15))) with
            | Ok author -> { author with Id = AuthorId (Guid.Parse("33333333-3333-3333-3333-333333333333")) }
            | Error _ -> failwith "Failed to create sample author"
            
            match Author.create "Isaac" "Asimov" (Some "isaac.asimov@example.com") (Some "American writer and professor of biochemistry") (Some (DateTime(1920, 1, 2))) with
            | Ok author -> { author with Id = AuthorId (Guid.Parse("44444444-4444-4444-4444-444444444444")) }
            | Error _ -> failwith "Failed to create sample author"
        ]
    
    /// Create sample categories
    let createSampleCategories() =
        [
            match Category.create "Fantasy" (Some "Fantasy fiction and magical realism") with
            | Ok category -> { category with Id = CategoryId (Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa")) }
            | Error _ -> failwith "Failed to create sample category"
            
            match Category.create "Science Fiction" (Some "Science fiction and speculative fiction") with
            | Ok category -> { category with Id = CategoryId (Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb")) }
            | Error _ -> failwith "Failed to create sample category"
            
            match Category.create "Mystery" (Some "Mystery and detective fiction") with
            | Ok category -> { category with Id = CategoryId (Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc")) }
            | Error _ -> failwith "Failed to create sample category"
            
            match Category.create "Dystopian" (Some "Dystopian and political fiction") with
            | Ok category -> { category with Id = CategoryId (Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd")) }
            | Error _ -> failwith "Failed to create sample category"
            
            match Category.create "Young Adult" (Some "Young adult fiction") with
            | Ok category -> { category with Id = CategoryId (Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee")) }
            | Error _ -> failwith "Failed to create sample category"
        ]
    
    /// Create sample books
    let createSampleBooks() =
        let authors = createSampleAuthors()
        let categories = createSampleCategories()
        
        let jkRowlingId = authors.[0].Id
        let georgeOrwellId = authors.[1].Id
        let agathaChristieId = authors.[2].Id
        let isaacAsimovId = authors.[3].Id
        
        let fantasyId = categories.[0].Id
        let sciFiId = categories.[1].Id
        let mysteryId = categories.[2].Id
        let dystopianId = categories.[3].Id
        let yaId = categories.[4].Id
        
        [
            match Book.create "Harry Potter and the Philosopher's Stone" "978-0747532699" [jkRowlingId] [fantasyId; yaId] (DateTime(1997, 6, 26)) 223 (Some "The first book in the Harry Potter series") with
            | Ok book -> { book with Id = BookId (Guid.Parse("10000000-0000-0000-0000-000000000001")) }
            | Error _ -> failwith "Failed to create sample book"
            
            match Book.create "Harry Potter and the Chamber of Secrets" "978-0747538493" [jkRowlingId] [fantasyId; yaId] (DateTime(1998, 7, 2)) 251 (Some "The second book in the Harry Potter series") with
            | Ok book -> { book with Id = BookId (Guid.Parse("10000000-0000-0000-0000-000000000002")) }
            | Error _ -> failwith "Failed to create sample book"
            
            match Book.create "1984" "978-0451524935" [georgeOrwellId] [dystopianId; sciFiId] (DateTime(1949, 6, 8)) 328 (Some "A dystopian social science fiction novel") with
            | Ok book -> { book with Id = BookId (Guid.Parse("10000000-0000-0000-0000-000000000003")) }
            | Error _ -> failwith "Failed to create sample book"
            
            match Book.create "Animal Farm" "978-0451526342" [georgeOrwellId] [dystopianId] (DateTime(1945, 8, 17)) 112 (Some "An allegorical novella about farm animals") with
            | Ok book -> { book with Id = BookId (Guid.Parse("10000000-0000-0000-0000-000000000004")) }
            | Error _ -> failwith "Failed to create sample book"
            
            match Book.create "Murder on the Orient Express" "978-0062693662" [agathaChristieId] [mysteryId] (DateTime(1934, 1, 1)) 256 (Some "A detective novel featuring Hercule Poirot") with
            | Ok book -> { book with Id = BookId (Guid.Parse("10000000-0000-0000-0000-000000000005")) }
            | Error _ -> failwith "Failed to create sample book"
            
            match Book.create "The Murder of Roger Ackroyd" "978-0062073563" [agathaChristieId] [mysteryId] (DateTime(1926, 6, 1)) 288 (Some "A detective novel featuring Hercule Poirot") with
            | Ok book -> { book with Id = BookId (Guid.Parse("10000000-0000-0000-0000-000000000006")) }
            | Error _ -> failwith "Failed to create sample book"
            
            match Book.create "Foundation" "978-0553293357" [isaacAsimovId] [sciFiId] (DateTime(1951, 5, 1)) 244 (Some "The first novel in the Foundation series") with
            | Ok book -> { book with Id = BookId (Guid.Parse("10000000-0000-0000-0000-000000000007")) }
            | Error _ -> failwith "Failed to create sample book"
            
            match Book.create "I, Robot" "978-0553294385" [isaacAsimovId] [sciFiId] (DateTime(1950, 12, 2)) 253 (Some "A collection of nine science fiction short stories") with
            | Ok book -> { book with Id = BookId (Guid.Parse("10000000-0000-0000-0000-000000000008")) }
            | Error _ -> failwith "Failed to create sample book"
        ]
    
    /// Create sample lending records
    let createSampleLendingRecords() =
        let books = createSampleBooks()
        let harryPotter1Id = books.[0].Id
        let book1984Id = books.[2].Id
        
        [
            match LendingRecord.create harryPotter1Id "alice@example.com" (DateTime.UtcNow.AddDays(-10.0)) (DateTime.UtcNow.AddDays(4.0)) with
            | Ok record -> record
            | Error _ -> failwith "Failed to create sample lending record"
            
            match LendingRecord.create book1984Id "bob@example.com" (DateTime.UtcNow.AddDays(-20.0)) (DateTime.UtcNow.AddDays(-6.0)) with
            | Ok record -> { record with IsOverdue = true }
            | Error _ -> failwith "Failed to create sample lending record"
        ]
    
    /// Seed the repositories with sample data
    let seedRepositories (repositoryFactory: RepositoryFactory) =
        // Seed authors
        let authors = createSampleAuthors()
        authors |> List.iter repositoryFactory.InMemoryAuthorRepository.AddAuthor
        
        // Seed categories
        let categories = createSampleCategories()
        categories |> List.iter repositoryFactory.InMemoryCategoryRepository.AddCategory
        
        // Seed books
        let books = createSampleBooks()
        books |> List.iter repositoryFactory.InMemoryBookRepository.AddBook
        
        // Update some books to be checked out
        let updatedBooks = 
            books 
            |> List.mapi (fun i book ->
                match i with
                | 0 -> // Harry Potter 1 - checked out
                    match Book.checkOut "alice@example.com" (DateTime.UtcNow.AddDays(4.0)) book with
                    | Ok updatedBook -> updatedBook
                    | Error _ -> book
                | 2 -> // 1984 - overdue
                    match Book.checkOut "bob@example.com" (DateTime.UtcNow.AddDays(-6.0)) book with
                    | Ok updatedBook -> updatedBook
                    | Error _ -> book
                | 4 -> // Murder on Orient Express - reserved
                    match Book.reserve "charlie@example.com" book with
                    | Ok updatedBook -> updatedBook
                    | Error _ -> book
                | _ -> book
            )
        
        // Update books in repository
        updatedBooks |> List.iter repositoryFactory.InMemoryBookRepository.AddBook
        
        // Seed lending records
        let lendingRecords = createSampleLendingRecords()
        lendingRecords |> List.iter repositoryFactory.InMemoryLendingRepository.AddLendingRecord
        
        printfn "Sample data seeded successfully!"
        printfn "- %d authors" (List.length authors)
        printfn "- %d categories" (List.length categories)
        printfn "- %d books" (List.length books)
        printfn "- %d lending records" (List.length lendingRecords)
