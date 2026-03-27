using System.Text.Json.Serialization;

namespace GitHubCloudConnector.Models.Responses;

public class CommitDto
{
    [JsonPropertyName("sha")]
    public string Sha { get; set; } = string.Empty;

    [JsonPropertyName("commit")]
    public CommitInfo Commit { get; set; } = new();
}

public class CommitInfo
{
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("author")]
    public CommitAuthor Author { get; set; } = new();
}

public class CommitAuthor
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("date")]
    public DateTime Date { get; set; }
}