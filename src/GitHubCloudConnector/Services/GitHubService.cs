using System.Net.Http.Json;
using System.Text.Json.Serialization;
using GitHubCloudConnector.Configuration;
using GitHubCloudConnector.Exceptions;
using GitHubCloudConnector.Models.Requests;
using GitHubCloudConnector.Models.Responses;
using GitHubCloudConnector.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace GitHubCloudConnector.Services;

public class GitHubService : IGitHubService
{
    private readonly HttpClient _httpClient;

    public GitHubService(HttpClient httpClient, IOptions<GitHubSettings> options)
    {
        _httpClient = httpClient;
        var token = options.Value.Token ?? throw new InvalidOperationException("GitHub Token not configured. Use: dotnet user-secrets set \"GitHub:Token\" \"ghp_...\"");

        _httpClient.DefaultRequestHeaders.Authorization = new("token", token);
    }

    public async Task<List<RepositoryDto>> GetRepositoriesAsync(string owner, bool isOrg = false, CancellationToken ct = default)
    {
        var url = isOrg ? $"orgs/{owner}/repos" : $"users/{owner}/repos";
        var response = await _httpClient.GetAsync(url, ct);
        await EnsureSuccess(response);
        return await response.Content.ReadFromJsonAsync<List<RepositoryDto>>(ct) ?? new();
    }

    public async Task<List<IssueDto>> GetIssuesAsync(string owner, string repo, CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync($"repos/{owner}/{repo}/issues", ct);
        await EnsureSuccess(response);
        return await response.Content.ReadFromJsonAsync<List<IssueDto>>(ct) ?? new();
    }

    public async Task<IssueDto> CreateIssueAsync(string owner, string repo, CreateIssueRequest request, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync($"repos/{owner}/{repo}/issues", request, ct);
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<IssueDto>(ct))!;
    }

    public async Task<List<CommitDto>> GetCommitsAsync(string owner, string repo, CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync($"repos/{owner}/{repo}/commits", ct);
        await EnsureSuccess(response);
        return await response.Content.ReadFromJsonAsync<List<CommitDto>>(ct) ?? new();
    }

    public async Task<PullRequestDto> CreatePullRequestAsync(string owner, string repo, CreatePullRequestRequest request, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync($"repos/{owner}/{repo}/pulls", request, ct);
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<PullRequestDto>(ct))!;
    }

    private async Task EnsureSuccess(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new GitHubApiException($"GitHub API failed: {response.StatusCode} - {error}", (int)response.StatusCode);
        }
    }
}