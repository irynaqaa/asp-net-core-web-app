

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImportableElementsController : ControllerBase
    {
        [HttpGet("GetImportableElements")]
        public IActionResult GetImportableElements(string filePath)
        {
            try
            {
                if (!System.IO.File.Exists(filePath))
                {
                    return BadRequest("Invalid file path");
                }

                string fileContent = System.IO.File.ReadAllText(filePath);
                List<string> importableElements = new List<string>();

                string[] lines = fileContent.Split('\n');
                foreach (string line in lines)
                {
                    if (line.StartsWith("import"))
                    {
                        string importElement = line.Split(' ')[1].TrimEnd(';');
                        importableElements.Add(importElement);
                    }
                }

                return Ok(JsonConvert.SerializeObject(importableElements));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}