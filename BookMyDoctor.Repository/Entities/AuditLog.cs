using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookMyDoctor.Repository.Entities;

public partial class AuditLog
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    [StringLength(250)]
    public string Action { get; set; } = null!;

    [StringLength(100)]
    public string Entity { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Timestamp { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("AuditLogs")]
    public virtual User User { get; set; } = null!;
}
