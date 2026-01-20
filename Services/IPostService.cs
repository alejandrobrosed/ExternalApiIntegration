namespace ExternalApiIntegration.Services;

using ExternalApiIntegration.Models;

public interface IPostService
{
    Task<IEnumerable<PostDto>> GetPostsAsync();
}
