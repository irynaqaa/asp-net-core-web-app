namespace WebApp.Services
{
    using System;
    using System.IO;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Hosting;

    public class GetPageResult
    {
        public async Task<string> FetchIndexPage(IWebHostEnvironment env)
        {
            string filePath = Path.Combine(env.ContentRootPath, "index.html");
            try
            {
                return await File.ReadAllTextAsync(filePath);
            }
            catch (FileNotFoundException)
            {
                return "Error: File not found.";
            }
            catch (UnauthorizedAccessException)
            {
                return "Error: Access denied.";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
    }
}