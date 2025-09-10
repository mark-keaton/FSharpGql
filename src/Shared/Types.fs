namespace Shared

open System

/// Domain error types
type DomainError =
    | ValidationError of string
    | NotFoundError of string
    | DuplicateError of string
    | BusinessRuleViolation of string

/// Common identifier types
[<Struct>]
type BookId = BookId of Guid

[<Struct>]
type AuthorId = AuthorId of Guid

[<Struct>]
type CategoryId = CategoryId of Guid

/// Non-empty string type for validation
type NonEmptyString = private NonEmptyString of string

module NonEmptyString =
    let create (value: string) =
        if String.IsNullOrWhiteSpace(value) then
            Error (ValidationError "Value cannot be null or empty")
        else
            Ok (NonEmptyString value)
    
    let value (NonEmptyString str) = str

/// Email type with validation
type Email = private Email of string

module Email =
    let create (value: string) =
        if String.IsNullOrWhiteSpace(value) then
            Error (ValidationError "Email cannot be null or empty")
        elif not (value.Contains("@")) then
            Error (ValidationError "Invalid email format")
        else
            Ok (Email value)
    
    let value (Email email) = email

/// Positive integer type
type PositiveInt = private PositiveInt of int

module PositiveInt =
    let create (value: int) =
        if value <= 0 then
            Error (ValidationError "Value must be positive")
        else
            Ok (PositiveInt value)
    
    let value (PositiveInt i) = i

/// Date range type
type DateRange = {
    StartDate: DateTime
    EndDate: DateTime
}

module DateRange =
    let create startDate endDate =
        if startDate > endDate then
            Error (ValidationError "Start date must be before end date")
        else
            Ok { StartDate = startDate; EndDate = endDate }
