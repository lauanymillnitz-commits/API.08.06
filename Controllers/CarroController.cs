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
    public class CarroController : ControllerBase
    {
          private static List<Carros> carros = new List<Carros>()
        {
            new Carros
            {
                Id = 1,
                Modelo = "Civic",
                Marca = "Honda",
                Ano = 2022,
                Disponivel = true
            },
            new Carros
            {
                Id = 2,
                Modelo = "Civic",
                Marca = "Honda",
                Ano = 2022,
                Disponivel = false
            },
        };

       [HttpGet("ObterCarrosDisponiveis")]
        public IActionResult ObterCarrosDisponiveis()
        {
            return Ok(carros);
        }
    }
}