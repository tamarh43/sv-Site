using Microsoft.Extensions.Caching.Memory;
using Octokit;

namespace CV_Site.CachedServices
{
  public class CachedGitHubService : IGitHubService
  {
    private readonly IGitHubService _gitHubService;
    private readonly IMemoryCache _memoryCache;

    private const string UserPortfoliKey = "UserPortfoliKey";

    public CachedGitHubService(IGitHubService gitHubService, IMemoryCache memoryCache)
    {
      _gitHubService = gitHubService;
      _memoryCache = memoryCache;
    }
    public Task<int> GetFollowersCountAsync()
    {
      return _gitHubService.GetFollowersCountAsync();
    }

    public async Task<IReadOnlyList<Repository>> GetRepositoriesAsync()
    {
      return await _gitHubService.GetRepositoriesAsync();
    }

    public async Task<IEnumerable<RepositoryDetails>> GetRepositoriesWithDetailsAsync()
    {
      if (_memoryCache.TryGetValue(UserPortfoliKey, out IEnumerable<RepositoryDetails> repositories))
      {
        return repositories;
      }
      var cacheOptions = new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromSeconds(30)).SetSlidingExpiration(TimeSpan.FromSeconds(10));
      repositories = await _gitHubService.GetRepositoriesWithDetailsAsync();
      _memoryCache.Set(UserPortfoliKey, repositories);
      return repositories;
    }

    public Task<IReadOnlyList<Repository>> SearchRepositoriesAsync(string repositoryName = null, string language = null, string userName = null)
    {
      return _gitHubService.SearchRepositoriesAsync(repositoryName, language, userName);
    }
  }
}
