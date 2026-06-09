using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
     [ApiController]
[Route("[controller]")]
public class StatusController : ControllerBase
{
    [HttpGet("ObterListastatus")]
    public IActionResult ObterListaStatus()
    {
        string[] filmes = { "Vingadores", "Matrix", "Interestelar" };
        return Ok(filmes);
    }
}

}