using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Models;

[Table("Invoice")]
[Index("SubscriptionId", Name = "IX_Invoice_SubscriptionId")]
public partial class Invoice
{
    [Key]
    public int Id { get; set; }

    public int SubscriptionId { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Amount { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string Currency { get; set; } = null!;

    [StringLength(30)]
    public string Status { get; set; } = null!;

    [Precision(0)]
    public DateTime IssuedAt { get; set; }

    [StringLength(500)]
    public string? PdfUrl { get; set; }

    [ForeignKey("SubscriptionId")]
    [InverseProperty("Invoices")]
    public virtual Subscription Subscription { get; set; } = null!;
}
