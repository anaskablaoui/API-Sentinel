using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Models;

[Table("ApiKey")]
[Index("OrganizationId", Name = "IX_ApiKey_OrganizationId")]
[Index("KeyHash", Name = "UQ_ApiKey_KeyHash", IsUnique = true)]
public partial class ApiKey
{
    [Key]
    public int Id { get; set; }

    public int OrganizationId { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [StringLength(255)]
    public string KeyHash { get; set; } = null!;

    public string? Scopes { get; set; }

    [Precision(0)]
    public DateTime? ExpiresAt { get; set; }

    [Precision(0)]
    public DateTime? LastUsedAt { get; set; }

    [ForeignKey("OrganizationId")]
    [InverseProperty("ApiKeys")]
    public virtual Organization Organization { get; set; } = null!;
}
