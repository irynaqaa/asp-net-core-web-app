

using System;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    public class FileController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetFileContent(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return BadRequest("File path is required");
            }

            if (!File.Exists(filePath))
            {
                return NotFound("File not found");
            }

            try
            {
                var fileContent = File.ReadAllText(filePath);
                return Ok(fileContent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        public IActionResult GetFileLanguage(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return BadRequest("File path is required");
            }

            if (!File.Exists(filePath))
            {
                return NotFound("File not found");
            }

            try
            {
                var fileContent = File.ReadAllText(filePath);
                var languageService = new LanguageService();
                var language = languageService.GetLanguageFromContent(fileContent);
                return Ok(language);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }

    public class LanguageService
    {
        public string GetLanguageFromContent(string content)
        {
            var javaPattern = new Regex(@"public class|import java");
            var pythonPattern = new Regex(@"def|import|print\(");
            var csharpPattern = new Regex(@"using System;|public class|namespace");

            if (javaPattern.IsMatch(content))
            {
                return "Java";
            }
            else if (pythonPattern.IsMatch(content))
            {
                return "Python";
            }
            else if (csharpPattern.IsMatch(content))
            {
                return "C#";
            }
            else
            {
                return "Unknown";
            }
        }
    }
}