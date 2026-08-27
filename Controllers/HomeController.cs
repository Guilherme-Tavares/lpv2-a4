using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortalCorporativo.Models;

namespace PortalCorporativo.Controllers;

public class HomeController : Controller
{
    private static readonly List<ServicoModel> _servicos = new()
    {
        new ServicoModel { Id = 1, Nome = "Consultoria 1", Descricao = "Consultoria especializada 1", Preco = 4500.00m, Disponivel = true },
        new ServicoModel { Id = 2, Nome = "Consultoria 2", Descricao = "Consultoria especializada 2", Preco = 8000.00m, Disponivel = false },
        new ServicoModel { Id = 3, Nome = "Consultoria 3", Descricao = "Consultoria especializada 3", Preco = 6500.00m, Disponivel = true }
    };
    
    public IActionResult Index()
    {
        return View(_servicos);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}