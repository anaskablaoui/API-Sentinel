using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Models;

[Table("Environment")]
[Index("ProjectId", "Name", Name = "UQ_Environment_Project_Name", IsUnique = true)]
public partial class AppEnvironment
{
    [Key] 
    public int Id { get; set; }

    public int ProjectId { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    public string? Variables { get; set; }

    [InverseProperty("Environment")]
    public virtual ICollection<ApiRequest> ApiRequests { get; set; } = new List<ApiRequest>();

    [ForeignKey("ProjectId")]
    [InverseProperty("Environments")]
    public virtual Project Project { get; set; } = null!;
}
