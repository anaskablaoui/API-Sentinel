using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Models;

[Table("Membership")]
[Index("OrganizationId", Name = "IX_Membership_OrganizationId")]
[Index("UserId", "OrganizationId", Name = "UQ_Membership_User_Org", IsUnique = true)]
public partial class Membership
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int OrganizationId { get; set; }

    [StringLength(20)]
    public string Role { get; set; } = null!;

    [Precision(0)]
    public DateTime JoinedAt { get; set; }

    [ForeignKey("OrganizationId")]
    [InverseProperty("Memberships")]
    public virtual Organization Organization { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("Memberships")]
    public virtual User User { get; set; } = null!;
}
