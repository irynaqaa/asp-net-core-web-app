namespace Models
{
    public class HelloResponse
    {
        public string Result { get; set; }

        public HelloResponse(string result)
        {
            Result = result;
        }
    }
}
