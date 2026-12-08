using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Models;

[Table("MonitoringConfiguration")]
[Index("ApiRequestId", Name = "IX_MonitoringConfiguration_ApiRequestId")]
public partial class MonitoringConfiguration
{
    [Key]
    public int Id { get; set; }

    public int ApiRequestId { get; set; }

    public double Frequency { get; set; }

    public bool Enabled { get; set; }

    public int ExpectedStatus { get; set; }

    [ForeignKey("ApiRequestId")]
    [InverseProperty("MonitoringConfigurations")]
    public virtual ApiRequest ApiRequest { get; set; } = null!;

    [InverseProperty("MonitoringConfiguration")]
    public virtual ICollection<ExecutionResult> ExecutionResults { get; set; } = new List<ExecutionResult>();

    [InverseProperty("MonitoringConfiguration")]
    public virtual ICollection<MonitoringReport> MonitoringReports { get; set; } = new List<MonitoringReport>();
}
