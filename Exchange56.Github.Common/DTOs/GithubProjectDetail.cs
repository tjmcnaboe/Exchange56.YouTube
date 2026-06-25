namespace Exchange56.Github.Common.DTOs;

/// <summary>
/// Data Transfer Object for GitHub Project Details - used for API responses and requests.
/// Represents comprehensive information about a GitHub repository including metadata,
/// statistics, and configuration for display in developer/business profiles.
/// </summary>
public class GithubProjectDetailDTO
{
    public string Id { get; set; } = string.Empty;

    public string RepositoryId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public string HtmlUrl { get; set; } = string.Empty;

    public string OwnerLogin { get; set; } = string.Empty;

    public string OwnerUrl { get; set; } = string.Empty;

    public string OwnerAvatarUrl { get; set; } = string.Empty;

    public bool IsPrivate { get; set; }

    public bool IsFork { get; set; }

    public string Language { get; set; } = string.Empty;

    public string[] Languages { get; set; } = Array.Empty<string>();

    public string[] Topics { get; set; } = Array.Empty<string>();

    public string License { get; set; } = string.Empty;

    public int StarCount { get; set; }

    public int ForkCount { get; set; }

    public int WatcherCount { get; set; }

    public int OpenIssuesCount { get; set; }

    public int PullRequestCount { get; set; }

    public int ContributorsCount { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? PushedAt { get; set; }

    public string Homepage { get; set; } = string.Empty;

    public string ReadmeContent { get; set; } = string.Empty;

    public string ReadmeHtml { get; set; } = string.Empty;

    public bool Featured { get; set; }

    public string CuratorNotes { get; set; } = string.Empty;

    public int? MyRating { get; set; }

    public DateTime ImportedAt { get; set; }

    public DateTime LastSyncedAt { get; set; }

    public List<GithubContributorDTO> Contributors { get; set; } = new();

    public List<GithubReleaseDTO> Releases { get; set; } = new();
}

/// <summary>
/// Represents a contributor to a GitHub project.
/// </summary>
public class GithubContributorDTO
{
    public string Login { get; set; } = string.Empty;

    public string AvatarUrl { get; set; } = string.Empty;

    public string ProfileUrl { get; set; } = string.Empty;

    public int Contributions { get; set; }
}

/// <summary>
/// Represents a release/version of a GitHub project.
/// </summary>
public class GithubReleaseDTO
{
    public string TagName { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime PublishedAt { get; set; }

    public bool IsPrerelease { get; set; }

    public string Url { get; set; } = string.Empty;
}
