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
    public class AlunoController : ControllerBase
    {
        private static List<Alunos> produtos = new List<Alunos>()
        {
            new Alunos
            {
                Id = 1,
                Nome = "Lauany"
            },
            new Alunos
            {
                Id = 2,
                Nome = "Penelope",
            },
        };

        [HttpGet("ObterListaAlunos")]
        public IActionResult ObterListaAlunos()
        {
            
            return Ok(produtos);
        }
    }
}