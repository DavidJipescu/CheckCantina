using System.Diagnostics;
using CheckCantina.Web.Models.ViewModels;
using CheckCantina.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CheckCantina.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ICantinaReadService _cantinaReadService;

    public HomeController(ICantinaReadService cantinaReadService)
    {
        _cantinaReadService = cantinaReadService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, CancellationToken cancellationToken)
    {
        var cantinas = await _cantinaReadService.GetAllCantinasAsync(search, cancellationToken);
        ViewData["SearchTerm"] = search;
        return View(cantinas);
    }

    [HttpGet]
    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
