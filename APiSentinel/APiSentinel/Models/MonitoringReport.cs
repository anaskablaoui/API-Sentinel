using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Models;

[Table("MonitoringReport")]
[Index("MonitoringConfigurationId", "Period", Name = "UQ_MonitoringReport_Config_Period", IsUnique = true)]
public partial class MonitoringReport
{
    [Key]
    public int Id { get; set; }

    public int MonitoringConfigurationId { get; set; }

    [StringLength(50)]
    public string Period { get; set; } = null!;

    public int TotalChecks { get; set; }

    public int SuccessfulChecks { get; set; }

    public int FailedChecks { get; set; }

    public double? AvgResponseTime { get; set; }

    public double? MaxResponseTime { get; set; }

    [ForeignKey("MonitoringConfigurationId")]
    [InverseProperty("MonitoringReports")]
    public virtual MonitoringConfiguration MonitoringConfiguration { get; set; } = null!;
}
