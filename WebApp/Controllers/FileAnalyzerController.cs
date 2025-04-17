

using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileAnalyzerController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> AnalyzeFileContent(FileStream file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file provided");
            }

            var fileType = file.ContentType;
            var fileExtension = Path.GetExtension(file.Name);
            var language = GetLanguage(fileExtension);
            var importableElements = await GetImportableElements(file);

            var fileInfo = new
            {
                FileType = fileType,
                Language = language,
                ImportableElements = importableElements
            };

            return Json(fileInfo);
        }

        private string GetLanguage(string fileExtension)
        {
            switch (fileExtension)
            {
                case ".cs":
                    return "C#";
                case ".java":
                    return "Java";
                case ".py":
                    return "Python";
                default:
                    return "Unknown";
            }
        }

        private async Task<object> GetImportableElements(FileStream file)
        {
            using (var reader = new StreamReader(file))
            {
                var fileContent = await reader.ReadToEndAsync();
                var importableElements = new string[0];

                if (fileContent.Contains("using"))
                {
                    importableElements = fileContent.Split(new[] { "using" }, StringSplitOptions.None)
                        .Select(x => x.Trim())
                        .Where(x => x.StartsWith("System") || x.StartsWith("Microsoft"))
                        .ToArray();
                }

                return importableElements;
            }
        }
    }
}