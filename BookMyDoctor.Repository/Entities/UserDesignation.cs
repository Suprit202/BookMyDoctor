using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookMyDoctor.Repository.Entities;

[Table("UserDesignation")]
//[Index("DepartmentId", "SpecializationId", Name = "UQ_Department_Specialization", IsUnique = true)]
public partial class UserDesignation
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int RoleId { get; set; }

    public int? DepartmentId { get; set; }

    public int? SpecializationId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    public int CreatedBy { get; set; }

    public int UpdatedBy { get; set; }

    [ForeignKey("DepartmentId")]
    [InverseProperty("UserDesignations")]
    public virtual DepartmentLookup? Department { get; set; }

    [ForeignKey("RoleId")]
    [InverseProperty("UserDesignations")]
    public virtual RoleLookUp Role { get; set; } = null!;

    [ForeignKey("SpecializationId")]
    [InverseProperty("UserDesignations")]
    public virtual SpecializationLookup? Specialization { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("UserDesignations")]
    public virtual User User { get; set; } = null!;
}
