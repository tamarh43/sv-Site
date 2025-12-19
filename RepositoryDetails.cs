public class RepositoryDetails
{
  public string Name { get; set; }
  public Dictionary<string, long> Languages { get; set; }
  public DateTime? LastCommit { get; set; }
  public int Stars { get; set; }
  public int PullRequests { get; set; }
  public string RepositoryUrl { get; set; }
}
