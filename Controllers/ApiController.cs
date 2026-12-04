using Microsoft.AspNetCore.Mvc;
using ProjetoNovo.Data;
using ProjetoNovo.Models;

namespace ProjetoNovo.Controllers
{
    [ApiController]
    [Route("api/Api")]
    public class ApiController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetCarro()
        {
            return Ok(DataCarro.Carros);
        }

        [HttpGet("{id}")]
        public IActionResult GetID(int id)
        {
            var carro = DataCarro.Carros.FirstOrDefault(c => c.Id == id);

            if(carro != null)
            {
                return Ok(carro);
            }
            else
            {
                return NotFound();
            }
            
        }

        [HttpPost]
        public IActionResult AddCarro(Carro carro)
        {
            carro.Id = DataCarro.Carros.Count() + 1;
            DataCarro.Carros.Add(carro);

            return Created();
         
        }

        [HttpPut("{id}")]
        public IActionResult UpdateCarro(int id, Carro carro)
        {
            var carroExistente = DataCarro.Carros.FirstOrDefault(c => c.Id == id);

            if (carroExistente != null)
            {
                carroExistente.Nome = carro.Nome;
                carroExistente.Preco = carro.Preco;
                carroExistente.Tipo_uso = carro.Tipo_uso;
                carroExistente.Ano = carro.Ano;
                carroExistente.Kms = carro.Kms;

                return NoContent();
            }
            else
            {
                return NotFound();
            }
            
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCarro(int id)
        {
            var carroExistente = DataCarro.Carros.FirstOrDefault(c => c.Id == id);

            if (carroExistente != null)
            {
                DataCarro.Carros.Remove(carroExistente);

                return NoContent();
            }
            else
            {
                return NotFound();
            }
         
        }
    }
}
