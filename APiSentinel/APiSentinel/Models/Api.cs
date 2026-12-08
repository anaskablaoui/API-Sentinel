using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Models;

[Table("API")]
[Index("OrganizationId", Name = "IX_API_OrganizationId")]
[Index("ProjectId", Name = "IX_API_ProjectId")]
public partial class Api
{
    [Key]
    public int Id { get; set; }

    public int OrganizationId { get; set; }

    public int? ProjectId { get; set; }

    [StringLength(150)]
    public string Name { get; set; } = null!;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Column("BaseURL")]
    [StringLength(500)]
    public string BaseUrl { get; set; } = null!;

    [InverseProperty("Api")]
    public virtual ICollection<Apiendpoint> Apiendpoints { get; set; } = new List<Apiendpoint>();

    [ForeignKey("OrganizationId")]
    [InverseProperty("Apis")]
    public virtual Organization Organization { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("Apis")]
    public virtual Project? Project { get; set; }
}
