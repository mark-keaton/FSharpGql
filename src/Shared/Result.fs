namespace Shared

type ValidationErrors = DomainError list

module Result =
    
    /// Map a function over the success value
    let map f result =
        match result with
        | Ok value -> Ok (f value)
        | Error error -> Error error
    
    /// Map a function over the error value
    let mapError f result =
        match result with
        | Ok value -> Ok value
        | Error error -> Error (f error)
    
    /// Bind operation for chaining results
    let bind f result =
        match result with
        | Ok value -> f value
        | Error error -> Error error
    
    /// Apply a function wrapped in a Result to a value wrapped in a Result
    let apply fResult xResult =
        match fResult, xResult with
        | Ok f, Ok x -> Ok (f x)
        | Error e, _ -> Error e
        | _, Error e -> Error e
    
    /// Combine multiple results into a single result
    let combine results =
        let folder acc result =
            match acc, result with
            | Ok values, Ok value -> Ok (value :: values)
            | Error errors, Ok _ -> Error errors
            | Ok _, Error error -> Error [error]
            | Error errors, Error error -> Error (error :: errors)
        
        results
        |> List.fold folder (Ok [])
        |> map List.rev
    
    /// Convert a Result to an Option
    let toOption result =
        match result with
        | Ok value -> Some value
        | Error _ -> None
    
    /// Convert an Option to a Result with a default error
    let ofOption error option =
        match option with
        | Some value -> Ok value
        | None -> Error error
    
    /// Execute a side effect if the result is Ok
    let tee f result =
        match result with
        | Ok value -> 
            f value
            result
        | Error _ -> result

module Async =
    
    /// Map over an async result
    let mapResult f asyncResult = async {
        let! result = asyncResult
        return Result.map f result
    }
    
    /// Bind over an async result
    let bindResult f asyncResult = async {
        let! result = asyncResult
        match result with
        | Ok value -> return! f value
        | Error error -> return Error error
    }
