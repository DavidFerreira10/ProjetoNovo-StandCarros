using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProjetoNovo.Models;
using ProjetoNovo.Models.dados;
using ProjetoNovo.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;


namespace ProjetoNovo.Controllers;
public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext context)
    {
        _db = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Comprar()
    {
        return View();
    }

    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> Vender(string? marca)
    {
        var carros = await _db.Carros.ToListAsync();

        var dados = new dadosViewModel
        {
            Carros = carros,
            Cliente = new Cliente("David", "ola@gmail.com")
        };

        if (!string.IsNullOrWhiteSpace(marca))
        {
            dados.Carros = dados.Carros.Where(c => c.Nome!.Contains(marca,StringComparison.OrdinalIgnoreCase)).ToList();
        }
        return View(dados);
    }
    public IActionResult Alugar()
    {
        return View();
    }
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult AdicionarAutomovel()
    {   
        
        return View();
    }
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> AdicionarAutomovel(Carro carro)
    {   
        _db.Carros.Add(carro);

        await _db.SaveChangesAsync();
        
        return RedirectToAction("Vender");
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {   

        var carro = await _db.Carros.FindAsync(id);

        if (carro == null)
        {
            return NotFound();
        }

        return View(carro);
        
    }
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Editar(Carro carro)
    {   

        var carroExistente = await _db.Carros.FindAsync(carro.Id);

        if (carroExistente != null)
        {
            carroExistente.Nome = carro.Nome;
            carroExistente.Preco = carro.Preco;
            carroExistente.Tipo_uso = carro.Tipo_uso;
            carroExistente.Ano = carro.Ano;
            carroExistente.Kms = carro.Kms;

            await _db.SaveChangesAsync();
        }
        
        return RedirectToAction("Vender");
    }
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Apagar(int id)
    {   

        var carro = await _db.Carros.FindAsync(id);

        if (carro == null)
        {
            return NotFound();
        }

        return View(carro);
        
    }
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Apagar(Carro carro)
    {   

        var carro1 = await _db.Carros.FindAsync(carro.Id);

        if (carro1 == null)
        {
            return NotFound();
        }

        _db.Carros.Remove(carro1);

        await _db.SaveChangesAsync();
        
        return RedirectToAction("Vender");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
