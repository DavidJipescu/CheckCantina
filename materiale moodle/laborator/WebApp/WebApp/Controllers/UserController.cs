using Microsoft.AspNetCore.Mvc;
using WebApp.Models;
using WebApp.Services.Abstractions;

namespace WebApp.Controllers;

public class UserController(IUserService userService) : Controller
{
    [HttpGet]
    public IActionResult GetUsers()
    {
        var users = userService.GetUsers();
        return View(users);
    }
    
    [HttpPost]
    [AutoValidateAntiforgeryToken]
    public IActionResult AddUser(UserAddRecord user)
    {
        if (!ModelState.IsValid)
        {
            Response.StatusCode = 400;
            return PartialView(user);
        }
        
        userService.AddUser(user);
        return RedirectToAction(nameof(GetUsers));
    }
    
    [HttpPost]
    [AutoValidateAntiforgeryToken]
    public IActionResult UpdateUser(UserUpdateRecord user)
    {
        if (!ModelState.IsValid)
        {
            Response.StatusCode = 400;
            return PartialView(user);
        }
        
        userService.UpdateUser(user);
        return RedirectToAction(nameof(GetUsers));
    }
    
    [HttpPost]
    [AutoValidateAntiforgeryToken]
    public IActionResult DeleteUser(Guid id)
    {
        userService.DeleteUser(id);
        return RedirectToAction(nameof(GetUsers));
    }
}