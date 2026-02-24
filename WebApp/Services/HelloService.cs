namespace WebApp.Services
{
    using System;

    public class HelloRequest
    {
        public string UserName { get; set; }
    }

    public class GreetingResponse
    {
        public string Message { get; set; }
        public string Status { get; set; }
    }

    public class HelloService
    {
        public GreetingResponse GenerateGreeting(HelloRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            string message;
            string status;

            if (string.IsNullOrWhiteSpace(request.UserName))
            {
                message = "Hello, Guest!";
                status = "warning";
            }
            else
            {
                message = $"Hello, {request.UserName}!";
                status = "success";
            }

            LogGreetingGeneration(status);
            return new GreetingResponse { Message = message, Status = status };
        }

        private void LogGreetingGeneration(string status)
        {
            // Logging logic here (e.g., using a logging framework)
        }
    }
}