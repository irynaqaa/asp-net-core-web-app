using System.Collections.Generic;

namespace WebApp.Services
{
    public class PasswordFilterService
    {
        private readonly List<string> sensitiveKeywords = new List<string> { "password", "passwd", "pass" };
        public bool IsPasswordFilteringEnabled { get; set; }

        public void FilterPasswords(IDictionary<string, string> formData)
        {
            if (!IsPasswordFilteringEnabled)
            {
                return;
            }

            foreach (var key in formData.Keys)
            {
                if (sensitiveKeywords.Contains(key.ToLower()))
                {
                    formData[key] = "********";
                }
            }
        }
    }
}