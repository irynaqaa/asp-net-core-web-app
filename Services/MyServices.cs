using System;
using System.Threading.Tasks;

namespace YourNamespace.Services
{
    public class MyServices
    {
        public HelloResponse Any(HelloRequest request)
        {
            return new HelloResponse
            {
                Result = "Hello, " + request.Name
            };
        }
    }
}
