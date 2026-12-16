using CheckCantina.Web.Models.DTOs;
using CheckCantina.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CheckCantina.Web.Controllers;

[Authorize]
public class CouponController : Controller
{
    private readonly ICouponReadService _couponReadService;
    private readonly ICouponWriteService _couponWriteService;

    public CouponController(ICouponReadService couponReadService, ICouponWriteService couponWriteService)
    {
        _couponReadService = couponReadService;
        _couponWriteService = couponWriteService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var coupons = await _couponReadService.GetActiveCouponsAsync(cancellationToken);
        return View(coupons);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var coupon = await _couponReadService.GetCouponByIdAsync(id, cancellationToken);
        if (coupon is null)
        {
            return NotFound();
        }

        return View(coupon);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View(new CreateCouponDto());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCouponDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var result = await _couponWriteService.CreateCouponAsync(dto, cancellationToken);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Nu s-a putut crea cuponul.");
            return View(dto);
        }

        TempData["SuccessMessage"] = $"Cuponul \"{dto.Title.Trim()}\" a fost publicat.";
        return RedirectToAction(nameof(Details), new { id = result.Data });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _couponWriteService.DeleteCouponAsync(id, cancellationToken);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Cuponul nu a putut fi șters.";
        }
        else
        {
            TempData["SuccessMessage"] = "Cuponul a fost șters.";
        }

        return RedirectToAction(nameof(Index));
    }
}
