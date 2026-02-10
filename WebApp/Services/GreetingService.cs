namespace WebApp.Services
{
    public class GreetingService : IGreetingService
    {
        public GreetingResponse Greet(GreetingRequest request)
        {
            var response = new GreetingResponse();
            response.Result = $"Hello, {request.Name}!";
            return response;
        }
    }
}