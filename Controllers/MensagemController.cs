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
    public class MensagemController  : ControllerBase
    {
        
          private static List<Mensagens> cidades = new List<Mensagens>()
        {
            new Mensagens
            {
                Id = 1,
                Texto = "Caxias do Sul"
            },
          
        };

       [HttpGet("ObterTexto")]
        public IActionResult ObterTexto()
        {
            return Ok(cidades);
        }
    }
}