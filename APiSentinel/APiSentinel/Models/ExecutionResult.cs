using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Models;

[Table("ExecutionResult")]
[Index("ApiRequestId", "ExecutionDate", Name = "IX_ExecutionResult_ApiRequest_Date", IsDescending = new[] { false, true })]
[Index("MonitoringConfigurationId", "ExecutionDate", Name = "IX_ExecutionResult_Config_Date", IsDescending = new[] { false, true })]
public partial class ExecutionResult
{
    [Key]
    public int Id { get; set; }

    public int ApiRequestId { get; set; }

    public int? MonitoringConfigurationId { get; set; }

    public double ResponseTime { get; set; }

    [Precision(3)]
    public DateTime ExecutionDate { get; set; }

    public bool Success { get; set; }

    [ForeignKey("ApiRequestId")]
    [InverseProperty("ExecutionResults")]
    public virtual ApiRequest ApiRequest { get; set; } = null!;

    [InverseProperty("ExecutionResult")]
    public virtual ApiResponse? ApiResponse { get; set; }

    [ForeignKey("MonitoringConfigurationId")]
    [InverseProperty("ExecutionResults")]
    public virtual MonitoringConfiguration? MonitoringConfiguration { get; set; }
}
