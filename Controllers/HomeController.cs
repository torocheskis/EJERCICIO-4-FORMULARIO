using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EJERCICIO4.Models;

namespace EJERCICIO4.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Prestamo()
    {
        return View();
    }

    public IActionResult EvaluarPrestamo(string nombre, int edad, int dni, string trabaja, string empleo, int ingreso, string deudas, int monto, string plazo, string terminos)
    {
        bool apto = true;

        if (edad < 18)
        {
            apto = false;
        }

        if (trabaja == "No")
        {
            apto = false;
        }
    
        if (ingreso < 250000)
        {
            apto = false;
        }

        if (monto > ingreso * 5)
        {
            apto = false;
        }

        if (deudas == "Si")
        {
            apto = false;
        }

        if (terminos == null)
        {
            apto = false;
        }

        ViewBag.Nombre = nombre;
        ViewBag.Resultado = apto ? "APTO PARA PRÉSTAMO" : "NO APTO PARA PRÉSTAMO";

        return View("ResultadoPrestamo");
    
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
