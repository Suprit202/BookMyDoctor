using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookMyDoctor.Repository.Entities;

[Table("User")]
[Index("Email", Name = "UQ__User__A9D10534890AEDA2", IsUnique = true)]
public partial class User
{
    [Key]
    public int Id { get; set; }

    [StringLength(150)]
    public string FullName { get; set; } = null!;

    [StringLength(150)]
    public string Email { get; set; } = null!;

    public int CountryCode { get; set; }

    [StringLength(20)]
    public string PhoneNumber { get; set; } = null!;

    [StringLength(255)]
    public string Password { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    public int CreatedBy { get; set; }

    public int UpdatedBy { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    [ForeignKey("CountryCode")]
    [InverseProperty("Users")]
    public virtual CountryCodeLookup CountryCodeNavigation { get; set; } = null!;

    [InverseProperty("User")]
    public virtual Doctor? Doctor { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<File> Files { get; set; } = new List<File>();

    [InverseProperty("User")]
    public virtual ICollection<UserDesignation> UserDesignations { get; set; } = new List<UserDesignation>();

    [InverseProperty("User")]
    public virtual ICollection<UserHospitalMapping> UserHospitalMappings { get; set; } = new List<UserHospitalMapping>();
}
