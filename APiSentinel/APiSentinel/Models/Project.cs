using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Models;

[Table("Project")]
[Index("OrganizationId", "Name", Name = "UQ_Project_Org_Name", IsUnique = true)]
public partial class Project
{
    [Key]
    public int Id { get; set; }

    public int OrganizationId { get; set; }

    [StringLength(150)]
    public string Name { get; set; } = null!;

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(50)]
    public string? Language { get; set; }

    [InverseProperty("Project")]
    public virtual ICollection<Api> Apis { get; set; } = new List<Api>();

    [InverseProperty("Project")]
    public virtual ICollection<AppEnvironment> Environments { get; set; } = new List<AppEnvironment>();

    [ForeignKey("OrganizationId")]
    [InverseProperty("Projects")]
    public virtual Organization Organization { get; set; } = null!;
}
