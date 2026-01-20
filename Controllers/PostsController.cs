namespace ExternalApiIntegration.Controllers;

using ExternalApiIntegration.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly IPostService _postService;

    public PostsController(IPostService postService)
    {
        _postService = postService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var posts = await _postService.GetPostsAsync();
        return Ok(posts);
    }
}
