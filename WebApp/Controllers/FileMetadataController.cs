

using System;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileMetadataController : ControllerBase
    {
        private readonly ILogger<FileMetadataController> _logger;
        private readonly FileMetadataExtractor _fileMetadataExtractor;

        public FileMetadataController(ILogger<FileMetadataController> logger, FileMetadataExtractor fileMetadataExtractor)
        {
            _logger = logger;
            _fileMetadataExtractor = fileMetadataExtractor;
        }

        [HttpGet]
        public IActionResult GetFileMetadata(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                _logger.LogError($"File path is null or empty: {filePath}");
                return BadRequest("File path is required");
            }

            if (Directory.Exists(filePath))
            {
                _logger.LogError($"File path is a directory: {filePath}");
                return BadRequest("File path cannot be a directory");
            }

            try
            {
                string fileContent = File.ReadAllText(filePath);
                if (string.IsNullOrEmpty(fileContent))
                {
                    _logger.LogError($"File content is null or empty: {filePath}");
                    return NotFound();
                }

                FileMetadata fileMetadata = _fileMetadataExtractor.ExtractMetadata(fileContent);
                return Ok(fileMetadata);
            }
            catch (FileNotFoundException ex)
            {
                _logger.LogError(ex, $"File not found: {filePath}");
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error extracting file metadata: {filePath}");
                return StatusCode(500);
            }
        }
    }
}