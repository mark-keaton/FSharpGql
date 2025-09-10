open Microsoft.AspNetCore.Builder
open Microsoft.AspNetCore.Hosting
open Microsoft.Extensions.DependencyInjection
open Microsoft.Extensions.Hosting
open Microsoft.Extensions.Logging
open GraphQL.Schema
open Infrastructure.SampleData

[<EntryPoint>]
let main args =
    let builder = WebApplication.CreateBuilder(args)
    
    // Configure logging
    builder.Logging.ClearProviders() |> ignore
    builder.Logging.AddConsole() |> ignore
    
    // Configure services
    configureDependencies builder.Services
    configureGraphQL builder.Services
    
    // Add CORS for development
    builder.Services.AddCors(fun options ->
        options.AddDefaultPolicy(fun policy ->
            policy
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader()
            |> ignore
        )
    ) |> ignore
    
    let app = builder.Build()
    
    // Seed sample data
    let repositoryFactory = app.Services.GetRequiredService<Infrastructure.RepositoryFactory>()
    seedRepositories repositoryFactory
    
    // Configure the HTTP request pipeline
    if app.Environment.IsDevelopment() then
        app.UseDeveloperExceptionPage() |> ignore
    
    app.UseCors() |> ignore
    app.UseRouting() |> ignore
    
    // Map GraphQL endpoint
    app.MapGraphQL("/graphql") |> ignore
    
    // Add a simple health check endpoint
    app.MapGet("/", System.Func<string>(fun () -> 
        "F# GraphQL Library Management API is running! 📚\n" +
        "- GraphQL endpoint: /graphql\n" +
        "- Use GraphQL IDE at: /graphql (built-in Banana Cake Pop)\n" +
        "- Sample data has been loaded with authors, books, and categories."
    )) |> ignore
    
    printfn "🚀 F# GraphQL Server starting..."
    printfn "📚 Library Management API"
    printfn "🔗 GraphQL endpoint: http://localhost:5000/graphql"
    printfn "🎮 GraphQL IDE: http://localhost:5000/graphql (Banana Cake Pop)"
    printfn ""
    
    app.Run()
    
    0 // Exit code
