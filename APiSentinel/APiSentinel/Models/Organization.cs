using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Models;

[Table("Organization")]
[Index("Slug", Name = "UQ_Organization_Slug", IsUnique = true)]
public partial class Organization
{
    [Key]
    public int Id { get; set; }

    [StringLength(150)]
    public string Name { get; set; } = null!;

    [StringLength(100)]
    public string Slug { get; set; } = null!;

    [StringLength(30)]
    public string Status { get; set; } = null!;

    [Precision(0)]
    public DateTime CreatedAt { get; set; }

    [InverseProperty("Organization")]
    public virtual ICollection<ApiKey> ApiKeys { get; set; } = new List<ApiKey>();

    [InverseProperty("Organization")]
    public virtual ICollection<Api> Apis { get; set; } = new List<Api>();

    [InverseProperty("Organization")]
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    [InverseProperty("Organization")]
    public virtual ICollection<Membership> Memberships { get; set; } = new List<Membership>();

    [InverseProperty("Organization")]
    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    [InverseProperty("Organization")]
    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
