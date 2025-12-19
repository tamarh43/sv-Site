using Octokit;

public interface IGitHubService
{
  Task<IReadOnlyList<Repository>> GetRepositoriesAsync();
  Task<IEnumerable<RepositoryDetails>> GetRepositoriesWithDetailsAsync();
  Task<IReadOnlyList<Repository>> SearchRepositoriesAsync(string repositoryName = null, string language = null, string userName = null);
  Task<int> GetFollowersCountAsync();
}
