using GitHubCloudConnector.Models.Requests;
using GitHubCloudConnector.Models.Responses;

namespace GitHubCloudConnector.Services.Interfaces;

public interface IGitHubService
{
    Task<List<RepositoryDto>> GetRepositoriesAsync(string owner, bool isOrg = false, CancellationToken ct = default);
    Task<List<IssueDto>> GetIssuesAsync(string owner, string repo, CancellationToken ct = default);
    Task<IssueDto> CreateIssueAsync(string owner, string repo, CreateIssueRequest request, CancellationToken ct = default);
    Task<List<CommitDto>> GetCommitsAsync(string owner, string repo, CancellationToken ct = default);
    Task<PullRequestDto> CreatePullRequestAsync(string owner, string repo, CreatePullRequestRequest request, CancellationToken ct = default);
}