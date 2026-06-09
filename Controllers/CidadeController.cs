using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    
    [ApiController]
    [Route("[controller]")]
    public class CidadeController : ControllerBase
   {
          private static List<Cidades> cidades = new List<Cidades>()
        {
            new Cidades
            {
                Id = 1,
                Nome = "Caxias do Sul"
            },
          
        };

       [HttpGet("ObterCidade")]
        public IActionResult ObterCidades()
        {
            return Ok(cidades);
        }
    }
}