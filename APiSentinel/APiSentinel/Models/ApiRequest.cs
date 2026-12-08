using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Models;

[Table("ApiRequest")]
[Index("EndpointId", Name = "IX_ApiRequest_EndpointId")]
[Index("EnvironmentId", Name = "IX_ApiRequest_EnvironmentId")]
public partial class ApiRequest
{
    [Key]
    public int Id { get; set; }

    public int? EndpointId { get; set; }

    public int? EnvironmentId { get; set; }

    [StringLength(2000)]
    public string Url { get; set; } = null!;

    public string? Headers { get; set; }

    public string? Body { get; set; }

    public string? Parameters { get; set; }

    [ForeignKey("EndpointId")]
    [InverseProperty("ApiRequests")]
    public virtual Apiendpoint? Endpoint { get; set; }

    [ForeignKey("EnvironmentId")]
    [InverseProperty("ApiRequests")]
    public virtual AppEnvironment? Environment { get; set; }

    [InverseProperty("ApiRequest")]
    public virtual ICollection<ExecutionResult> ExecutionResults { get; set; } = new List<ExecutionResult>();

    [InverseProperty("ApiRequest")]
    public virtual ICollection<MonitoringConfiguration> MonitoringConfigurations { get; set; } = new List<MonitoringConfiguration>();
}
