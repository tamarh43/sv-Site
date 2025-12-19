using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class GitHubController : ControllerBase
{
  private readonly IGitHubService _gitHubService;

  public GitHubController(IGitHubService gitHubService)
  {
    _gitHubService = gitHubService;
  }

  [HttpGet("repositories")]
  public async Task<IActionResult> GetRepositories()
  {
    var repositories = await _gitHubService.GetRepositoriesWithDetailsAsync();
    return Ok(repositories);
  }

  [HttpGet("followers")]
  public async Task<IActionResult> GetFollowers()
  {
    var followers = await _gitHubService.GetFollowersCountAsync();
    return Ok(followers);
  }

  [HttpGet("search")]
  public async Task<IActionResult> SearchRepositories([FromQuery] string repositoryName = null, [FromQuery] string language = null, [FromQuery] string userName = null)
  {
    var repositories = await _gitHubService.SearchRepositoriesAsync(repositoryName, language, userName);
    return Ok(repositories);
  }
}
