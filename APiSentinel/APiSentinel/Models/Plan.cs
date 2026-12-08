using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Models;

[Table("Plan")]
[Index("Name", Name = "UQ_Plan_Name", IsUnique = true)]
public partial class Plan
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Price { get; set; }

    [StringLength(20)]
    public string BillingCycle { get; set; } = null!;

    public int MaxProjects { get; set; }

    public int MaxMonitors { get; set; }

    public int CheckIntervalMinSec { get; set; }

    [InverseProperty("Plan")]
    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
