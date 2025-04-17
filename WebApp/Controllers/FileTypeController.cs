

using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileTypeController : ControllerBase
    {
        private Dictionary<string, string> fileTypes = new Dictionary<string, string>
        {
            { ".txt", "Text File" },
            { ".doc", "Word Document" },
            { ".docx", "Word Document" },
            { ".xls", "Excel Spreadsheet" },
            { ".xlsx", "Excel Spreadsheet" },
            { ".ppt", "PowerPoint Presentation" },
            { ".pptx", "PowerPoint Presentation" },
            { ".pdf", "Portable Document Format" },
            { ".jpg", "JPEG Image" },
            { ".jpeg", "JPEG Image" },
            { ".png", "PNG Image" },
            { ".gif", "GIF Image" },
            { ".bmp", "BMP Image" },
            { ".mp3", "MP3 Audio" },
            { ".wav", "WAV Audio" },
            { ".mp4", "MP4 Video" },
            { ".avi", "AVI Video" },
            { ".mov", "QuickTime Movie" },
            { ".zip", "Zip Archive" },
            { ".rar", "RAR Archive" },
            { ".7z", "7-Zip Archive" }
        };

        [HttpGet]
        public IActionResult GetFileType(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    return BadRequest("File path is required");
                }

                string fileExtension = Path.GetExtension(filePath);

                if (string.IsNullOrEmpty(fileExtension))
                {
                    return Ok("Unknown File Type");
                }

                if (fileTypes.TryGetValue(fileExtension.ToLower(), out string fileType))
                {
                    return Ok(fileType);
                }
                else
                {
                    return Ok("Unknown File Type");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}