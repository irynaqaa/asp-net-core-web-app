namespace YourNamespace.Models
{
    public class HelloRequest
    {
        public string Name { get; set; }

        public HelloRequest(string name)
        {
            Name = name;
        }
    }
}
