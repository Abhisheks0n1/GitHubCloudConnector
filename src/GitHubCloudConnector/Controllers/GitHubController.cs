using GitHubCloudConnector.Models.Requests;
using GitHubCloudConnector.Models.Responses;
using GitHubCloudConnector.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GitHubCloudConnector.Controllers;

[ApiController]
[Route("api/github")]
[Produces("application/json")]
public class GitHubController : ControllerBase
{
    private readonly IGitHubService _service;

    public GitHubController(IGitHubService service)
    {
        _service = service;
    }

    [HttpGet("repos/{owner}")]
    public async Task<ActionResult<List<RepositoryDto>>> GetRepositories(string owner, [FromQuery] bool isOrg = false)
    {
        if (string.IsNullOrWhiteSpace(owner))
            return BadRequest("Owner name is required");

        var repos = await _service.GetRepositoriesAsync(owner, isOrg);
        return Ok(repos);
    }

    [HttpGet("repos/{owner}/{repo}/issues")]
    public async Task<ActionResult<List<IssueDto>>> GetIssues(string owner, string repo)
    {
        if (string.IsNullOrWhiteSpace(owner) || string.IsNullOrWhiteSpace(repo))
            return BadRequest("Owner and Repo are required");

        var issues = await _service.GetIssuesAsync(owner, repo);
        return Ok(issues);
    }

    [HttpPost("repos/{owner}/{repo}/issues")]
    public async Task<ActionResult<IssueDto>> CreateIssue(string owner, string repo, [FromBody] CreateIssueRequest request)
    {
        if (string.IsNullOrWhiteSpace(owner) || string.IsNullOrWhiteSpace(repo))
            return BadRequest("Owner and Repo are required");

        var issue = await _service.CreateIssueAsync(owner, repo, request);
        return CreatedAtAction(nameof(GetIssues), new { owner, repo }, issue);
    }

    [HttpGet("repos/{owner}/{repo}/commits")]
    public async Task<ActionResult<List<CommitDto>>> GetCommits(string owner, string repo)
    {
        if (string.IsNullOrWhiteSpace(owner) || string.IsNullOrWhiteSpace(repo))
            return BadRequest("Owner and Repo are required");

        var commits = await _service.GetCommitsAsync(owner, repo);
        return Ok(commits);
    }

    [HttpPost("repos/{owner}/{repo}/pulls")]
    public async Task<ActionResult<PullRequestDto>> CreatePullRequest(string owner, string repo, [FromBody] CreatePullRequestRequest request)
    {
        if (string.IsNullOrWhiteSpace(owner) || string.IsNullOrWhiteSpace(repo))
            return BadRequest("Owner and Repo are required");

        var pr = await _service.CreatePullRequestAsync(owner, repo, request);
        return Created($"/api/github/repos/{owner}/{repo}/pulls/{pr.Number}", pr);
    }
}