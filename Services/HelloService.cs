using System;

namespace YourProject.Services
{
    public class HelloRequest
    {
        public string Name { get; set; }
    }

    public class HelloResponse
    {
        public string Result { get; set; }
    }

    public class HelloService
    {
        public HelloResponse Any(HelloRequest request)
        {
            return new HelloResponse { Result = "Hello, " + request.Name };
        }
    }
}
