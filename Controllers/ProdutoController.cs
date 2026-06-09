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
    public class ProdutoController : ControllerBase
    {
        private static List<Produtos> produtos = new List<Produtos>()
        {
            new Produtos
            {
                Id = 1,
                Nome = "Notebook",
                Valor = 3500,
            },
            new Produtos
            {
                Id = 2,
                Nome = "Secador",
                Valor = 350,
            },
        };

        [HttpGet("ObterListaProdutos")]
        public IActionResult ObterListaProdutos()
        {
            
            return Ok(produtos);
        }
    }
}