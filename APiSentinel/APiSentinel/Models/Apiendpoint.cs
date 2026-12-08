using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Models;

[Table("APIEndpoint")]
[Index("ApiId", "Path", "Method", Name = "UQ_APIEndpoint_Api_Path_Method", IsUnique = true)]
public partial class Apiendpoint
{
    [Key]
    public int Id { get; set; }

    public int ApiId { get; set; }

    [StringLength(500)]
    public string Path { get; set; } = null!;

    [StringLength(10)]
    public string Method { get; set; } = null!;

    [ForeignKey("ApiId")]
    [InverseProperty("Apiendpoints")]
    public virtual Api Api { get; set; } = null!;

    [InverseProperty("Endpoint")]
    public virtual ICollection<ApiRequest> ApiRequests { get; set; } = new List<ApiRequest>();
}
