using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Models;

[Table("ApiResponse")]
public partial class ApiResponse
{
    [Key]
    public int ExecutionResultId { get; set; }

    [StringLength(200)]
    public string StatusLine { get; set; } = null!;

    public string? Headers { get; set; }

    public string? Body { get; set; }

    [ForeignKey("ExecutionResultId")]
    [InverseProperty("ApiResponse")]
    public virtual ExecutionResult ExecutionResult { get; set; } = null!;
}
