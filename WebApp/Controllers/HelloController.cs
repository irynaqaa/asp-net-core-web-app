namespace WebApp.Controllers

open Microsoft.AspNetCore.Mvc
open System

type HelloRequest = {
    Name: string
}

type GreetingResponse = {
    Message: string
}

type HelloService() =
    member this.GenerateGreeting(request: HelloRequest) =
        if String.IsNullOrWhiteSpace(request.Name) then
            { Message = "Hello, World!" }
        else
            { Message = $"Hello, {request.Name}!" }

[<ApiController>]
[<Route("[controller]")>]
type HelloController(service: HelloService) =
    inherit ControllerBase()

    [<HttpPost>]
    member this.Any([<FromBody>] request: HelloRequest) =
        try
            let response = service.GenerateGreeting(request)
            this.Ok(response) :> IActionResult
        with
        | ex ->
            this.StatusCode(500, "An error occurred while processing your request.") :> IActionResult