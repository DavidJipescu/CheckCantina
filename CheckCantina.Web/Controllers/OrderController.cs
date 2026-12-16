using System.Security.Claims;
using CheckCantina.Web.Models.DTOs;
using CheckCantina.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CheckCantina.Web.Controllers;

[Authorize]
public class OrderController : Controller
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        if (User.IsInRole("Admin"))
        {
            var allOrders = await _orderService.GetAllOrdersAsync(cancellationToken);
            return View(allOrders);
        }

        if (!TryGetCurrentUserId(out int userId))
        {
            return Challenge();
        }

        var userOrders = await _orderService.GetUserOrdersAsync(userId, cancellationToken);
        return View(userOrders);
    }

    [HttpPost]
    [Authorize(Roles = "Student")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateOrderDto dto, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out int userId))
        {
            return Challenge();
        }

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Cantitatea selectată nu este validă (1–5 porții).";
            return RedirectToAction(nameof(CantinaController.Details), "Cantina", new { id = dto.CantinaId });
        }

        var result = await _orderService.PlaceOrderAsync(userId, dto, cancellationToken);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Rezervarea nu a putut fi înregistrată.";
        }
        else
        {
            TempData["OrderConfirmedCode"] = result.Data;
        }

        return RedirectToAction(nameof(CantinaController.Details), "Cantina", new { id = dto.CantinaId });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkPickedUp(int id, CancellationToken cancellationToken)
    {
        var result = await _orderService.MarkAsPickedUpAsync(id, cancellationToken);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Nu s-a putut actualiza rezervarea.";
        }
        else
        {
            TempData["SuccessMessage"] = "Rezervarea a fost marcată ca ridicată.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out int userId))
        {
            return Challenge();
        }

        var result = await _orderService.CancelOrderAsync(id, userId, User.IsInRole("Admin"), cancellationToken);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Nu s-a putut anula rezervarea.";
        }
        else
        {
            TempData["SuccessMessage"] = "Rezervarea a fost anulată, iar porțiile au fost readuse în stoc.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool TryGetCurrentUserId(out int userId)
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(rawId, out userId);
    }
}
