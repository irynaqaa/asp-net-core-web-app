

using Microsoft.AspNetCore.Mvc;
using System;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TypeController : ControllerBase
    {
        [HttpGet("CallOverriddenMethod")]
        public IActionResult CallOverriddenMethod()
        {
            try
            {
                Type2 type2 = new Type2();
                string result = type2.CallMethod();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }

    public class Type1
    {
        public virtual string CallMethod()
        {
            return "Type1";
        }
    }

    public class Type2 : Type1
    {
        public override string CallMethod()
        {
            return "Type2";
        }
    }
}