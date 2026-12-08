using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Models;

[Table("AuditLog")]
[Index("OrganizationId", "Timestamp", Name = "IX_AuditLog_Organization_Timestamp", IsDescending = new[] { false, true })]
[Index("UserId", Name = "IX_AuditLog_UserId")]
public partial class AuditLog
{
    [Key]
    public int Id { get; set; }

    public int OrganizationId { get; set; }

    public int? UserId { get; set; }

    [StringLength(100)]
    public string Action { get; set; } = null!;

    [StringLength(100)]
    public string EntityType { get; set; } = null!;

    public int? EntityId { get; set; }

    [StringLength(45)]
    public string? IpAddress { get; set; }

    [Precision(0)]
    public DateTime Timestamp { get; set; }

    [ForeignKey("OrganizationId")]
    [InverseProperty("AuditLogs")]
    public virtual Organization Organization { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("AuditLogs")]
    public virtual User? User { get; set; }
}
