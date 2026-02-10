namespace WebApp.Services
{
    public interface IGreetingService
    {
        GreetingResponse Greet(GreetingRequest request);
    }
}