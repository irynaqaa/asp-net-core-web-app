

using System;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;

namespace WebApp.Controllers
{
    public class FileDetailsController : ControllerBase
    {
        private readonly ILogger<FileDetailsController> _logger;

        public FileDetailsController(ILogger<FileDetailsController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetFileDetails(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    return BadRequest("File path is required");
                }

                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("File not found");
                }

                var fileDetailsService = new FileDetailsService();
                var fileDetails = fileDetailsService.GetFileDetails(filePath);

                return Json(fileDetails);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting file details");
                return StatusCode(500, "Internal Server Error");
            }
        }
    }

    public class FileDetailsService
    {
        public FileDetails GetFileDetails(string filePath)
        {
            var fileInfo = new FileInfo(filePath);
            var fileDetails = new FileDetails
            {
                Name = fileInfo.Name,
                Size = fileInfo.Length,
                LastModified = fileInfo.LastWriteTime
            };

            return fileDetails;
        }
    }

    public class FileDetails
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("size")]
        public long Size { get; set; }

        [JsonPropertyName("lastModified")]
        public DateTime LastModified { get; set; }
    }
}