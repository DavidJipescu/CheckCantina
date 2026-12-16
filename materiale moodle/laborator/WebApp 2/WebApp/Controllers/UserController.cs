using Microsoft.AspNetCore.Mvc;
using WebApp.Models;
using WebApp.Services.Abstractions;

namespace WebApp.Controllers;

public class UserController(IUserService userService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await userService.GetUsers();
        return View(users);
    }

    [HttpPost]
    [AutoValidateAntiforgeryToken]
    public async Task<IActionResult> AddUser(UserAddRecord user)
    {
        if (!ModelState.IsValid)
        {
            Response.StatusCode = 400;
            return PartialView(user);
        }

        await userService.AddUser(user);
        return RedirectToAction(nameof(GetUsers));
    }

    [HttpPost]
    [AutoValidateAntiforgeryToken]
    public async Task<IActionResult> UpdateUser(UserUpdateRecord user)
    {
        if (!ModelState.IsValid)
        {
            Response.StatusCode = 400;
            return PartialView(user);
        }

        await userService.UpdateUser(user);
        return RedirectToAction(nameof(GetUsers));
    }

    [HttpPost]
    [AutoValidateAntiforgeryToken]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        await userService.DeleteUser(id);
        return RedirectToAction(nameof(GetUsers));
    }
}