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
    public class UsuarioController : ControllerBase
    {
        [HttpGet("usuario")]
        public IActionResult ObterUsuario()
        {
            var usuario = new
            {
                nome = "Thiago",
                idade = 30
            };
            
            return Ok(usuario);
        }
    }
}