using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Api.Models
{
    [ApiController]
    [Route("[controller]")]
    public class FilmeController : ControllerBase
    {
   [HttpGet("ObterListaProdutos")]
        public IActionResult ObterListaProdutos()
        {
            string []filmes = {"Vingadores", "Matrix", "Interestelar"};
            return Ok(filmes);
        }
    }
}