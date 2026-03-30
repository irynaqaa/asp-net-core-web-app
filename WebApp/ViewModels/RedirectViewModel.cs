using System;

namespace WebApp.ViewModels
{
    public class RedirectViewModel
    {
        public string RedirectPath { get; set; }
        public string Role { get; set; }

        public RedirectViewModel(string redirectPath, string role)
        {
            RedirectPath = redirectPath;
            Role = role;
        }
    }
}
