using System.ComponentModel.DataAnnotations;

namespace GitHubCloudConnector.Models.Requests;

public record CreatePullRequestRequest(
    [Required] string Title,
    [Required] string Head,
    [Required] string Base,
    string? Body = null
);