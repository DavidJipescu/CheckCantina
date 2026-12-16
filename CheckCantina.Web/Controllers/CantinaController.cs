using CheckCantina.Web.Models.DTOs;
using CheckCantina.Web.Models.ViewModels;
using CheckCantina.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CheckCantina.Web.Controllers;

[Authorize]
public class CantinaController : Controller
{
    private readonly ICantinaReadService _cantinaReadService;
    private readonly ICantinaWriteService _cantinaWriteService;
    private readonly IReviewService _reviewService;

    public CantinaController(
        ICantinaReadService cantinaReadService,
        ICantinaWriteService cantinaWriteService,
        IReviewService reviewService)
    {
        _cantinaReadService = cantinaReadService;
        _cantinaWriteService = cantinaWriteService;
        _reviewService = reviewService;
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var cantina = await _cantinaReadService.GetCantinaDetailsAsync(id, cancellationToken);
        if (cantina is null)
        {
            return NotFound();
        }

        var viewModel = new CantinaDetailsViewModel
        {
            Cantina = cantina,
            NewMenuItem = new CreateMenuItemDto { CantinaId = id, IsAvailable = true },
            NewReview = new CreateReviewDto
            {
                CantinaId = id,
                AuthorName = User.Identity?.Name ?? string.Empty,
                FoodRating = 5,
                StaffRating = 5,
                ExperienceRating = 5,
                HallRating = 5
            }
        };

        return View(viewModel);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View(new CreateCantinaDto());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCantinaDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var result = await _cantinaWriteService.CreateCantinaAsync(dto, cancellationToken);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Nu s-a putut crea cantina.");
            return View(dto);
        }

        TempData["SuccessMessage"] = $"Cantina \"{dto.Name.Trim()}\" a fost adăugată.";
        return RedirectToAction(nameof(Details), new { id = result.Data });
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var dto = await _cantinaReadService.GetCantinaForEditAsync(id, cancellationToken);
        if (dto is null)
        {
            return NotFound();
        }

        return View(dto);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateCantinaDto dto, CancellationToken cancellationToken)
    {
        if (id != dto.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var result = await _cantinaWriteService.UpdateCantinaAsync(dto, cancellationToken);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Nu s-a putut actualiza cantina.");
            return View(dto);
        }

        TempData["SuccessMessage"] = $"Datele cantinei \"{dto.Name.Trim()}\" au fost actualizate.";
        return RedirectToAction(nameof(Details), new { id = dto.Id });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _cantinaWriteService.DeleteCantinaAsync(id, cancellationToken);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Cantina nu a putut fi ștearsă.";
        }
        else
        {
            TempData["SuccessMessage"] = "Cantina a fost ștearsă din sistem.";
        }

        return RedirectToAction(nameof(HomeController.Index), "Home");
    }

    [HttpPost]
    [Authorize(Roles = "Student")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(
        [Bind(Prefix = "NewReview")] CreateReviewDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return await ReturnDetailsViewWithReviewErrorsAsync(dto, cancellationToken);
        }

        var result = await _reviewService.AddReviewAsync(dto, cancellationToken);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Nu s-a putut salva recenzia.");
            return await ReturnDetailsViewWithReviewErrorsAsync(dto, cancellationToken);
        }

        TempData["SuccessMessage"] = "Recenzia ta a fost publicată.";
        return RedirectToAction(nameof(Details), new { id = dto.CantinaId });
    }

    private async Task<IActionResult> ReturnDetailsViewWithReviewErrorsAsync(
        CreateReviewDto dto,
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
            NewMenuItem = new CreateMenuItemDto { CantinaId = dto.CantinaId, IsAvailable = true },
            NewReview = dto
        };

        return View(nameof(Details), viewModel);
    }
}
