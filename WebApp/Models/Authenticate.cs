namespace WebApp.Models
{
    public class Authenticate
    {
        public string Provider { get; private set; }

        public Authenticate(string provider)
        {
            Provider = provider;
        }
    }
}