open System
open Falco
open Falco.Routing
open Microsoft.AspNetCore.Builder

let status =
    {|
        service = "fsharp-falco"
        databaseConfigured = not (String.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("DATABASE_URL")))
    |}

let endpoints =
    [
        get "/" (Response.ofJson status)
        get "/healthz" (Response.ofJson status)
    ]

[<EntryPoint>]
let main args =
    let builder = WebApplication.CreateBuilder(args)
    let app = builder.Build()
    app.UseRouting().UseFalco(endpoints).Run()
    0
