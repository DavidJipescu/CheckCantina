using WebApp.Models;

namespace WebApp.Services.Abstractions;

public interface IPostService
{
    public Task<PagedResponse<PostRecord>> GetPosts(PaginationQueryParams queryParams);
    public Task<PagedResponse<PostRecord>> GetUserPosts(Guid userId, PaginationQueryParams queryParams);
    public Task AddPost(PostAddRecord post);
}