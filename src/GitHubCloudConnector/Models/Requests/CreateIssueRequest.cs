using System.ComponentModel.DataAnnotations;

namespace GitHubCloudConnector.Models.Requests;

public record CreateIssueRequest(
    [Required] string Title,
    string? Body = null
);