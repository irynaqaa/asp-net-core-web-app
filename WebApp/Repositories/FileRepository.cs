

using System;
using System.IO;
using System.Text;
using Microsoft.Extensions.Logging;

namespace WebApp.Repositories
{
    public class FileRepository
    {
        private readonly ILogger<FileRepository> _logger;

        public FileRepository(ILogger<FileRepository> logger)
        {
            _logger = logger;
        }

        public string GetFileContent(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                _logger.LogError("File path is null or empty.");
                throw new ArgumentException("File path is null or empty.", nameof(filePath));
            }

            try
            {
                return File.ReadAllText(filePath);
            }
            catch (FileNotFoundException ex)
            {
                _logger.LogError(ex, "File not found.");
                throw;
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogError(ex, "Access denied to the file.");
                throw;
            }
            catch (IOException ex)
            {
                _logger.LogError(ex, "An error occurred while reading the file.");
                throw;
            }
        }
    }
}