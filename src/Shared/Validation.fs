namespace Shared

open System

module Validation =
    
    /// Validate that a string is not null or empty
    let validateNonEmpty fieldName (value: string) =
        if String.IsNullOrWhiteSpace(value) then
            Error (ValidationError $"{fieldName} cannot be null or empty")
        else
            Ok value
    
    /// Validate that a number is positive
    let validatePositive fieldName (value: int) =
        if value <= 0 then
            Error (ValidationError $"{fieldName} must be positive")
        else
            Ok value
    
    /// Validate that a number is within a range
    let validateRange fieldName min max (value: int) =
        if value < min || value > max then
            Error (ValidationError $"{fieldName} must be between {min} and {max}")
        else
            Ok value
    
    /// Validate email format
    let validateEmail fieldName (value: string) =
        if String.IsNullOrWhiteSpace(value) then
            Error (ValidationError $"{fieldName} cannot be null or empty")
        elif not (value.Contains("@") && value.Contains(".")) then
            Error (ValidationError $"{fieldName} must be a valid email address")
        else
            Ok value
    
    /// Validate that a date is not in the past
    let validateFutureDate fieldName (value: DateTime) =
        if value <= DateTime.Now then
            Error (ValidationError $"{fieldName} must be in the future")
        else
            Ok value
    
    /// Validate that a date range is valid
    let validateDateRange startFieldName endFieldName (startDate: DateTime) (endDate: DateTime) =
        if startDate >= endDate then
            Error (ValidationError $"{startFieldName} must be before {endFieldName}")
        else
            Ok (startDate, endDate)
    
    /// Validate that a list is not empty
    let validateNonEmptyList fieldName (list: 'a list) =
        if List.isEmpty list then
            Error (ValidationError $"{fieldName} cannot be empty")
        else
            Ok list
    
    /// Validate that a value is not null
    let validateNotNull fieldName (value: 'a option) =
        match value with
        | None -> Error (ValidationError $"{fieldName} cannot be null")
        | Some v -> Ok v
    
    /// Combine multiple validation results
    let validateAll validations =
        validations
        |> List.fold (fun acc validation ->
            match acc, validation with
            | Ok values, Ok value -> Ok (value :: values)
            | Error errors, Ok _ -> Error errors
            | Ok _, Error error -> Error [error]
            | Error errors, Error error -> Error (error :: errors)
        ) (Ok [])
        |> Result.map List.rev
    
    /// Apply validation and collect all errors
    let validate validationFunctions value =
        validationFunctions
        |> List.map (fun f -> f value)
        |> validateAll
        |> Result.map (fun _ -> value)

/// Computation expression for validation
type ValidationBuilder() =
    member _.Return(x) = Ok x
    member _.Bind(x, f) = Result.bind f x
    member _.ReturnFrom(x) = x

[<AutoOpen>]
module ValidationCE =
    let validation = ValidationBuilder()
