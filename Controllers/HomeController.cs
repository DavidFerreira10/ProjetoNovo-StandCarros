using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProjetoNovo.Models;
using ProjetoNovo.Models.dados;

namespace ProjetoNovo.Controllers;



public class HomeController : Controller
{

    private static readonly List<Carro> listaCarros = new();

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

    public IActionResult Vender(string? marca)
    {
        if (listaCarros.Count == 0)
        {
            listaCarros.Add(new Carro("Ferrari 812", 300000, "Novo", 2025, 1000,1));
            listaCarros.Add(new Carro("Bugatti Chiron", 2000000, "Novo", 2026, 1056,2));
            listaCarros.Add(new Carro("Ford Mustang", 150000, "Novo", 2025, 1547,3));
            listaCarros.Add(new Carro("Audi A4", 3000, "Usado", 2003, 154700,4));
            listaCarros.Add(new Carro("Toyota Yaris", 2700, "Usado", 2006, 2013654,5));
            listaCarros.Add(new Carro("Ford Focus", 1500, "Usado", 2013, 197584,6));
        }

        var dados = new dadosViewModel
        {
            Carros = listaCarros.ToList(),
            Cliente = new Cliente("David", "ola@gmail.com")
        };

        List<Carro> carfilter = new List<Carro>();

        if (!string.IsNullOrWhiteSpace(marca))
        {
            foreach (var carro in dados.Carros)
            {
                if(carro.Nome!.Contains(marca, StringComparison.OrdinalIgnoreCase))
                {
                    carfilter.Add(carro);
                }
            }
            dados.Carros = carfilter;
        }  

        return View(dados);
    }
    public IActionResult Alugar()
    {
        return View();
    }

    [HttpGet]
    public IActionResult AdicionarAutomovel()
    {   
        
        return View();
    }

    [HttpPost]
    public IActionResult AdicionarAutomovel(Carro carro)
    {   
        carro.Id = listaCarros.Count() + 1;
        listaCarros.Add(carro);
        
        return RedirectToAction("Vender");
    }
    [HttpGet]
    public IActionResult Editar(int id)
    {   

        var carro1 = new Carro();
       
        foreach (var carro in listaCarros)
        {
            if(id == carro.Id)
            {
                carro1 = carro;
                break;
            }
        }

        return View(carro1);
        
    }

    [HttpPost]
    public IActionResult Editar(Carro carro)
    {   

        var carroExistente = listaCarros.FirstOrDefault(c => c.Id == carro.Id);

        if (carroExistente != null)
        {
            carroExistente.Nome = carro.Nome;
            carroExistente.Preco = carro.Preco;
            carroExistente.Tipo_uso = carro.Tipo_uso;
            carroExistente.Ano = carro.Ano;
            carroExistente.Kms = carro.Kms;
        }
        
        return RedirectToAction("Vender");
    }

    [HttpGet]
    public IActionResult Apagar(int id)
    {   

        var carro1 = new Carro();
       
        foreach (var carro in listaCarros)
        {
            if(id == carro.Id)
            {
                carro1 = carro;
                break;
            }
        }

        return View(carro1);
        
    }

    [HttpPost]
    public IActionResult Apagar(Carro carro)
    {   

        var carroExistente = listaCarros.FirstOrDefault(c => c.Id == carro.Id);

        if (carroExistente != null)
        {
            listaCarros.Remove(carroExistente);
        }
        
        return RedirectToAction("Vender");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
