using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProjetoNovo.Models;
using ProjetoNovo.Models.dados;
using ProjetoNovo.Data;

namespace ProjetoNovo.Controllers;
public class HomeController : Controller
{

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
        var dados = new dadosViewModel
        {
            Carros = DataCarro.Carros.ToList(),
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
        carro.Id = DataCarro.Carros.Count() + 1;
        DataCarro.Carros.Add(carro);
        
        return RedirectToAction("Vender");
    }
    [HttpGet]
    public IActionResult Editar(int id)
    {   

        var carro1 = new Carro();
       
        foreach (var carro in DataCarro.Carros)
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

        var carroExistente = DataCarro.Carros.FirstOrDefault(c => c.Id == carro.Id);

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
       
        foreach (var carro in DataCarro.Carros)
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

        var carroExistente = DataCarro.Carros.FirstOrDefault(c => c.Id == carro.Id);

        if (carroExistente != null)
        {
            DataCarro.Carros.Remove(carroExistente);
        }
        
        return RedirectToAction("Vender");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
