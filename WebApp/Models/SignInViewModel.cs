using System;

namespace WebApp.Models
{
    public class SignInViewModel
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool RememberMe { get; set; } = true;
        public string ResponseStatus { get; set; }
    }
}
