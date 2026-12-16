using CheckCantina.Web.Models.DTOs;
using CheckCantina.Web.Models.ViewModels;
using CheckCantina.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CheckCantina.Web.Controllers;

/// <summary>
/// Controler protejat exclusiv pentru administratori — doar aceștia pot modifica meniul.
/// </summary>
[Authorize(Roles = "Admin")]
public class MenuController : Controller
{
    private readonly IMenuService _menuService;
    private readonly ICantinaReadService _cantinaReadService;

    public MenuController(IMenuService menuService, ICantinaReadService cantinaReadService)
    {
        _menuService = menuService;
        _cantinaReadService = cantinaReadService;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind(Prefix = "NewMenuItem")] CreateMenuItemDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return await ReturnCantinaDetailsWithMenuErrorsAsync(dto, cancellationToken);
        }

        var result = await _menuService.AddMenuItemAsync(dto, cancellationToken);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Nu s-a putut adăuga preparatul.");
            return await ReturnCantinaDetailsWithMenuErrorsAsync(dto, cancellationToken);
        }

        TempData["SuccessMessage"] = $"Preparatul \"{dto.Name.Trim()}\" a fost adăugat în meniu.";
        return RedirectToAction(nameof(CantinaController.Details), "Cantina", new { id = dto.CantinaId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateMenuItemDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var firstError = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault() ?? "Datele preparatului nu sunt valide.";

            TempData["ErrorMessage"] = firstError;
            return RedirectToAction(nameof(CantinaController.Details), "Cantina", new { id = dto.CantinaId });
        }

        var result = await _menuService.UpdateMenuItemAsync(dto, cancellationToken);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Nu s-a putut actualiza preparatul.";
        }
        else
        {
            TempData["SuccessMessage"] = $"Preparatul \"{dto.Name.Trim()}\" a fost actualizat.";
        }

        return RedirectToAction(nameof(CantinaController.Details), "Cantina", new { id = dto.CantinaId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleAvailability(int id, CancellationToken cancellationToken)
    {
        var result = await _menuService.ToggleAvailabilityAsync(id, cancellationToken);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Preparatul nu a fost găsit.";
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        TempData["SuccessMessage"] = "Disponibilitatea preparatului a fost actualizată.";
        return RedirectToAction(nameof(CantinaController.Details), "Cantina", new { id = result.Data });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _menuService.DeleteMenuItemAsync(id, cancellationToken);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Preparatul nu a putut fi șters.";
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        TempData["SuccessMessage"] = "Preparatul a fost eliminat din meniu.";
        return RedirectToAction(nameof(CantinaController.Details), "Cantina", new { id = result.Data });
    }

    private async Task<IActionResult> ReturnCantinaDetailsWithMenuErrorsAsync(
        CreateMenuItemDto dto,
        CancellationToken cancellationToken)
    {
        var cantina = await _cantinaReadService.GetCantinaDetailsAsync(dto.CantinaId, cancellationToken);
        if (cantina is null)
        {
            return NotFound();
        }

        var viewModel = new CantinaDetailsViewModel
        {
            Cantina = cantina,
            NewMenuItem = dto,
            NewReview = new CreateReviewDto { CantinaId = dto.CantinaId, AuthorName = User.Identity?.Name ?? string.Empty }
        };

        return View("~/Views/Cantina/Details.cshtml", viewModel);
    }
}
