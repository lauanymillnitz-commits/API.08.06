using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
     [ApiController]
    [Route("[controller]")]
    public class TimeController : ControllerBase
    {
        [HttpGet("time")]
        public IActionResult ObterTimes()
        {
            string[] times = { "Grêmio", "Internacional", "Juventude" };
            
            return Ok(times);
        }
    }
}