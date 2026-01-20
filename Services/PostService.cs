namespace ExternalApiIntegration.Services;

using ExternalApiIntegration.Clients;
using ExternalApiIntegration.Models;

public class PostService : IPostService
{
    private readonly IJsonPlaceholderClient _client;

    public PostService(IJsonPlaceholderClient client)
    {
        _client = client;
    }

    public async Task<IEnumerable<PostDto>> GetPostsAsync()
    {
        var externalPosts = await _client.GetPostsAsync();

        return externalPosts.Select(p => new PostDto
        {
            Id = p.Id,
            Title = p.Title,
            Summary = p.Body.Length > 50
                ? p.Body.Substring(0, 50) + "..."
                : p.Body
        });
    }
}
