using Microsoft.AspNetCore.Mvc;
using WebApp.Models;
using WebApp.Services.Abstractions;

namespace WebApp.Controllers;

public class PostController(IPostService postService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> GetPosts(int page, int pageSize)
    {
        var posts = await postService.GetPosts(new()
        {
            Page = page,
            PageSize = pageSize
        });

        return View(posts);
    }
    
    [HttpGet]
    public async Task<IActionResult> GetUserPosts(Guid userId, int page, int pageSize)
    {
        var posts = await postService.GetUserPosts(userId, new()
        {
            Page = page,
            PageSize = pageSize
        });
        ViewBag.UserId = userId;
        return View(posts);
    }
    
    [HttpPost]
    [AutoValidateAntiforgeryToken]
    public async Task<IActionResult> AddPost(PostAddRecord post)
    {
        if (!ModelState.IsValid)
        {
            Response.StatusCode = 400;
            return PartialView(post);
        }

        await postService.AddPost(post);
        return RedirectToAction(nameof(GetUserPosts));
    }
}