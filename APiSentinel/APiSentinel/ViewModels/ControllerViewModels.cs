using System.ComponentModel.DataAnnotations;

namespace APiSentinel.ViewModels;

public sealed class DashboardViewModel
{
    public int ProjectCount { get; init; }
    public int ApiCount { get; init; }
    public int ExecutionCount { get; init; }
    public int SuccessfulExecutionCount { get; init; }
    public int FailedExecutionCount { get; init; }
    public IReadOnlyList<APiSentinel.Models.ExecutionResult> RecentExecutions { get; init; } = [];
    public IReadOnlyList<APiSentinel.Models.MonitoringConfiguration> MonitoringConfigurations { get; init; } = [];
}

public sealed class ProjectInputModel
{
    [Required, StringLength(150)] public string Name { get; set; } = string.Empty;
    [StringLength(1000)] public string? Description { get; set; }
    [StringLength(50)] public string? Language { get; set; }
}

public sealed class ApiInputModel
{
    [Required, StringLength(150)] public string Name { get; set; } = string.Empty;
    [StringLength(1000)] public string? Description { get; set; }
    [Required, StringLength(500)] public string BaseUrl { get; set; } = string.Empty;
    public int? ProjectId { get; set; }
}

public sealed class EndpointInputModel
{
    [Required, StringLength(500)] public string Path { get; set; } = string.Empty;
    [Required, StringLength(10)] public string Method { get; set; } = string.Empty;
}

public sealed class EnvironmentInputModel
{
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    public string? Variables { get; set; }
}

public sealed class ApiRequestInputModel
{
    public int? EndpointId { get; set; }
    public int? EnvironmentId { get; set; }
    [Required, StringLength(2000)] public string Url { get; set; } = string.Empty;
    public string? Headers { get; set; }
    public string? Body { get; set; }
    public string? Parameters { get; set; }
}

public sealed class MonitoringConfigurationInputModel
{
    public int ApiRequestId { get; set; }
    [Range(0.001, double.MaxValue)] public double Frequency { get; set; }
    public bool Enabled { get; set; }
    [Range(100, 599)] public int ExpectedStatus { get; set; } = 200;
}

public sealed class OrganizationInputModel
{
    [Required, StringLength(150)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(100)] public string Slug { get; set; } = string.Empty;
    [Required, StringLength(30)] public string Status { get; set; } = "ACTIVE";
}

public sealed class MembershipInputModel
{
    public int UserId { get; set; }
    [Required, StringLength(20)] public string Role { get; set; } = string.Empty;
}

public sealed class ApiKeyInputModel
{
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    public string? Scopes { get; set; }
    public DateTime? ExpiresAt { get; set; }
}

public sealed class AccountRegistrationInputModel
{
    [Required, EmailAddress, StringLength(255)] public string Email { get; set; } = string.Empty;
    [Required, StringLength(150)] public string FullName { get; set; } = string.Empty;
    [Required, DataType(DataType.Password)] public string Password { get; set; } = string.Empty;
}

public sealed class AccountLoginInputModel
{
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, DataType(DataType.Password)] public string Password { get; set; } = string.Empty;
}
