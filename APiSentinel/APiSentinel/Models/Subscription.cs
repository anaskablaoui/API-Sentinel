using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Models;

[Table("Subscription")]
[Index("OrganizationId", Name = "IX_Subscription_OrganizationId")]
[Index("PlanId", Name = "IX_Subscription_PlanId")]
public partial class Subscription
{
    [Key]
    public int Id { get; set; }

    public int OrganizationId { get; set; }

    public int PlanId { get; set; }

    [StringLength(30)]
    public string Status { get; set; } = null!;

    [Precision(0)]
    public DateTime StartDate { get; set; }

    [Precision(0)]
    public DateTime? EndDate { get; set; }

    [Precision(0)]
    public DateTime? TrialEndsAt { get; set; }

    [StringLength(100)]
    public string? ExternalSubId { get; set; }

    [InverseProperty("Subscription")]
    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    [ForeignKey("OrganizationId")]
    [InverseProperty("Subscriptions")]
    public virtual Organization Organization { get; set; } = null!;

    [ForeignKey("PlanId")]
    [InverseProperty("Subscriptions")]
    public virtual Plan Plan { get; set; } = null!;
}
