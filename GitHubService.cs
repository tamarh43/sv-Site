using Octokit;
using Microsoft.Extensions.Configuration;

public class GitHubService : IGitHubService
{
  private readonly GitHubClient _client;
  private readonly string _userName;

  public GitHubService(IConfiguration configuration)
  {
    var token = configuration["Token"];
    _userName = configuration["UserName"];

    _client = new GitHubClient(new ProductHeaderValue("my-github-app"));
    _client.Credentials = new Credentials(token);
  }

  public async Task<IReadOnlyList<Repository>> GetRepositoriesAsync()
  {
    return await _client.Repository.GetAllForUser(_userName);
  }

  public async Task<IEnumerable<RepositoryDetails>> GetRepositoriesWithDetailsAsync()
  {
    var repositories = await _client.Repository.GetAllForUser(_userName);
    var detailsList = new List<RepositoryDetails>();

    foreach (var repo in repositories)
    {
      var pullRequests = await _client.PullRequest.GetAllForRepository(_userName, repo.Name);

      // תיקון - GetAllLanguages
      var languages = (await _client.Repository.GetAllLanguages(_userName, repo.Name))
          .ToDictionary(lang => lang.Name, lang => lang.NumberOfBytes);

      detailsList.Add(new RepositoryDetails
      {
        Name = repo.Name,
        Languages = languages,
        LastCommit = repo.PushedAt?.DateTime,
        Stars = repo.StargazersCount,
        PullRequests = pullRequests.Count(),
        RepositoryUrl = repo.HtmlUrl
      });
    }

    return detailsList;
  }

  public async Task<IReadOnlyList<Repository>> SearchRepositoriesAsync(string repositoryName = null, string language = null, string userName = null)
  {
    var query = "";

    if (!string.IsNullOrEmpty(repositoryName))
    {
      query += repositoryName;
    }
    if (!string.IsNullOrEmpty(language))
    {
      query += $" language:{language}";
    }
    if (!string.IsNullOrEmpty(userName))
    {
      query += $" user:{userName}";
    }

    var request = new SearchRepositoriesRequest(query)
    {
      PerPage = 10,
      Page = 1
    };

    var result = await _client.Search.SearchRepo(request);
    return result.Items;
  }

  public async Task<int> GetFollowersCountAsync()
  {
    var user = await _client.User.Get(_userName);
    return user.Followers;
  }
}
