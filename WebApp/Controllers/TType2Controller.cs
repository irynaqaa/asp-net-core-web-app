

using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TType2Controller : ControllerBase
    {
        [HttpPost]
        public IActionResult CreateTType2Instance([FromBody] TType2 tType2)
        {
            try
            {
                TType2 newTType2 = new TType2
                {
                    Id = Guid.NewGuid(),
                    Name = tType2.Name,
                    Description = tType2.Description,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                return CreatedAtAction(nameof(CreateTType2Instance), new { id = newTType2.Id }, newTType2);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }

    public class TType2
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}