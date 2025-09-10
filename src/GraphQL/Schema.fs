namespace GraphQL

open Microsoft.Extensions.DependencyInjection
open HotChocolate
open HotChocolate.Types
open Infrastructure
open Domain
open Domain.QueryHelpers

/// GraphQL schema configuration
module Schema =
    
    /// Configure GraphQL services
    let configureGraphQL (services: IServiceCollection) =
        services
            .AddGraphQLServer()
            .AddQueryType<QueryResolvers>()
            .AddMutationType<MutationResolvers>()
            .AddType<AuthorTypeExtensions>()
            .AddType<BookTypeExtensions>()
            .AddType<CategoryTypeExtensions>()
            .AddType<CategoryType>()
            .AddType<BookType>()
            .AddType<LendingRecordType>()
            .AddType<ErrorType>()
        |> ignore
    
    /// Configure dependency injection
    let configureDependencies (services: IServiceCollection) =
        // Register repository factory as singleton
        services.AddSingleton<RepositoryFactory>() |> ignore
        
        // Register service factory as singleton
        services.AddSingleton<ServiceFactory>(fun serviceProvider ->
            let repositoryFactory = serviceProvider.GetRequiredService<RepositoryFactory>()
            ServiceFactory(repositoryFactory)
        ) |> ignore
        
        // Register command and query handlers
        services.AddSingleton<CommandHandlers>(fun serviceProvider ->
            let serviceFactory = serviceProvider.GetRequiredService<ServiceFactory>()
            serviceFactory.CommandHandlers
        ) |> ignore
        
        services.AddSingleton<QueryHandlers>(fun serviceProvider ->
            let serviceFactory = serviceProvider.GetRequiredService<ServiceFactory>()
            serviceFactory.QueryHandlers
        ) |> ignore
