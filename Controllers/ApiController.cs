using Microsoft.AspNetCore.Mvc;
using ProjetoNovo.Data;
using ProjetoNovo.Models;
using Microsoft.EntityFrameworkCore;

namespace ProjetoNovo.Controllers
{
    [ApiController]
    [Route("api/Api")]
    public class ApiController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ApiController(AppDbContext context)
        {
            _db = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetCarro()
        {
            var carros = await _db.Carros.ToListAsync();

            return Ok(DataCarro.Carros);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetID(int id)
        {
            var carro = await _db.Carros.FindAsync(id);

            if (carro == null)
            {
                return NotFound();
            }

            return Ok(carro);
            
        }

        [HttpPost]
        public async Task<IActionResult> AddCarro(Carro carro)
        {
            _db.Carros.Add(carro);

            await _db.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetID),
                new { id = carro.Id },
                carro
            );
         
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCarro(int id, Carro carro)
        {
            if (id != carro.Id)
            {
                return BadRequest();
            }

            var carroExistente = await _db.Carros.FindAsync(id);

            if (carroExistente == null)
            {
                return NotFound();
            }

            carroExistente.Nome = carro.Nome;
            carroExistente.Preco = carro.Preco;
            carroExistente.Tipo_uso = carro.Tipo_uso;
            carroExistente.Ano = carro.Ano;
            carroExistente.Kms = carro.Kms;

            await _db.SaveChangesAsync();

            return NoContent();
            
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCarro(int id)
        {
            var carro = await _db.Carros.FindAsync(id);

            if (carro == null)
            {
                return NotFound();
            }

            _db.Carros.Remove(carro);

            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
