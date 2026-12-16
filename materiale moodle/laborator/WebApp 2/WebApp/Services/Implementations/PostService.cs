using Microsoft.EntityFrameworkCore;
using WebApp.Database;
using WebApp.Database.Entities;
using WebApp.Models;
using WebApp.Services.Abstractions;

namespace WebApp.Services.Implementations;

public class PostService(WebAppDatabaseContext context) : IPostService
{
    public async Task<PagedResponse<PostRecord>> GetPosts(PaginationQueryParams queryParams)
    {
        return new()
        {
            Page = queryParams.Page,
            PageSize = queryParams.PageSize,
            TotalCount = await context.Set<Post>().CountAsync(),
            Data = await context.Set<Post>()
                .OrderByDescending(e => e.CreatedAt)
                .ThenBy(e => e.Id)
                .Skip((queryParams.Page - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize)
                .Select(e => new PostRecord
                {
                    Id = e.Id,
                    Title = e.Title,
                    CreatedAt = e.CreatedAt,
                    Description = e.Description,
                    UserId = e.UserId,
                    Author = $"{e.User.FirstName} {e.User.LastName}"
                })
                .ToListAsync()
        };
    }

    public async Task<PagedResponse<PostRecord>> GetUserPosts(Guid userId, PaginationQueryParams queryParams)
    {
        return new()
        {
            Page = queryParams.Page,
            PageSize = queryParams.PageSize,
            TotalCount = await context.Set<Post>().CountAsync(e => e.UserId == userId),
            Data = await context.Set<Post>()
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.CreatedAt)
                .ThenBy(e => e.Id)
                .Skip((queryParams.Page - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize)
                .Select(e => new PostRecord
                {
                    Id = e.Id,
                    Title = e.Title,
                    CreatedAt = e.CreatedAt,
                    Description = e.Description,
                    UserId = e.UserId,
                    Author = $"{e.User.FirstName} {e.User.LastName}"
                })
                .ToListAsync()
        };
    }

    public async Task AddPost(PostAddRecord post)
    {
        var entry = new Post
        {
            Title = post.Title,
            Description = post.Description,
            UserId = post.UserId,
        };
        
        await context.AddAsync(entry);
        await context.SaveChangesAsync();
    }
}