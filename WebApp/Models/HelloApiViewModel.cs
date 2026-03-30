namespace WebApp.Models
{
    public class HelloApiViewModel
    {
        public string Name { get; set; }
        public string Result { get; set; }

        public HelloApiViewModel()
        {
            Result = string.Empty;
        }
    }
}
